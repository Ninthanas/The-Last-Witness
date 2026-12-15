# Changelog
## 2026-12-15 — Phase 0
- Audit môi trường và dự án hiện có; xác minh Blender/Unity MCP thực tế.
- Tạo IntegrationTests/Phase0_20261215: blend, FBX, số đo và ảnh Play Mode.
- Tạo Unity Assets/_Project/IntegrationTests/Phase0_20261215: FBX, material, prefab, scene test và backup scene untitled; Unity sinh .meta.
- Tạo 5 tài liệu Phase 0 trong Game_Documentation và Technical/ASSET_LICENSES.md.
- Không chỉnh manifest, version, render pipeline, script gameplay hoặc tài sản production.
- Không init Git, commit hoặc push.
- Scene Unity ban đầu từ chưa lưu được lưu thành backup và mở lại; Blender scene gốc được kích hoạt lại.
- Dừng tại review Phase 0; chưa thiết kế canon hoặc sản xuất chương.


## 2026-12-15 — Phase 0.1
- Khởi tạo repository local nhánh main; không remote và không push.
- Thêm .gitignore, .gitattributes, VERSION_CONTROL_GUIDE.md và tám template Narrative chưa có canon.
- Cập nhật PROJECT_STATUS.md, DEVELOPMENT_PLAN.md và CHANGELOG.md.
- Giữ nguồn Blender/FBX, toàn bộ Unity Assets/.meta và bằng chứng Phase 0; exclude caches/logs/builds/UserSettings/credential patterns.
- Git LFS đã có sẵn; không cài hoặc kích hoạt dependency mới. Commit baseline chờ identity người dùng.
- Không sửa production scene/model, package, phiên bản, pipeline hoặc input.

## Chapter 01 • Narrative Lock
Nhánh feature/chapter-01 từ 6df6773, origin đã cấu hình. Narrative/Chapter_01 gồm 14 tài liệu. Sửa giờ thu băng, tách giờ sao sổ và bổ sung nhân chứng giao sách. Mốc kế tiếp là thử nền tảng trong cảnh riêng.

## M03 • 15/12/2026
Thêm 14 mẫu VA98, menu, hồi ức, kiểm tra kiện, phụ đề, âm tổng hợp, nhật ký và kiểm tra bản lưu.

## 15/12/2026 • M03.1

- Giữ mốc trước sửa bằng tag checkpoint/m03-before-recovery. Lưu ảnh và dữ liệu trước tại e84fbb7.
- a21708f sửa quyền điều khiển, tư thế sau nạp, tương tác, xem vật chứng, UI, âm thanh bước chân, nội thất và bóng trong Windows. Có cảnh cũ, FBX gốc và bộ Recovery riêng.
- 66bdc7f bổ sung bì 01 đã mở, lịch và sổ độc lập, kịch bản kiểm tra qua Unity MCP và kết quả 1080p. Không thay phiên bản, pipeline, scene hoặc Input Manager. Không đưa build vào Git.
- Thêm báo cáo kỹ thuật, QA, mỹ thuật và hiệu năng. Chưa xác nhận hết giật hoặc tự đi khi dùng thiết bị thật.
