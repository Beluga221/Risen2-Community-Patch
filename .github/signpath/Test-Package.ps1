# Windows PowerShell 5.1. Run in a Git checkout immediately after Build.ps1 -Package.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = (Resolve-Path -LiteralPath "$PSScriptRoot\..\..").Path
$src = Join-Path $root 'Quellcode'
$setup = 'Risen2-Community-Patch-Setup.exe'
$manifest = [xml][IO.File]::ReadAllText("$src\setup\Setup.manifest")
$version = $manifest.assembly.assemblyIdentity.version
if ($version -cnotmatch '^\d+\.\d+\.\d+\.\d+$') { throw 'Falsche Manifestversion.' }
$base = "Risen2-Community-Patch-$version"
$exe = Join-Path $src "$base\$setup"
$zip = Join-Path $src "$base.zip"
$info = [Diagnostics.FileVersionInfo]::GetVersionInfo($exe)
if ($info.ProductName -cne 'Risen 2 Community-Patch' -or $info.OriginalFilename -cne $setup -or
    $info.ProductVersion -cne $version -or $info.FileVersion -cne $version) {
    throw 'Produkt, Dateiname oder Version weichen vom Manifest ab.'
}
if ((Get-AuthenticodeSignature -LiteralPath $exe).Status -ne 'NotSigned') {
    throw 'Es wurde ein frisch gebautes, unsigniertes Setup erwartet.'
}

# The SignPath artifact must select just our setup inside the GitHub artifact.
$spec = [xml][IO.File]::ReadAllText("$PSScriptRoot\installer.xml")
$rule = $spec.'artifact-configuration'.'zip-file'.'pe-file'
if ($spec.DocumentElement.NamespaceURI -cne 'http://signpath.io/artifact-configuration/v1' -or
    $spec.SelectNodes('//*[local-name()="authenticode-sign"]').Count -ne 1 -or
    $rule.SelectNodes('./*[local-name()="authenticode-sign"]').Count -ne 1 -or
    $rule.path -cne $setup -or $rule.'original-filename' -cne $setup -or
    $rule.'product-name' -cne $info.ProductName -or $rule.'product-version' -cne '${version}' -or
    $rule.'file-version' -cne '${version}') { throw 'SignPath-Regel und Setup stimmen nicht ueberein.' }

$assets = @{
    'counter.asi' = "$src\build\Risen2-Erfolgsfortschritt.asi"
    'version.ini' = "$src\native\version.ini"
    'version.dll' = "$src\vendor\UAL-10.1.4.bin"
    'license.txt' = "$root\Ultimate-ASI-Loader-LICENSE.txt"
    'patcher.xaml' = "$src\setup\Patcher.xaml"
    'coast.png' = "$src\build\Kuestenlinie.png"
    'changes.txt' = "$root\Spielkorrekturen.txt"
}
$assembly = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($exe))
if ($assembly.GetManifestResourceNames().Count -ne $assets.Count) { throw 'Unerwartete Ressourcen im Setup.' }
foreach ($name in $assets.Keys) {
    $stream = $assembly.GetManifestResourceStream($name)
    if (!$stream) { throw "Ressource fehlt: $name" }
    try { $hash = (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash }
    finally { $stream.Dispose() }
    if ($hash -ne (Get-FileHash -LiteralPath $assets[$name]).Hash) { throw "Ressource geaendert: $name" }
}
$expected = @{}
foreach ($rel in @('LICENSE','Ultimate-ASI-Loader-LICENSE.txt','Liesmich.txt','Spielkorrekturen.txt')) {
    $expected.Add($rel, (Join-Path $root $rel))
}
$expected.Add($setup, $exe)
$tracked = @(git -C $root -c core.quotepath=false ls-files -- Quellcode/)
if ($LASTEXITCODE -ne 0 -or $tracked.Count -eq 0) { throw 'Kein Quellcode im Git-Checkout.' }
foreach ($rel in $tracked) { $expected.Add($rel,(Join-Path $root $rel)) }
$zipHash = (Get-FileHash -LiteralPath $zip).Hash
if ([IO.File]::ReadAllText("$zip.sha256").TrimEnd() -cne "$zipHash  $base.zip") { throw 'Falsche ZIP-Pruefsumme.' }
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    $count = $archive.Entries.Count
    foreach ($entry in $archive.Entries) {
        $rel = $entry.FullName
        if ($expected.Keys -cnotcontains $rel) { throw "Doppelte oder unerwartete Datei: $rel" }
        $s = $entry.Open()
        try { $entryHash = (Get-FileHash -InputStream $s).Hash }
        finally { $s.Dispose() }
        if ($entryHash -ne (Get-FileHash -LiteralPath $expected[$rel]).Hash) { throw "ZIP-Inhalt weicht ab: $rel" }
        $expected.Remove($rel)
    }
    if ($expected.Count) { throw "Dateien fehlen: $($expected.Keys -join ', ')" }
} finally { $archive.Dispose() }

$setupHash = (Get-FileHash -LiteralPath $exe).Hash
$moduleHash = (Get-FileHash -LiteralPath $assets['counter.asi']).Hash
$summary = @(
    "### Setup $version (unsignierter Build)"
    "Alle $count Dateien im ZIP, beide Lizenzen und die sieben eingebetteten Dateien wurden mit Build und Quellcode abgeglichen."
    ''
    '| Datei | SHA-256 |'
    '| --- | --- |'
    "| Setup | $setupHash |"
    "| Spielmodul | $moduleHash |"
    "| ZIP | $zipHash |"
)
$summary
$utf8 = [Text.UTF8Encoding]::new($false)
if ($env:GITHUB_STEP_SUMMARY) { [IO.File]::AppendAllLines($env:GITHUB_STEP_SUMMARY, [string[]]$summary, $utf8) }
if ($env:GITHUB_OUTPUT) {
    [IO.File]::AppendAllLines($env:GITHUB_OUTPUT, [string[]]@("version=$version","archive=$base","sha256=$zipHash"), $utf8)
}
