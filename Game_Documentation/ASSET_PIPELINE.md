# Blender → Unity asset pipeline
Baseline đã test: Blender 4.5.17 LTS → FBX → Unity 6000.3.30f1 Built-in.
Không thay render pipeline tự động.

1. Modeling trong Blender_Project; metric, Unit Scale=1, 1 unit=1m.
2. Đặt kích thước thực; apply rotation/scale trước export; tránh negative scale. Pivot prop ở điểm đặt hoặc bản lề phù hợp; geometry test cube có origin ở tâm (ngoại lệ đo kích thước).
3. Tên ASCII: SM_ mesh, MAT_ material, TEX_ texture, PF_ prefab, CAM_ camera, LGT_ light; collection COL_<location>_<group>. TLW_Connection_Test là tên cube theo yêu cầu.
4. UV không vô tình chồng nếu cần bake; normals đúng; remove geometry thừa; texture theo asset, kèm nguồn/license. Ngân sách poly/texture/LOD dựa profiling, chưa coi test primitive là ngân sách production.
5. FBX export selected mesh only; global_scale=1, apply_unit_scale=true, apply_scale_options=FBX_SCALE_UNITS, axis_forward=-Z, axis_up=Y; bake_anim=false, add_leaf_bones=false.
6. Unity ModelImporter: globalScale=1, useFileScale=true, bakeAxisConversion=true; static props không import animation/camera/light. Giữ .meta trong version control.
7. Tạo material Unity phù hợp pipeline, gán vào prefab; shader Blender không được đảm bảo tự chuyển. Normal map/color-space và textures phải test riêng khi có asset.
8. Prefab vào Assets/_Project/Prefabs; asset production Models/Materials/Textures trong cấu trúc tương đương hiện có. Third-party tách riêng. Các asset Phase 0 nằm riêng Assets/_Project/IntegrationTests.
9. Kiểm tra bounds, UV, triangle count, pivot, orientation, vật liệu, editor và Play Mode trước tích hợp gameplay.

## Mapping đã đo
Blender Z lên → Unity Y lên; marker tại Blender -Y → Unity -Z trong cấu hình đã thử. Khi tác giả muốn mặt trước Unity +Z, dùng hướng Blender +Y theo mapping này và kiểm thử bằng marker bất đối xứng. Không đoán hướng từ cube.
Cube 1m giữ đúng 1m; plane 4m giữ đúng 4m; material Standard render thành công.
Scale/export/import/prefab/scene/runtime là VERIFIED cho static meshes đơn giản.
Chưa xác minh: rigs, skinned mesh, animation, texture baking, LOD và shader phức tạp.

Không chạy lại script audit vào file đã tồn tại. Mỗi lần test tạo thư mục phiên mới; so sánh bằng số đo và hash, không ghi đè production.


## M03 • 15/12/2026
VA98.blend xuất từng mesh theo mét với bake_space_transform, FBX_SCALE_UNITS, -Z/Y. Thư mục Resources/OfficeKit. Kiểm tra mặt trước trong Game View. Desk cũ vẫn dùng rotation riêng.

## M03.1 • Bộ phòng trực

Blender_Project/Recovery/VA98_Recovery.blend chứa 15 mẫu. LetterOpen.blend là bản bì 01 mở riêng, thay Letter ở màn kiểm tra. Đối chiếu Geometry.json và LetterOpen.json, xuất từng FBX theo mét vào Exports. Trục Z Blender đổi thành Y trong Unity, trục dọc vật đặt ở đáy, cửa đặt gốc sát bản lề. Giữ nguyên tên slot VA_ để Surface.Slot gán vật liệu đúng.

Unity_Project/Assets/_Project/Chapter01/Resources/Recovery chứa bản dùng trong game. Resources/Surfaces có 5 cặp albedo và normal, dùng hậu tố _N với importer Normal Map. Đặt vật bằng Interior.Model, ID bằng OfficeTarget và collider độc lập. Không sửa OfficeKit cũ. UV lặp có chồng lấp, chưa dùng cho lightmap. Khi thay mẫu, giữ .meta hiện hành và kiểm tra kích thước, UV, số tam giác, mặt trước, tia, pivot, ảnh Play Mode và bản Windows.

Kiểm tra riêng VA98Contact.shader và ba vật liệu Relief, Rain, Bulb sau khi build, tránh mất alpha hoặc biến thể normal và emission ở Player. [Bằng chứng](MILESTONE_03_1_ART_AUDIT.md).
