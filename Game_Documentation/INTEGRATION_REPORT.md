# Báo cáo tích hợp Phase 0
Ngày 2026-12-15. SUCCESS: smoke test asset pipeline. Không tương đương game hoàn chỉnh hoặc build release.

## Công cụ và lệnh thực thi
PowerShell/CIM: Get-CimInstance Win32_OperatingSystem/Processor/ComputerSystem/VideoController/Process; Get-PSDrive; Get-Command; Get-NetTCPConnection; rg --files; Get-Content ProjectVersion.txt, manifest.json, packages-lock.json; git --version; python --version; uv --version; git -C <workspace> status --short --branch; Get-FileHash.
Blender MCP: get_addon_status, get_scene_info, execute_blender_code.
bpy: scenes.new, primitive_cube_add, primitive_plane_add, camera_add, light_add; material nodes; export_scene.fbx; data.libraries.write. Dùng scene riêng, finally khôi phục scene gốc.
Unity MCP: manage_scene get_active/get_hierarchy; read_console; unity_reflect ModelImporter; resources editor/state và project/info; execute_code; manage_editor play/stop.
API thực thi: AssetDatabase.ImportAsset; ModelImporter.SaveAndReimport; PrefabUtility.InstantiatePrefab/SaveAsPrefabAsset; EditorSceneManager.NewScene/SaveScene/OpenScene; Camera.Render; Texture2D.ReadPixels.
Đoạn setup C# lưu tại IntegrationTests/Phase0_20261215/unity_setup.cs.txt (là bản ghi lần chạy, không chạy lại trên cùng đường dẫn vì asset đã tồn tại).

## Blender — VERIFIED
4.5.17 LTS, addon 2.7, protocol 20. Scene gốc chưa lưu, không ghi đè.
Tạo TLW_Connection_Test cube 1m, plane 4m, marker 0.2m, material, camera, area light.
Lưu TLW_Connection_Test.blend bằng libraries.write chỉ scene test và dependencies; FBX chỉ mesh.
FBX 20,044 bytes; blend 191,173 bytes tại lần tạo.
Hai bản FBX nguồn/import SHA-256:
AD45D210C1A8B901DE05BE25D5152B53E12F044BF7E183C9A7477BE4748BCF33.

## Unity — VERIFIED
Import đồng bộ; globalScale=1, fileScale=1, useFileScale=true, bakeAxisConversion=true.
- Cube: 24 vertices, 12 triangles, 24 UV; world dimensions (1,1,1), position (0,0.5,0).
- Plane: 4 vertices, 2 triangles, 4 UV; dimensions (4,0,4).
- Marker: 24 vertices, 12 triangles, 24 UV; Blender (0,-0.8,0.1) → Unity (0,0.1,-0.8). Hướng marker đã đo, không suy ra từ cube đối xứng.
Material Standard được tạo và gán rõ ràng trong Unity; không tuyên bố Blender shader chuyển đổi đầy đủ.
Prefab và TLW_Integration_Test.unity đã lưu trong Assets/_Project/IntegrationTests/Phase0_20261215.
Transform editor thay đổi rồi trả về thành công.

## Phân biệt loại test
Static inspection: VERIFIED project/version/packages/Git/asset inventory.
Editor verification: VERIFIED mesh, material, prefab, camera/light, transforms, scene save.
Compilation: VERIFIED CodeDom biên dịch các đoạn C#; Editor isCompiling=false. Không có gameplay scripts hoặc full build để kiểm thử.
Play Mode: VERIFIED Application.isPlaying=True, frameCount=2 tại phép đo; 3 renderers; runtimeTransform=True; Camera.Render xuất PNG 960x540. Smoke test ngắn, không phải soak/performance test.
Console trước test có 1 warning Input Manager deprecated; Console sau Play Mode trả 0 error/warning. Không chủ động xóa Console.
Đã stop Play Mode, mở lại PreAudit_Untitled_Backup.unity, isPlaying=false và isCompiling=false.

## Lỗi và sửa
Unity từ chối tạo scene additive khi scene hiện tại untitled chưa lưu.
Sửa: lưu nguyên scene hiện có vào PreAudit_Untitled_Backup.unity trong thư mục test; chạy lại setup thành công. Không có production scene bị ghi đè.
Một số truy vấn PowerShell đầu tiên format/truncate chưa đầy đủ; đã truy vấn lại bằng JSON và loại Library khỏi file listing.
Không cần cài lại phần mềm hoặc sửa MCP.

## Bằng chứng
IntegrationTests/Phase0_20261215: blender_result.json, unity_mesh_result.txt, playmode_result.txt, unity_playmode.png, file .blend và .fbx.
Ảnh đã xem: cube xanh, marker và plane hiển thị đúng với camera/light.
NOT TESTED: standalone Windows build, rig/animation, texture, LOD, performance và gameplay.
Blocker sản xuất: chưa duyệt Story Bible; version control chưa khởi tạo. Không còn blocker kết nối.

