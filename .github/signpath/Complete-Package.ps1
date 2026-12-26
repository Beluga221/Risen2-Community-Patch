# Run only after SignPath returned the requested file. Never execute a returned binary.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$UnsignedZip,
    [Parameter(Mandatory)][ValidatePattern('^[0-9A-Fa-f]{64}$')][string]$ExpectedHash,
    [Parameter(Mandatory)][string]$SignedSetup,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+\.\d+$')][string]$Version
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$setup = 'Risen2-Community-Patch-Setup.exe'

function Get-RangeHash([byte[]]$Data, [int]$Start, [int]$Length) {
    $stream = [IO.MemoryStream]::new($Data,$Start,$Length,$false)
    try { (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash }
    finally { $stream.Dispose() }
}

# Authenticode changes the PE checksum and security directory and appends a
# certificate table. Verify the rest, including every embedded resource.
function Assert-SameSetup([byte[]]$Before, [byte[]]$After) {
    $pe = [BitConverter]::ToInt32($Before,60)
    if ($pe -lt 64 -or [BitConverter]::ToUInt32($Before,$pe) -ne 0x4550) { throw 'Kein PE-Programm.' }
    $opt = $pe + 24
    $checksum = $opt + 64
    $dirs = switch ([BitConverter]::ToUInt16($Before,$opt)) {
        0x10b { $opt + 96 }
        0x20b { $opt + 112 }
        default { throw 'Unbekannter PE-Header.' }
    }
    $security = $dirs + 32
    if ([BitConverter]::ToUInt64($Before,$security) -ne 0 -or $Before.Length % 8 -ne 0) {
        throw 'Das Ausgangssetup muss unsigniert und ausgerichtet sein.'
    }
    $offset = [BitConverter]::ToUInt32($After,$security)
    $length = [BitConverter]::ToUInt32($After,$security+4)
    if ($offset -ne $Before.Length -or $length -eq 0 -or ($offset + $length) -ne $After.Length) {
        throw 'Unerwartete Position oder Groesse der Signatur.'
    }
    $starts = @(0, ($checksum+4), ($security+8))
    $ends = @($checksum, $security, $Before.Length)
    for ($i=0; $i -lt 3; $i++) {
        $size = $ends[$i] - $starts[$i]
        if ((Get-RangeHash $Before $starts[$i] $size) -ne (Get-RangeHash $After $starts[$i] $size)) {
            throw 'Die signierte Datei passt nicht zum geprueften Build.'
        }
    }
}

$UnsignedZip = (Resolve-Path -LiteralPath $UnsignedZip).Path
$SignedSetup = (Resolve-Path -LiteralPath $SignedSetup).Path
if ((Get-FileHash -LiteralPath $UnsignedZip).Hash -ne $ExpectedHash) { throw 'Ausgangsarchiv weicht vom Build ab.' }
$signature = Get-AuthenticodeSignature -LiteralPath $SignedSetup
if ($signature.Status -ne 'Valid' -or $signature.SignatureType -ne 'Authenticode' -or
    $null -eq $signature.TimeStamperCertificate -or
    $signature.SignerCertificate.GetNameInfo('SimpleName',$false) -cne 'SignPath Foundation') {
    throw 'Keine gueltige Authenticode-Signatur der SignPath Foundation mit Zeitstempel.'
}
$info = [Diagnostics.FileVersionInfo]::GetVersionInfo($SignedSetup)
if ($info.ProductName -cne 'Risen 2 Community-Patch' -or $info.OriginalFilename -cne $setup -or
    $info.ProductVersion -cne $Version -or $info.FileVersion -cne $Version) { throw 'Falsches Produkt oder falsche Version.' }

$source = [IO.Compression.ZipFile]::OpenRead($UnsignedZip)
try {
    $entry = $source.GetEntry($setup)
    if (!$entry) { throw 'Im Build fehlt das Setup.' }
    $ms = [IO.MemoryStream]::new()
    $stream = $entry.Open()
    try {
        $stream.CopyTo($ms)
        Assert-SameSetup $ms.ToArray() ([IO.File]::ReadAllBytes($SignedSetup))
    } finally { $stream.Dispose(); $ms.Dispose() }
    $fileCount = $source.Entries.Count
} finally { $source.Dispose() }

if (Test-Path -LiteralPath $OutputDirectory) { throw 'Das Ziel muss ein neues Verzeichnis sein.' }
$dir = New-Item -ItemType Directory -Path $OutputDirectory
$name = "Risen2-Community-Patch-$Version-signiert.zip"
$out = Join-Path $dir.FullName $name
[IO.File]::Copy($UnsignedZip,$out,$false)
$bundle = [IO.Compression.ZipFile]::Open($out, [IO.Compression.ZipArchiveMode]::Update)
try {
    $bundle.GetEntry($setup).Delete()
    [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($bundle,$SignedSetup,$setup)
} finally { $bundle.Dispose() }

# Re-open both archives and check every entry before exposing a download.
$source = [IO.Compression.ZipFile]::OpenRead($UnsignedZip)
$bundle = [IO.Compression.ZipFile]::OpenRead($out)
try {
    if ($bundle.Entries.Count -ne $fileCount) { throw 'Falsche Anzahl gepackter Dateien.' }
    foreach ($item in $source.Entries) {
        $expected = if ($item.FullName -ceq $setup) { [IO.File]::OpenRead($SignedSetup) } else { $item.Open() }
        $actual = $bundle.GetEntry($item.FullName).Open()
        try {
            if ((Get-FileHash -InputStream $expected).Hash -ne (Get-FileHash -InputStream $actual).Hash) {
                throw "Abweichung im fertigen Paket: $($item.FullName)"
            }
        } finally { $actual.Dispose(); $expected.Dispose() }
    }
} finally { $bundle.Dispose(); $source.Dispose() }

$hash = (Get-FileHash -LiteralPath $out).Hash
[IO.File]::WriteAllText("$out.sha256","$hash  $name"+[Environment]::NewLine,[Text.Encoding]::ASCII)
$lines = [string[]]@(
    "### Setup $Version signiert und geprueft"
    "SignPath Foundation, gueltiger Zeitstempel und $fileCount Dateien geprueft."
    ''
    "| Datei | SHA-256 |"
    "| --- | --- |"
    "| $setup | $((Get-FileHash -LiteralPath $SignedSetup).Hash) |"
    "| $name | $hash |"
    ''
    'Die Dateien liegen zur manuellen Freigabe bereit. Es wurde kein Release veroeffentlicht.'
)
$lines
if ($env:GITHUB_STEP_SUMMARY) { [IO.File]::AppendAllLines($env:GITHUB_STEP_SUMMARY, $lines, [Text.UTF8Encoding]::new($false)) }
