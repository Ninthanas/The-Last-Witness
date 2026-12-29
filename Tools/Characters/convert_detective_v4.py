"""Convert approved Detective_V4.glb into Unity FBX using Blender 4.5.

Run:
 blender -b --python Tools/Characters/convert_detective_v4.py -- SOURCE.glb DESTINATION.fbx

Preserve the original GLB and .blend; this step does not reduce polygon count.
"""
import bpy
import os
import sys

def main():
    if "--" not in sys.argv or len(sys.argv[sys.argv.index("--") + 1:]) != 2:
        raise SystemExit("Usage: blender -b --python convert_detective_v4.py -- SOURCE.glb DEST.fbx")
    source, destination = sys.argv[sys.argv.index("--") + 1:]
    source, destination = os.path.abspath(source), os.path.abspath(destination)
    if not os.path.isfile(source):
        raise FileNotFoundError(source)
    os.makedirs(os.path.dirname(destination), exist_ok=True)
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    bpy.ops.import_scene.gltf(filepath=source)
    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    if not meshes:
        raise RuntimeError("No mesh objects found in source")
    for obj in bpy.context.scene.objects:
        obj.select_set(obj in meshes)
    bpy.context.view_layer.objects.active = meshes[0]
    bpy.ops.export_scene.fbx(
        filepath=destination,
        use_selection=True,
        object_types={"MESH"},
        apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL",
        use_mesh_modifiers=True,
        axis_forward="-Z", axis_up="Y",
        path_mode="COPY", embed_textures=True,
        add_leaf_bones=False, bake_anim=False,
    )
    print("DETECTIVE_V4_EXPORT_SUCCESS:", destination, "meshes:", len(meshes))

if __name__ == "__main__":
    main()
