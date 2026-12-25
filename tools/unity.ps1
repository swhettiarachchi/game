# Runs Unity in batch mode and summarises its log.
# -Filter runs only the tests whose full name contains the text. Always run all of them before a commit.
# Usage: powershell -ExecutionPolicy Bypass -File tools\unity.ps1 -Action Check|Setup|Compile|Map|Shots|ShotsLow|Test|PlayTest|Apk|Triangles|Soldiers
param([Parameter(Mandatory)][ValidateSet('Check','Setup','Compile','Map','Shots','ShotsLow','Test','PlayTest','Apk','Triangles','Soldiers','FeelApk','Icons','Feel','Realism','Corner','CornerShots','Posture','Tour','Operator','Moves','SoldierCheck','Trees','Furniture','Base','Textures')][string]$Action, [double]$MinFreeGB = 3, [string]$Filter = '')
$repo    = Split-Path $PSScriptRoot -Parent
$project = Join-Path $repo 'unity'
$version = ((Get-Content "$project\ProjectSettings\ProjectVersion.txt" -TotalCount 1) -split ': ')[1].Trim()
$editor  = @("E:\Unity\$version\Editor\Unity.exe", "$env:ProgramFiles\Unity\Hub\Editor\$version\Editor\Unity.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
$freeGB  = [math]::Round((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB, 1)
"Unity $version : $(if ($editor) { $editor } else { 'NOT INSTALLED' })"
"Free memory: $freeGB GB"
if (-not $editor) { exit 2 }
if ($Action -eq 'Check') { exit 0 }
if ($freeGB -lt $MinFreeGB) { "Less than $MinFreeGB GB of memory is free. Close Chrome and other apps first."; exit 3 }

# C: is nearly full, so Unity's large cache and Gradle files live on E:.
$cache = 'E:\UnityCache\silent-radar\Library'
$library = Join-Path $project 'Library'
if (-not (Test-Path $library)) {
    New-Item -ItemType Directory -Force $cache | Out-Null
    New-Item -ItemType Junction -Path $library -Target $cache | Out-Null
}
$env:GRADLE_USER_HOME = 'E:\UnityCache\gradle'

New-Item -ItemType Directory -Force "$repo\Logs" | Out-Null
$log = "$repo\Logs\unity-$($Action.ToLower()).log"
$unityArgs = @('-batchmode', '-projectPath', "`"$project`"", '-buildTarget', 'Android', '-logFile', "`"$log`"")
switch ($Action) {
    'Setup'   { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.ProjectSetup.Apply' }
    'Compile' { $unityArgs += '-quit' }
    'Map'     { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.MapBuilder.Build' }
    'Shots'   { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.Screenshots.Capture' }
    'ShotsLow' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.Screenshots.CaptureLow' }
    'Test'    { $unityArgs += '-runTests', '-testPlatform', 'EditMode', '-testResults', "`"$repo\Logs\tests.xml`"" }
    'PlayTest' { $unityArgs += '-runTests', '-testPlatform', 'PlayMode', '-testResults', "`"$repo\Logs\playtests.xml`"" }
    'Triangles' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.SceneryCombiner.Report' }
    'Soldiers' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.SoldierImport.Import' }
    'Feel'    { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.WeaponPreview.Build' }
    'Realism' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.RealismAudit.Measure' }
    'Corner'  { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.CornerBuilder.Build' }
    'CornerShots' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.CornerBuilder.Shoot' }
    'Posture' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.PostureAudit.Measure' }
    'Tour'    { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.GameTour.Run' }
    'Operator' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.OperatorImport.Import' }
    'SoldierCheck'  { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.SoldierCheck.Run' }
    'Furniture' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.FurniturePicture.Take' }
    'Textures' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.TextureReport.Write' }
    'Base'    { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.BaseBuilder.Build' }
    'Trees'   { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.TreeBaker.Bake' }
    'Moves'   { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.SoldierMoves.Again' }
    'Icons'   { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.IconStudio.Photograph' }
    'FeelApk' { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.AndroidBuild.FeelApk' }
    'Apk'     { $unityArgs += '-quit', '-executeMethod', 'Game.EditorTools.AndroidBuild.DevelopmentApk' }
}
# DirectX 12 lost the small graphics chip of this PC when 38 soldiers were on screen (25 Dec 2026)
if ($Action -eq 'PlayTest') { $unityArgs += '-force-d3d11' }
if ($Filter) { $unityArgs += '-testFilter', "`"$Filter`"" }
$process = Start-Process $editor -ArgumentList $unityArgs -PassThru -NoNewWindow
$null = $process.Handle
$process.PriorityClass = 'BelowNormal'
# Low-memory guard: stop only this Unity run before Windows runs out of memory and other apps crash.
while (-not $process.WaitForExit(5000)) {
    $spareGB = (Get-CimInstance Win32_OperatingSystem).FreeVirtualMemory / 1MB
    if ($spareGB -lt 1) {
        "Stopped Unity: only $([math]::Round($spareGB, 1)) GB of total memory was left."
        taskkill /PID $process.Id /T /F | Out-Null
        exit 4
    }
}
"Exit code: $($process.ExitCode)"
Select-String -Path $log -Pattern 'error CS|warning CS|Exception:|BuildFailed|No valid Unity Editor license|\[ProjectSetup\]|\[AndroidBuild\]|\[MapBuilder\]|\[Screenshots\]|\[Soldiers\]' | Select-Object -ExpandProperty Line -Unique | Select-Object -First 40
"Full log: $log"
exit $process.ExitCode
