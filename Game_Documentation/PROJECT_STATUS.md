# THE LAST WITNESS — Phase 0
Ngày: 2026-12-15. Trạng thái: SUCCESS cho tích hợp cơ bản; PARTIAL cho mức sẵn sàng sản xuất.

## Môi trường đã xác minh
- Windows 11 Home 10.0.26300, 64-bit.
- AMD Ryzen AI 9 365: 10 cores / 20 threads; RAM hệ điều hành báo 27.79 GiB.
- AMD Radeon 880M tích hợp; WMI báo khoảng 4 GiB adapter memory, không coi đây là phép đo VRAM chuyên dụng.
- Ổ C còn khoảng 389 GiB tại thời điểm audit.
- Unity Hub 3.18.0: C:/Program Files/Unity Hub/Unity Hub.exe.
- Unity 6000.3.30f1 (2fdaaa454674): C:/Program Files/Unity/Hub/Editor/6000.3.30f1/Editor/Unity.exe. Không nâng cấp.
- Blender 4.5.17 LTS: C:/Program Files/WindowsApps/BlenderFoundation.Blender4.5LTS_4.5.17.0_x64__ppwjx1n5r4v9t/Blender/blender.exe.
- Python 3.12.10; Git 2.56.0.windows.1; uv 0.11.3.
- Codex app executable configuration points to 26.1209.5187.0; config: C:/Users/ADMIN/.codex/config.toml. Không sao chép thông tin xác thực.

## Dự án
Workspace: C:/Users/ADMIN/Desktop/THE_LAST_WITNESS.
Unity: Unity_Project. Dùng lại Blender_Project, Game_Documentation, References.
Chỉ tìm thấy một dự án THE_LAST_WITNESS trong phạm vi kiểm tra; Unity đang mở chính đường dẫn này. Hub projects-v1.json rỗng.
Đã tìm ProjectVersion.txt và .blend trong Desktop, IdeaProjects, PycharmProjects (loại Library/cache); không quét nội dung tài liệu cá nhân.
Trước audit: Assets trống; không có scene, C# gameplay, prefab, material trên đĩa. Blender_Project và Game_Documentation trống.
Blender đang mở scene chưa lưu với Cube, Camera, Light; Collection; materials Dots Stroke, Material; metric scale 1. Scene gốc được giữ nguyên và kích hoạt lại.
Unity đang mở scene chưa lưu gồm Main Camera và Directional Light. Đã lưu bản bảo toàn riêng rồi khôi phục mở bản đó sau test.
Pipeline: Built-in, xác minh qua GraphicsSettings và API live.

## MCP và dependencies
VERIFIED: Blender addon 2.7 / protocol 20; Python bpy chạy thành công; localhost:9876.
Codex Blender server: uvx mcp-for-blender; telemetry consent false.
VERIFIED: Unity MCP 10.3.0, stdio; Editor bridge localhost:6400; execute_code C# CodeDom thành công.
Unity package local: C:/Users/ADMIN/.local/share/unity-mcp-10.3.0/MCPForUnity.
Packages resolved: Newtonsoft JSON 3.2.2, Test Framework 1.6.0, NUnit 2.0.5, Multiplayer Center 1.0.1 và engine modules.
Không thiếu dependency ngăn bài thử. Package MCP phụ thuộc đường dẫn tuyệt đối, cần lưu ý khi chuyển máy.

## Git và rủi ro
Không có repository tại workspace hay Unity_Project; không có branch/history/.gitignore để kiểm tra. Không chạy git init, commit hay push.
Đề xuất duyệt khởi tạo Git tại workspace, ignore Unity Library/Temp/Logs/Obj/UserSettings/build outputs và giữ Assets .meta, Packages, ProjectSettings.
Input Manager báo deprecated trước test; chưa đổi input system.
GPU tích hợp: chưa benchmark môi trường realistic; phải đặt ngân sách hiệu năng sau khi có vertical slice.

## Phạm vi xác minh
VERIFIED: kết nối, export/import FBX, mesh/UV/scale, vật liệu Unity, prefab, scene save, camera/light, runtime transform và ảnh render Play Mode.
Compilation: các đoạn C# kiểm thử được CodeDom biên dịch/thực thi; Editor không compiling, Console cuối không có error/warning. Chưa thêm assembly gameplay.
NOT TESTED: build Windows, Steam, gameplay, save/load, performance, animation/rig, texture baking, LOD, full automated test suite.
Dừng sau Phase 0. Story Bible và bí ẩn trung tâm chưa được phê duyệt.


## Phase 0.1 — 2026-12-15 (cập nhật hiện hành)
SUCCESS: đã khởi tạo Git local tại workspace, nhánh main; không có repository lồng nhau hoặc remote. Phần Git phía trên ghi nhận lịch sử Phase 0.
Đã tạo .gitignore và .gitattributes; giữ source Unity, .meta, Blender/FBX và bằng chứng tích hợp. Git LFS 3.8.0 đã có, chưa bật filters vì tài sản hiện nhỏ.
PARTIAL: baseline đang chờ user.name và user.email do người dùng cung cấp để tạo commit; không tự đặt identity.
Đã chuẩn bị tám mẫu Narrative với trạng thái DRAFT — AWAITING CREATIVE APPROVAL. Không có nội dung canon.
Không thay scene/model, Unity version, render pipeline hoặc Input System; không cài thêm phần mềm.

## Chapter 01 • Narrative Lock
Nhánh feature/chapter-01 từ 6df6773, origin đã cấu hình. Narrative/Chapter_01 gồm 14 tài liệu. Sửa giờ thu băng, tách giờ sao sổ và bổ sung nhân chứng giao sách. Mốc kế tiếp là thử nền tảng trong cảnh riêng.

## M03 • 15/12/2026
Office_Dev có bản thử mở đầu, hai tuyến qua API. Chưa nghiệm thu thao tác tay.

## M03.1 • 15/12/2026 • PARTIAL

Đang ở feature/chapter-01, cảnh Office_Dev. Đã lưu mốc cũ a9557e2, số liệu gốc e84fbb7, bản phục hồi a21708f và kiểm tra vật chứng 66bdc7f. Windows Development tạo tại Builds/M031/LastWitness.exe. Giữ nguyên thư mục đi kèm khi chạy. Hai tuyến đã đến tựa chương bằng điều khiển mô phỏng. Chưa xác minh thao tác tay, chưa đạt mục tiêu mọi khung trong 16,67 ms và chưa có duyệt mỹ thuật. M04 chưa mở.

[Kiểm tra kỹ thuật](MILESTONE_03_1_TECHNICAL_AUDIT.md) · [Hiệu năng](MILESTONE_03_1_PERFORMANCE_REPORT.md) · [So sánh hình ảnh](MILESTONE_03_1_ART_AUDIT.md) · [Kiểm thử và chạy thử](MILESTONE_03_1_QA_REPORT.md)
