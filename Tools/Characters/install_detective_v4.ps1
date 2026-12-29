# Install original V4 sources, then convert GLB to an FBX which Unity imports natively.
# Run this from the repository root. This script never pushes changes automatically.
param(
    [Parameter(Mandatory = $true)][string]$SourceFolder,
    [string]$BlenderExe = 'C:\Program Files\Blender Foundation\Blender 4.5\blender.exe'
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$src = (Resolve-Path $SourceFolder).Path
$sourceBlend = Join-Path $src 'Detective_V4.blend'
$sourceGlb = Join-Path $src 'Detective_V4.glb'
if (!(Test-Path $sourceBlend) -or !(Test-Path $sourceGlb)) {
    throw 'Both Detective_V4.blend and Detective_V4.glb must exist in SourceFolder.'
}
if (!(Test-Path $BlenderExe)) { throw "Blender not found: $BlenderExe" }
$characters = Join-Path $root 'Blender_Project\Characters\Ha_Minh_Nguyet\V4'
$destination = Join-Path $root 'Unity_Project\Assets\_Project\Chapter01\Resources\DemMot\Detective_V4_GameReady.fbx'
New-Item -ItemType Directory -Force -Path $characters | Out-Null
Copy-Item -LiteralPath $sourceBlend -Destination (Join-Path $characters 'Detective_V4.blend') -Force
Copy-Item -LiteralPath $sourceGlb -Destination (Join-Path $characters 'Detective_V4.glb') -Force
$converter = Join-Path $root 'Tools\Characters\convert_detective_v4.py'
& $BlenderExe -b -t 2 --python $converter -- $sourceGlb $destination
if ($LASTEXITCODE -ne 0 -or !(Test-Path $destination)) { throw 'FBX conversion failed' }
Write-Host 'Done. Inspect materials, orientation and performance in Unity Play Mode before committing assets.'
