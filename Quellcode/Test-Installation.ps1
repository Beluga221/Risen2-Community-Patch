param(
    [Parameter(Mandatory=$true)] [string] $Spielordner,
    [string] $Setup,
    [string[]] $Vorversion,
    [string] $Python,
    [switch] $Oberflaeche
)
$ErrorActionPreference='Stop'
if(!$Setup) {
    $manifest=[xml][IO.File]::ReadAllText("$PSScriptRoot\setup\Setup.manifest")
    $Setup=Join-Path $PSScriptRoot "Risen2-Community-Patch-$($manifest.assembly.assemblyIdentity.version)\Risen2-Community-Patch-Setup.exe"
    if(!(Test-Path -LiteralPath $Setup -PathType Leaf)){
        $Setup=Join-Path $PSScriptRoot '..\Risen2-Community-Patch-Setup.exe'
    }
}
# Resolve the exact installer under test even if another setup with the
# same type names has already been loaded in this PowerShell session.
$assembly=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $Setup).Path))
$testedEngine=$assembly.GetType('CommunityPatch.Engine',$true)
Write-Output ("Setup "+$assembly.GetName().Version)
$testRoot=New-Item -ItemType Directory -Path (Join-Path $PSScriptRoot ('build\Probe-'+[guid]::NewGuid().ToString('N')))
$root=$testRoot.FullName
$base=@('system\Risen2.exe','data\common\templates.pak','data\common\templates.p00','data\common\projects.pak','data\common\projects.p00','data\compiled\strings.pak','data\compiled\library.pak','data\compiled\library.p00')
$extras=@('data\common\templates.p01','data\common\projects.p01','data\compiled\library.p01','data\compiled\strings.p00','system\version.dll','system\version.ini','system\scripts\Risen2-Erfolgsfortschritt.asi')
$trial=Join-Path $root 'trial'
$generated=@('library.p01','library.opt1','library.opt2','library.opt3','templates.p01','templates.trees','projects.p01','projects.trees','strings.p00')
function Invoke-CommunityCheck([string] $mode,[int] $parts=3) { $testedEngine::Run($root,$mode,$parts) }
function Assert-CommunityTest([bool] $ok,[string] $name) { if (!$ok){throw $name}; Write-Output "OK $name" }
function Confirm-CommunityConflict([string] $mode,[string] $message) {
    $caught=$false
    try { Invoke-CommunityCheck $mode } catch { if($_.Exception.GetBaseException().Message -notlike $message){throw}; $caught=$true }
    Assert-CommunityTest $caught $message
}
try {
    foreach ($rel in $base) {
        $dst=Join-Path $root $rel
        [IO.Directory]::CreateDirectory((Split-Path -Parent $dst))|Out-Null
        Copy-Item -LiteralPath (Join-Path $Spielordner $rel) -Destination $dst
    }
    Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like '*7 Dateien*') 'Neue Installation'
    Assert-CommunityTest (!$testedEngine::HasLimiter($root)) 'Kein FPS-Limit ohne Installation'
    $conflict=Join-Path $root 'data\compiled\library.p02'
    Set-Content -LiteralPath $conflict -Value 'andere mod'
    Confirm-CommunityConflict Installieren 'Zus*Spielarchiv*'
    Remove-Item -LiteralPath $conflict
    $conflict=Join-Path $root 'data\common\projects.p01'
    Set-Content -LiteralPath $conflict -Value 'unrelated world'
    Confirm-CommunityConflict Installieren 'Fremde*'
    Assert-CommunityTest ((Get-Content -LiteralPath $conflict -Raw).Trim() -eq 'unrelated world') 'Fremde Welt erhalten'
    Remove-Item -LiteralPath $conflict
    $conflict=Join-Path $root 'data\compiled\strings.p00'
    Set-Content -LiteralPath $conflict -Value 'existing mod'
    Confirm-CommunityConflict Installieren 'Fremde*'
    Assert-CommunityTest (!(Test-Path -LiteralPath (Join-Path $root 'data\common\templates.p01'))) 'Kein Teilzustand bei Konflikt'
    Remove-Item -LiteralPath $conflict
    Invoke-CommunityCheck Installieren 1
    Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like '*4 Dateien*') 'Upgrade vom eingebauten Zaehler'
    Assert-CommunityTest ($testedEngine::HasLimiter($root)) '60-FPS-Limit mit Zaehler ohne Spielarchive verfuegbar'
    foreach($previousSetup in $Vorversion) {
        $null=Invoke-CommunityCheck Entfernen
        $old=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $previousSetup).Path))
        $version=$old.GetName().Version.ToString(3)
        if ($version -notin '0.3.0','0.4.0','0.4.1','0.4.2','0.4.3','0.5.0') {throw 'Unbekannte Vorversion.'}
        $engine=$old.GetType('CommunityPatch.Engine')
        if ($version -eq '0.5.0') {
            # Only strings.p00 needs updating. Preserve the verified module
            # from either toolchain, the loader and all optional settings.
            $v=$old.GetName().Version.ToString()
            $null=$engine.GetMethod('RunWithOptions').Invoke($null,[object[]]@([string]$root,'Installieren',[int]3,[int]7))
            $before=@{}
            foreach ($rel in $extras) { $before[$rel]=(Get-FileHash -LiteralPath (Join-Path $root $rel)).Hash }
            Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like '*Spielkorrekturen erkannt*0.5.1*') "Sprachupdate fuer $v erkannt"
            Assert-CommunityTest ((Invoke-CommunityCheck Pruefen 1) -like '*3 von 3*') "Zaehler aus $v bleibt kompatibel"
            Assert-CommunityTest ($testedEngine::HasLimiter($root)) "FPS-Limit mit $v erkannt"
            $null=Invoke-CommunityCheck Installieren
            Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like '*7 von 7*0.5.1*') "Sprachupdate von $v"
            Assert-CommunityTest (($testedEngine::GetOptions($root) -eq 7) -and ((Invoke-CommunityCheck Installieren) -like '*schon*')) "Optionen von $v bleiben erhalten"
            foreach ($rel in $extras) {
                $changed=$before[$rel] -ne (Get-FileHash -LiteralPath (Join-Path $root $rel)).Hash
                if ($changed -ne ($rel -eq $extras[3])) { throw "Unerwartetes Update: $rel" }
            }
            $moduleFile=Join-Path $root $extras[6]
            $intact=[IO.File]::ReadAllBytes($moduleFile)
            [IO.File]::AppendAllText($moduleFile,'test')
            Assert-CommunityTest (!$testedEngine::HasLimiter($root)) "Manipuliertes Modul von $v abgewiesen"
            Confirm-CommunityConflict Installieren 'Fremde*'
            Confirm-CommunityConflict Entfernen 'Fremde*'
            [IO.File]::WriteAllBytes($moduleFile,$intact)
            $null=Invoke-CommunityCheck Entfernen
            Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like '*7 Dateien*') "$v sauber entfernt"
            continue
        }
        # A locked ASI forces rollback after all archive changes, including
        # restoring existing variants and removing newly generated archives.
        $lockedFile='system\scripts\Risen2-Erfolgsfortschritt.asi'
        if($version -eq '0.3.0') {
            $null=$engine.GetMethod('Run').Invoke($null,[object[]]@([string]$root,'Installieren',[int]3))
            $flags=0
        } else {
            if($version -in '0.4.0','0.4.2','0.4.3') {
                # The 0.4.0 and 0.4.1 library variants share all four hashes.
                $variants=if($version -eq '0.4.3'){0..7}else{0..2}
                foreach($choice in $variants) {
                    $null=$engine.GetMethod('RunWithOptions').Invoke($null,[object[]]@([string]$root,'Installieren',[int]2,[int]$choice))
                    Assert-CommunityTest ($testedEngine::GetOptions($root) -eq $choice) "Alte Bibliothek $choice erkannt"
                    Assert-CommunityTest ((Invoke-CommunityCheck Pruefen 2) -like '*erkannt*0.5.1*') "Update der Spielkorrekturen $choice erkannt"
                    if($version -eq '0.4.3') {
                        $null=Invoke-CommunityCheck Installieren 2
                        Assert-CommunityTest (($testedEngine::GetOptions($root) -eq $choice) -and ((Invoke-CommunityCheck Pruefen 2) -like '*4 von 4*0.5.1*')) "0.4.3 auf 0.5.1 mit Spieloptionen $choice"
                        $null=Invoke-CommunityCheck Entfernen 2
                    }
                }
                $null=Invoke-CommunityCheck Entfernen 2
                foreach($file in $extras[0..3]) {
                    if(Test-Path -LiteralPath (Join-Path $root $file)) {throw "Altes Archiv nicht entfernt: $file"}
                }
            }
            $null=$engine.GetMethod('RunWithOptions').Invoke($null,[object[]]@([string]$root,'Installieren',[int]3,[int]7))
            $flags=7
        }
        Assert-CommunityTest ($testedEngine::GetOptions($root) -eq $flags) "Optionen von $version vor dem Update erkannt"
        Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like "*$version erkannt*0.5.1*") "Update von $version erkannt"
        if($version -eq '0.4.3') {
            Assert-CommunityTest ($testedEngine::HasLimiter($root)) '60-FPS-Limit mit 0.4.3 verfuegbar'
            Assert-CommunityTest ((Invoke-CommunityCheck Pruefen 1) -like '*0.4.3 erkannt*0.5.1*Beute*') 'Update-Hinweis zur Originalbeute'
        } elseif($version -eq '0.4.2') {
            Assert-CommunityTest ($testedEngine::HasLimiter($root)) '60-FPS-Limit bereits mit 0.4.2 verfuegbar'
            Assert-CommunityTest ((Invoke-CommunityCheck Pruefen 1) -like '*0.4.2 erkannt*Affentrainer*0.5.1*') 'Update-Hinweis zur Affentrainer-Korrektur'
        } elseif($version -eq '0.4.1') {
            Assert-CommunityTest ($testedEngine::HasLimiter($root)) '60-FPS-Limit bereits mit 0.4.1 verfuegbar'
            Assert-CommunityTest ((Invoke-CommunityCheck Pruefen 1) -like '*0.4.1 erkannt*Pistolenreparatur*0.5.1*') 'Update-Hinweis zur Pistolenreparatur'
        } else {
            Assert-CommunityTest (!$testedEngine::HasLimiter($root)) "Kein 60-FPS-Limit mit altem Zaehler $version"
        }
        Assert-CommunityTest ((Invoke-CommunityCheck Pruefen 1) -like '*erkannt*0.5.1*') 'Update auch bei Auswahl des Zaehlers allein'
        $previous=@{}
        foreach($file in $extras) {
            $p=Join-Path $root $file
            if(Test-Path -LiteralPath $p){$previous[$file]=(Get-FileHash -LiteralPath $p).Hash}
        }
        $hold=[IO.File]::Open((Join-Path $root $lockedFile),[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::Read)
        $locked=$false
        try { $null=$testedEngine::RunWithOptions($root,'Installieren',3,0) }
        catch [System.IO.IOException] { $locked=$true }
        finally { $hold.Dispose() }
        Assert-CommunityTest $locked "Sperre von $lockedFile loest Abbruch aus"
        foreach($file in $extras) {
            $p=Join-Path $root $file
            if ($previous.ContainsKey($file)) {
                if((Get-FileHash -LiteralPath $p).Hash -ne $previous[$file]) {throw "Rollback $file"}
            } elseif(Test-Path -LiteralPath $p) {throw "Rollback $file"}
        }
        Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like "*$version erkannt*") "Rollback auf alle Dateien von $version"
        $null=Invoke-CommunityCheck Installieren
        Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like '*7 von 7*0.5.1*') "Update von $version auf 0.5.1"
        Assert-CommunityTest ((Get-FileHash -LiteralPath (Join-Path $root $extras[6])).Hash -ne $previous[$extras[6]]) "Spielmodul aus $version ersetzt"
        Assert-CommunityTest ((Get-FileHash -LiteralPath (Join-Path $root $extras[2])).Hash -ne $previous[$extras[2]]) "Dialogarchiv aus $version ersetzt"
        Assert-CommunityTest ($testedEngine::HasLimiter($root)) "60-FPS-Limit nach Update von $version verfuegbar"
        Assert-CommunityTest ($testedEngine::GetOptions($root) -eq $flags) "Spieloptionen aus $version erhalten"
        if($version -in '0.4.0','0.4.1','0.4.2','0.4.3') {
            $kept=((Get-FileHash -LiteralPath (Join-Path $root $extras[3])).Hash -eq $previous[$extras[3]])
            Assert-CommunityTest (!$kept) "Textarchiv aus $version aktualisiert"
            Assert-CommunityTest ((Get-FileHash -LiteralPath (Join-Path $root $extras[1])).Hash -ne $previous[$extras[1]]) "Weltarchiv aus $version ersetzt"
            foreach($file in $extras[0,4,5]) {
                if((Get-FileHash -LiteralPath (Join-Path $root $file)).Hash -ne $previous[$file]) {throw "Update: $file"}
            }
            $null=$testedEngine::RunWithOptions($root,'Installieren',2,0)
        } else {
            Assert-CommunityTest ((Get-FileHash -LiteralPath (Join-Path $root $extras[3])).Hash -ne $previous[$extras[3]]) 'Textarchiv aus 0.3.0 aktualisiert'
        }
    }
    Invoke-CommunityCheck Installieren
    Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like '*7 von 7*') 'Beide Teile installiert'
    Assert-CommunityTest ((Invoke-CommunityCheck Installieren) -like '*schon*') 'Wiederholung'
    if($Python) {
        [IO.Directory]::CreateDirectory($trial)|Out-Null
        foreach($rel in $extras[0..3]){
            Copy-Item -LiteralPath (Join-Path $root $rel) -Destination $trial
        }
    }
    foreach($flags in @(1,2,3,4,5,6,7,0)) {
        $null=$testedEngine::RunWithOptions($root,'Installieren',2,$flags)
        Assert-CommunityTest (($testedEngine::GetOptions($root) -eq $flags) -and ((Invoke-CommunityCheck Pruefen) -like '*7 von 7*')) "Spieloptionen $flags"
        if($Python -and $flags -in 1,2,3) {
            Copy-Item -LiteralPath (Join-Path $root 'data\compiled\library.p01') -Destination (Join-Path $trial "library.opt$flags")
        }
        if($Python -and $flags -eq 4) {
            foreach($file in 'projects','templates'){
                Copy-Item -LiteralPath (Join-Path $root "data\common\$file.p01") -Destination (Join-Path $trial "$file.trees")
            }
        }
    }
    if($Python) {
        & $Python -X utf8 (Join-Path $PSScriptRoot 'tests\verify.py') $root $trial
        if($LASTEXITCODE) {throw 'Datenpruefung fehlgeschlagen'}
        foreach($file in $generated){Remove-Item -LiteralPath (Join-Path $trial $file)}
        [IO.Directory]::Delete($trial,$false)
    }
    $altered=Join-Path $root 'system\version.ini'
    Add-Content -LiteralPath $altered -Value 'test'
    Assert-CommunityTest (!$testedEngine::HasLimiter($root)) 'Kein FPS-Limit mit veraenderter Loader-Konfiguration'
    Confirm-CommunityConflict Entfernen 'Fremde*'
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'native\version.ini') -Destination $altered -Force
    Remove-Item -LiteralPath (Join-Path $root 'data\compiled\library.p01')
    Invoke-CommunityCheck Installieren
    Assert-CommunityTest ((Invoke-CommunityCheck Pruefen) -like '*7 von 7*') 'Fehlende Datei wiederhergestellt'
    Invoke-CommunityCheck Entfernen 2
    Assert-CommunityTest ((Invoke-CommunityCheck Pruefen 1) -like '*3 von 3*') 'Zaehler erhalten'
    Invoke-CommunityCheck Installieren 2
    Invoke-CommunityCheck Entfernen 1
    Assert-CommunityTest (!$testedEngine::HasLimiter($root)) 'Nach Entfernen des Zaehlers ist das FPS-Limit nicht verfuegbar'
    Assert-CommunityTest ((Invoke-CommunityCheck Pruefen 2) -like '*4 von 4*') 'Korrekturen erhalten'
    Invoke-CommunityCheck Entfernen
    Assert-CommunityTest (@(Get-ChildItem -LiteralPath $root -File -Recurse).Count -eq $base.Count) 'Vollstaendig entfernt'
    foreach ($rel in $base) {
        if ((Get-FileHash -LiteralPath (Join-Path $root $rel)).Hash -ne (Get-FileHash -LiteralPath (Join-Path $Spielordner $rel)).Hash) {throw $rel}
    }
    'OK Alle Originaldateien unveraendert'
    if($Oberflaeche) {
        $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
        $wpf=@("/reference:$fx\WPF\PresentationFramework.dll","/reference:$fx\WPF\PresentationCore.dll",
            "/reference:$fx\WPF\WindowsBase.dll","/reference:$fx\System.Xaml.dll")
        $program=Join-Path $root 'PatcherTests.exe'
        try {
            & "$fx\csc.exe" /nologo /target:exe /codepage:65001 /warnaserror+ @wpf "/out:$program" (Join-Path $PSScriptRoot 'tests\PatcherTests.cs') (Join-Path $PSScriptRoot 'tests\LanguageTests.cs')
            if($LASTEXITCODE){throw 'Fenstertest konnte nicht gebaut werden'}
            & $program (Resolve-Path -LiteralPath $Setup).Path $root
            if($LASTEXITCODE){throw 'Fenstertest fehlgeschlagen'}
        } finally {
            if([IO.File]::Exists($program)){[IO.File]::Delete($program)}
        }
    }
} finally {
    if ((Split-Path -Parent $root) -ne (Join-Path $PSScriptRoot 'build') -or (Split-Path -Leaf $root) -notmatch '^Probe-[0-9a-f]{32}$') {throw 'Pfad nicht erwartet'}
    if([IO.Directory]::Exists($trial)){
        foreach($file in $generated){[IO.File]::Delete((Join-Path $trial $file))}
        [IO.Directory]::Delete($trial,$false)
    }
    foreach ($rel in $base+$extras+@('data\compiled\library.p02')) {
        $file=Join-Path $root $rel
        if(Test-Path -LiteralPath $file -PathType Leaf){Remove-Item -LiteralPath $file}
    }
    foreach ($rel in 'system\scripts','system','data\common','data\compiled','data','.') {
        $dir=[IO.Path]::GetFullPath((Join-Path $root $rel))
        if([IO.Directory]::Exists($dir)){[IO.Directory]::Delete($dir,$false)}
    }
}
