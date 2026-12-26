# Run on a second Windows runner with no access to the SignPath environment.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Directory,
    [Parameter(Mandatory)][string]$Archive,
    [Parameter(Mandatory)][ValidatePattern('^[0-9A-Fa-f]{64}$')][string]$ExpectedHash,
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+\.\d+$')][string]$Version
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -AssemblyName System.IO.Compression.FileSystem
if ($Archive -cne "Risen2-Community-Patch-$Version") { throw 'Paketname weicht von der Version ab.' }
$dir = (Resolve-Path -LiteralPath $Directory).Path
$name = 'Risen2-Community-Patch-Setup.exe'
$zip = Join-Path $dir "$Archive.zip"
$exe = Join-Path $dir $name
if ((Get-FileHash -LiteralPath $zip).Hash -ne $ExpectedHash -or
    [IO.File]::ReadAllText("$zip.sha256").TrimEnd() -cne "$ExpectedHash  $Archive.zip") {
    throw 'ZIP oder Pruefsummendatei wurde veraendert.'
}
$bundle = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    $stream = $bundle.GetEntry($name).Open()
    try { $inside = (Get-FileHash -InputStream $stream).Hash }
    finally { $stream.Dispose() }
} finally { $bundle.Dispose() }
if ($inside -ne (Get-FileHash -LiteralPath $exe).Hash) { throw 'Das Setup passt nicht zum Paket.' }
if ((Get-AuthenticodeSignature -LiteralPath $exe).Status -ne 'NotSigned') { throw 'Unsignierte Probe erwartet.' }
$output = Join-Path $dir 'must-not-exist'
$rejected = $false
try {
    & "$PSScriptRoot\Complete-Package.ps1" -UnsignedZip $zip -ExpectedHash $ExpectedHash -SignedSetup $exe -OutputDirectory $output -Version $Version
} catch {
    if ($_.Exception.Message -notlike 'Keine gueltige Authenticode-Signatur*') { throw }
    $rejected = $true
}
if (!$rejected -or (Test-Path -LiteralPath $output)) { throw 'Eine unsignierte Datei wurde zugelassen.' }
'OK Paket und Setup sind identisch zum Build. Die fehlende Signatur verhindert die Freigabe.'
