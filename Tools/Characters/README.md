**Update:** A separate 22-bone V4 rig and six test actions are now available. For the recommended animated workflow, see [RIGGING_README.md](RIGGING_README.md). The static workflow below is retained as fallback only.

# Detective V4 — Hạ Minh Nguyệt / Chapter 01

The scene already supports selecting Hạ Minh Phong or Hạ Minh Nguyệt. This integration replaces **only the female selection preview geometry**, using the approved V4 appearance, while leaving the male character and first-person gameplay logic intact. Without the converted FBX, the scene keeps its existing female proxy model.

## Install two original V4 files

Place `Detective_V4.blend` and `Detective_V4.glb` together in any folder, then from the repository root run:

```powershell
powershell -ExecutionPolicy Bypass -File .\Tools\Characters\install_detective_v4.ps1 -SourceFolder "C:\path\to\V4"
```

The script preserves the original files at:

- `Blender_Project/Characters/Ha_Minh_Nguyet/V4/Detective_V4.blend`
- `Blender_Project/Characters/Ha_Minh_Nguyet/V4/Detective_V4.glb`

and creates the Unity-importable file:

- `Unity_Project/Assets/_Project/Chapter01/Resources/DemMot/Detective_V4_GameReady.fbx`

## Validation

Open `Unity_Project/Assets/_Project/Chapter01/DemMot/DemMot.unity`. Press Play. Check the V4 female model in character selection, the male selection, the camera, materials and first-person investigation. FBX PBR embedded textures may require Unity's **Extract Materials / Extract Textures** workflow. The original GLB has **no rigging, skeleton or animation**, and approximately **2.08 million triangles**. A game-ready animated version will need careful retopology, rigging and animation; this is not completed by the import script.

**Status:** Integration code committed separately; binary V4 source files are not included in this branch until manually staged. Do not claim the character is playable and optimized without Unity Play Mode verification. Consider Git LFS when adding these large binary assets. Avoid exceeding the GitHub 100 MB single-file limit.
