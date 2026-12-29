# Run from this repository's root. Source copies remain unchanged.
param(
    [Parameter(Mandatory=$true)][string]$SourceFolder,
    [string]$RiggedFolder,
    [string]$BlenderExe = 'C:\Program Files\Blender Foundation\Blender 4.5\blender.exe'
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$source = (Resolve-Path $SourceFolder).Path
$originalDir = Join-Path $root 'Blender_Project\Characters\Ha_Minh_Nguyet\V4'
$rigDir = Join-Path $root 'Blender_Project\Characters\Ha_Minh_Nguyet\V4_Rigged'
$resourceDir = Join-Path $root 'Unity_Project\Assets\_Project\Chapter01\Resources\DemMot'
foreach($dir in @($originalDir, $rigDir, $resourceDir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
function Copy-Safe($from,$to) {
    if (!(Test-Path -LiteralPath $from)) { throw "Missing file: $from" }
    if (Test-Path -LiteralPath $to) {
        if ((Get-FileHash -LiteralPath $from).Hash -ne (Get-FileHash -LiteralPath $to).Hash) {
            throw "Different file already exists at $to. Back it up and review before replacing."
        }
    } else { Copy-Item -LiteralPath $from -Destination $to }
}
foreach($file in @('Detective_V4.blend','Detective_V4.glb')) {
    Copy-Safe (Join-Path $source $file) (Join-Path $originalDir $file)
}
if ($RiggedFolder) {
    $rigged = (Resolve-Path $RiggedFolder).Path
    foreach($file in @('Detective_V4_Rigged.blend','Detective_V4_Rigged.fbx','rig_report.json')) {
        Copy-Safe (Join-Path $rigged $file) (Join-Path $rigDir $file)
    }
} else {
    if (!(Test-Path -LiteralPath $BlenderExe)) { throw "Blender not found: $BlenderExe" }
    if ((Test-Path (Join-Path $rigDir 'Detective_V4_Rigged.blend')) -or
        (Test-Path (Join-Path $rigDir 'Detective_V4_Rigged.fbx'))) {
        throw 'Rigged output already exists; use -RiggedFolder or back up before regenerating.'
    }
    & $BlenderExe -b -t 4 --python-exit-code 1 --python (Join-Path $PSScriptRoot 'rig_detective_v4.py') -- (Join-Path $originalDir 'Detective_V4.glb') $rigDir
    if ($LASTEXITCODE -ne 0) { throw "Rig generation failed: $LASTEXITCODE" }
}
Copy-Safe (Join-Path $rigDir 'Detective_V4_Rigged.fbx') (Join-Path $resourceDir 'Detective_V4_Rigged.fbx')
Write-Host 'V4 installed locally. Open DemMot.unity, verify Avatar and clips, test Play Mode before staging or pushing assets.'
