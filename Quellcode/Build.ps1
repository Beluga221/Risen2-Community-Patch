param([string] $VSRoot, [switch] $Package)
$ErrorActionPreference='Stop'
$oldInclude=$env:INCLUDE
$oldLib=$env:LIB
Push-Location -LiteralPath $PSScriptRoot
try {
    if (!$VSRoot) {
        $where=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
        $VSRoot=& $where -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
    }
    if (!$VSRoot) { throw 'Visual Studio C++ Build Tools fehlen.' }
    $version=(Get-Content -LiteralPath "$VSRoot\VC\Auxiliary\Build\Microsoft.VCToolsVersion.default.txt" -Raw).Trim()
    $vc=Join-Path $VSRoot "VC\Tools\MSVC\$version"
    $kits=Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10'
    $sdk=Get-ChildItem -LiteralPath "$kits\Include" -Directory |
        Where-Object { $_.Name -match '^10\.0\.\d+\.\d+$' -and (Test-Path -LiteralPath "$kits\Lib\$($_.Name)\um\x86\kernel32.lib") } |
        Sort-Object { [version]$_.Name } -Descending | Select-Object -First 1 -ExpandProperty Name
    if (!$sdk) { throw 'Windows SDK mit x86-Bibliotheken fehlt.' }
    $cl=Join-Path $vc 'bin\Hostx64\x86\cl.exe'
    Write-Output ("MSVC {0}, Windows SDK {1}" -f (Get-Item -LiteralPath $cl).VersionInfo.FileVersion,$sdk)
    $env:INCLUDE="$vc\include;$kits\Include\$sdk\ucrt;$kits\Include\$sdk\shared;$kits\Include\$sdk\um"
    $env:LIB="$vc\lib\x86;$kits\Lib\$sdk\ucrt\x86;$kits\Lib\$sdk\um\x86"
    New-Item -ItemType Directory -Force -Path 'build' | Out-Null
    $flags=@('/nologo','/std:c++17','/W4','/WX','/utf-8','/EHsc','/MT','/O2','/guard:cf','/DUNICODE','/D_UNICODE')
    & $cl @flags /Fo:build\NativeTests.obj native\Tests.cpp /link /OUT:build\NativeTests.exe /DYNAMICBASE /NXCOMPAT /GUARD:CF
    if ($LASTEXITCODE) {throw 'Testbuild fehlgeschlagen'}
    $temp=New-Item -ItemType Directory -Path ('build\test-'+[guid]::NewGuid().ToString('N'))
    & .\build\NativeTests.exe $temp.FullName
    if ($LASTEXITCODE) {throw 'Tests fehlgeschlagen'}
    Remove-Item -LiteralPath (Join-Path $temp.FullName 'fixture.dat.bak')
    $csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
    $fx=Split-Path -Parent $csc
    $wpf=@("/reference:$fx\WPF\PresentationFramework.dll","/reference:$fx\WPF\PresentationCore.dll",
        "/reference:$fx\WPF\WindowsBase.dll","/reference:$fx\System.Xaml.dll")
    # Keep local experiments out of the compiler inputs and the release.
    $setupFiles=@('Archives','Dialogue','Engine','Equipment','Extension','Foliage','Items',
                  'GameFolderPicker','Localization','OptionsForm','PatchNotes','Preferences','Recovery','Rules','Setup','World') |
        ForEach-Object { 'setup\'+$_+'.cs' }
    & $csc /nologo /target:exe /codepage:65001 /warnaserror+ /out:build\PreferenceTests.exe /main:PreferenceTests @wpf tests\PreferenceTests.cs @setupFiles
    if ($LASTEXITCODE) {throw 'Testbuild der Einstellungen fehlgeschlagen'}
    & .\build\PreferenceTests.exe $temp.FullName
    if ($LASTEXITCODE) {throw 'Einstellungstests fehlgeschlagen'}
    [IO.Directory]::Delete($temp.FullName,$false)
    & $cl @flags /c /Fo:build\FrameLimit.obj native\FrameLimit.cpp
    if ($LASTEXITCODE) {throw 'Kompilieren der Bildratenbegrenzung fehlgeschlagen'}
    & $cl @flags /LD /Fo:build\Erfolgsfortschritt.obj native\Erfolgsfortschritt.cpp build\FrameLimit.obj /link /OUT:build\Risen2-Erfolgsfortschritt.asi /IMPLIB:build\Risen2-Erfolgsfortschritt.lib /DYNAMICBASE /NXCOMPAT /GUARD:CF /Brepro
    if ($LASTEXITCODE) {throw 'Kompilieren fehlgeschlagen'}
    Get-FileHash 'build\Risen2-Erfolgsfortschritt.asi'
    if ($Package) {
        $manifest=[xml][IO.File]::ReadAllText("$PSScriptRoot\setup\Setup.manifest")
        $setupVersion=$manifest.assembly.assemblyIdentity.version
        if ($setupVersion -notmatch '^\d+\.\d+\.\d+\.\d+$') {throw 'Ungueltige Setup-Version.'}
        $dist=Join-Path $PWD "Risen2-Community-Patch-$setupVersion"
        $surface=@('setup\Harbour.cs','setup\Patcher.xaml','setup\Setup.manifest','setup\Languages.tsv')
        & $csc /nologo /warnaserror+ /optimize+ /codepage:65001 /target:exe /out:build\Harbour.exe setup\Harbour.cs
        if ($LASTEXITCODE) {throw 'Grafikwerkzeug konnte nicht gebaut werden'}
        & .\build\Harbour.exe build\Kuestenlinie.png build\Segler.ico
        if ($LASTEXITCODE) {throw 'Grafiken konnten nicht erstellt werden'}
        $resources=@('/win32manifest:setup\Setup.manifest','/win32icon:build\Segler.ico',
            '/resource:build\Kuestenlinie.png,coast.png','/resource:setup\Patcher.xaml,patcher.xaml',
            '/resource:setup\Languages.tsv,languages.tsv')
        $changes=Join-Path $PSScriptRoot 'Spielkorrekturen.txt'
        if(!(Test-Path -LiteralPath $changes)){$changes=Join-Path $PSScriptRoot '..\Spielkorrekturen.txt'}
        $resources+="/resource:$changes,changes.txt"
        $name='Risen2-Community-Patch-Setup.exe'
        $installer=Join-Path $dist $name
        $loader='build\UAL-10.1.4.dll'
        $license='build\Ultimate-ASI-Loader-LICENSE.txt'
        if (!(Test-Path -LiteralPath $loader)) {
            $loader=Join-Path $PSScriptRoot 'vendor\UAL-10.1.4.bin'
            $license=Join-Path $PSScriptRoot '..\Ultimate-ASI-Loader-LICENSE.txt'
        }
        if((Get-FileHash -LiteralPath $loader).Hash -ne '7212BAAB459E5BD9B648F03AFA11D29869A71D8A1578E679F7479CA0BCBD83FA'){throw 'Loader-Hash falsch'}
        if((Get-FileHash -LiteralPath $license).Hash -ne 'CECA73C504E39084B0B80D2A437AEA9988313D1915418D3C629C3E4A8313F5A1'){throw 'Loader-Lizenz fehlt oder wurde geaendert'}
        New-Item -ItemType Directory -Force -Path $dist | Out-Null
        Copy-Item -LiteralPath $license -Destination $dist -Force
        $ownLicense=Join-Path $PSScriptRoot '..\LICENSE'
        if (!(Test-Path -LiteralPath $ownLicense -PathType Leaf)) { throw 'Projektlizenz fehlt.' }
        Copy-Item -LiteralPath $ownLicense -Destination $dist -Force
        $template=Get-Content 'setup\Engine.cs' -Raw -Encoding UTF8
        $template.Replace('@ASI_HASH@',(Get-FileHash 'build\Risen2-Erfolgsfortschritt.asi').Hash).Replace('@INI_HASH@',(Get-FileHash 'native\version.ini').Hash) | Set-Content -LiteralPath 'build\Engine.cs' -Encoding UTF8
        $sources=$setupFiles | Where-Object { $_ -ne 'setup\Engine.cs' }
        & $csc /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /warnaserror+ @wpf @resources "/out:$installer" "/resource:$loader,version.dll" "/resource:$license,license.txt" /resource:native\version.ini,version.ini /resource:build\Risen2-Erfolgsfortschritt.asi,counter.asi build\Engine.cs @sources
        if ($LASTEXITCODE) {throw 'Setup konnte nicht gebaut werden'}
        if ([Diagnostics.FileVersionInfo]::GetVersionInfo($installer).FileVersion -ne $setupVersion) {
            throw 'Die Versionen von Setup.cs und Setup.manifest stimmen nicht ueberein.'
        }
        # Exercise the actual packaged setup with synthetic language files.
        # This test also runs on GitHub without Steam or any game assets.
        & $csc /nologo /target:exe /codepage:65001 /warnaserror+ @wpf /out:build\PatcherTests.exe tests\PatcherTests.cs tests\LanguageTests.cs
        if ($LASTEXITCODE) {throw 'Sprachtests konnten nicht gebaut werden'}
        & .\build\PatcherTests.exe $installer --languages
        if ($LASTEXITCODE) {throw 'Sprachtests fehlgeschlagen'}
        $src=Join-Path $dist 'Quellcode'
        New-Item -ItemType Directory -Force -Path "$src\native","$src\setup","$src\vendor","$src\tests" | Out-Null
        Copy-Item -LiteralPath $loader -Destination "$src\vendor\UAL-10.1.4.bin" -Force
        $native=@('native\Counters.h','native\Profile.h','native\Erfolgsfortschritt.cpp','native\Tests.cpp','native\version.ini',
            'native\FramePacer.h','native\FrameLimit.cpp','native\FrameOptions.h','native\FrameOptionsTests.h',
            'native\Pistol.h','native\PistolGame.h','native\PistolTests.h',
            'native\MonkeyTrainer.h','native\MonkeyTrainerTests.h')
        Copy-Item -LiteralPath 'Build.ps1','Test-Installation.ps1' -Destination $src -Force
        Copy-Item -LiteralPath $native -Destination "$src\native" -Force
        Copy-Item -LiteralPath $setupFiles -Destination "$src\setup" -Force
        Copy-Item -LiteralPath $surface -Destination "$src\setup" -Force
        Copy-Item -LiteralPath 'tests\PreferenceTests.cs','tests\PatcherTests.cs','tests\LanguageTests.cs','tests\verify.py' -Destination "$src\tests" -Force
        # Keep the player instructions next to the setup and the build notes in the source folder.
        $docs=@('INSTALL.txt','Liesmich.txt','Spielkorrekturen.txt')
        foreach($file in $docs) {
            $from=Join-Path $PSScriptRoot $file
            if(!(Test-Path -LiteralPath $from)){$from=Join-Path $PSScriptRoot "..\$file"}
            Copy-Item -LiteralPath $from -Destination $dist -Force
        }
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'README.md') -Destination $src -Force
        # Explicit inputs only. Never include a developer's test archives,
        # local builds or unrelated files left in a previous output folder.
        $code=@('Build.ps1','Test-Installation.ps1','vendor\UAL-10.1.4.bin','tests\PreferenceTests.cs','tests\PatcherTests.cs','tests\LanguageTests.cs','tests\verify.py')+$native+@('README.md')
        $code+=$setupFiles+$surface
        $inputs=@($name,'LICENSE','Ultimate-ASI-Loader-LICENSE.txt')+$docs+@($code | ForEach-Object {'Quellcode\'+$_})
        Add-Type -AssemblyName System.IO.Compression
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $tempZip=Join-Path $PWD ('build\package-'+[Guid]::NewGuid().ToString('N')+'.zip')
        $zip=[IO.Compression.ZipFile]::Open($tempZip,[IO.Compression.ZipArchiveMode]::Create)
        try {
            foreach($rel in $inputs){
                [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,(Join-Path $dist $rel),$rel.Replace('\','/'),[IO.Compression.CompressionLevel]::Optimal)
            }
        } finally { $zip.Dispose() }
        if([IO.File]::Exists("$dist.zip")){[IO.File]::Replace($tempZip,"$dist.zip",[System.Management.Automation.Language.NullString]::Value)}
        else {[IO.File]::Move($tempZip,"$dist.zip")}
        $hash=(Get-FileHash -LiteralPath "$dist.zip" -Algorithm SHA256).Hash
        [IO.File]::WriteAllText("$dist.zip.sha256",$hash+'  '+[IO.Path]::GetFileName("$dist.zip")+[Environment]::NewLine,[Text.Encoding]::ASCII)
    }
} finally {
    $env:INCLUDE=$oldInclude
    $env:LIB=$oldLib
    Pop-Location
}
