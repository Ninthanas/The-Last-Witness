# Detective V4 – Female Humanoid rig (first pass)

Target: Hạ Minh Nguyệt, 1.69 m. Preserves both original V4 source files. Separate rigged Blender/FBX files, not an overwrite. The original mesh has 2,080,960 triangles; the reduced rig has 109,998. Skeleton: 22 bones (21 deform), maximum 4 weights per vertex. Six original, in-place test actions at 30 fps: TLW_Idle, TLW_Walk, TLW_Run, TLW_Inspect, TLW_Reach, TLW_Talk.

## Local installation (does not push)
The rigged FBX and compressed Blender file are included. Open Unity_Project directly. The original high-resolution sources and third-party clips are separate. For an optional rebuild in a clean checkout without generated files, use PowerShell (repo root):
```powershell
powershell -ExecutionPolicy Bypass -File .\Tools\Characters\install_detective_v4_rig.ps1 -SourceFolder "C:\path\to\original_V4" -RiggedFolder "C:\path\to\rigged_bundle"
```
Omit -RiggedFolder to generate the rig locally in Blender 4.5 using the included Python script. The script will stop if a different file already exists rather than overwrite it. Verify Git LFS setup before pushing original and generated binary assets.

## Free animation pack to obtain through the Unity account
- [Human Basic Motions FREE](https://assetstore.unity.com/packages/3d/animations/human-basic-motions-free-154271) – Kevin Iglesias, 15.3 MB, 118 animation files; masculine/feminine versions, standing idle, walk/run/sprint/turn, talk, avatar masks, Humanoid; store lists Unity 6 and Built-in/URP/HDRP compatibility. **Acquired on December 29, 2026:** the signed-in Asset Store showed "You purchased this item on Dec 29, 2026" and "Open in Unity" for the free package. **Not downloaded or imported into the Windows Unity project:** the browser cannot launch the local Unity editor. In Unity Editor > Window > Package Management > Package Manager > My Assets > Download > Import. Import only the animation clips and masks needed; do not overwrite project settings, input, player controller or render pipeline.
- [MC Sample](https://assetstore.unity.com/packages/3d/animations/mc-sample-believable-3d-animations-by-mocap-central-291284) – optional 120+ Humanoid mocap examples (25.5 MB), listing shows URP compatibility only, so avoid importing its demo scene/materials into this Built-in project.
- Do not publish raw Unity Asset Store packages/animation assets into the public GitHub repository. Keep licensed third-party assets local, or in an appropriate access-restricted workflow if the license permits. Track acquisition instructions and metadata instead.

## Unity acceptance
1. Verify FBX Rig > Humanoid > Configure: all mandatory limbs green and valid T pose. Verify its six clip imports and portrait/coat texture assignments. Materials need review (FBX does not fully preserve glTF metallic-roughness).
2. Play DemMot.unity; female selection must show the new animated model, male selection and existing fallback remain unchanged. The importer and runtime guard retain original female proxy if missing/invalid Avatar or Idle.
3. Retarget the feminine store animations once obtained. Free navigation uses a shadows-only rig with Idle and Walk blended by actual planar motion. Other clips remain for testing. Do not introduce root motion into the existing CharacterController. Evaluate in-place movement, foot IK, coat/hand clearance, idle-to-walk transitions and frame time before connecting additional animation states or showing the third-person avatar.
4. Manually refine coat, shoulders, hands/fingers and face. No independent finger or facial bones, no cloth simulation. Procedural test clips are not production-quality motion capture. Do not call this final.

Blender: rig generated and six actions baked; weight checks passed; FBX reimport validated 22 bones, six clips and Armature modifiers. Unity Editor and Windows Play Mode are NOT TESTED here.
