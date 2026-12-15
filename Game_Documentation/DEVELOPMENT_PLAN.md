# Kế hoạch phát triển
Tất cả ý tưởng truyện tương lai là bản nháp cho đến khi được duyệt.

| Phase | Mốc bàn giao | Phụ thuộc và tiêu chí nghiệm thu |
|---|---|---|
| 0 | Audit và tích hợp | Đã test Blender → FBX → Unity → Play Mode; xem INTEGRATION_REPORT |
| 1 | Story Bible, timeline, nhân vật, cấu trúc 10 vụ án | Người dùng duyệt bí ẩn trung tâm, động cơ, kết thúc và continuity |
| 2 | Game design, core loop, puzzle và UI/UX | Truyện được duyệt; thiết kế một chương có thể hoàn thành, manh mối công bằng, không sao chép |
| 3 | Nền tảng playable | Input/camera/interaction modular; compile sạch; đi lại và tương tác ổn định |
| 4 | Inventory, evidence, dialogue, puzzle, save | Dữ liệu tách khỏi UI; test save/load và trạng thái puzzle |
| 5 | Chương 1 hoàn chỉnh | Chơi đầu-cuối, không softlock, onboarding, âm thanh, điều tra và kết luận |
| 6 | Chương 2–10 | Chỉ sau chương 1 đạt; mỗi chương có nghiệm thu riêng và kiểm tra continuity |
| 7 | AI Supervisor | Phạm vi/chi phí/quyền riêng tư phải được thiết kế và duyệt trước |
| 8 | Polish | Profile trên máy mục tiêu, accessibility, localization, QA hình/âm/gameplay |
| 9 | Commercial release | Build reproducible, giấy phép tài sản, Steam checklist, QA và quyền phát hành |

Ưu tiên sau review Phase 0: duyệt Git + checkpoint; phát triển Story Bible; chỉ sau duyệt narrative mới triển khai sản xuất game.
Không thay Unity version/render pipeline hoặc kiến trúc lớn khi chưa duyệt.
Rủi ro: quy mô 10 chương cho solo developer; GPU tích hợp; licensing bên thứ ba; thiếu version control; package MCP local khó tái lập trên máy khác.
Chưa đặt lịch phát hành hay cam kết hiệu năng khi chưa có prototype đo được.


## Phase 0.1 — bảo vệ dự án
Git local đã khởi tạo theo ủy quyền; ignore/attributes và hướng dẫn checkpoint/rollback đã chuẩn bị. Initial commit chờ identity hợp lệ. Phần ưu tiên Git phía trên là kế hoạch tại Phase 0.
Milestone tiếp theo: Game Director phát triển và phê duyệt Story Bible. Không triển khai gameplay hoặc sản xuất asset trước phê duyệt.
Rủi ro còn lại: local Git không bảo vệ mất ổ đĩa; chưa có remote/backup ngoài máy; binary lớn sẽ cần đánh giá LFS trước khi đưa vào lịch sử.

## Chapter 01 • Narrative Lock
Nhánh feature/chapter-01 từ 6df6773, origin đã cấu hình. Narrative/Chapter_01 gồm 14 tài liệu. Sửa giờ thu băng, tách giờ sao sổ và bổ sung nhân chứng giao sách. Mốc kế tiếp là thử nền tảng trong cảnh riêng.

## M03 • 15/12/2026
Kiểm tra phím, chuột, âm thanh và khả năng đọc ở nhiều tỷ lệ màn hình trước khi tích hợp cảnh kế.

## M03.1 • Điều kiện nghiệm thu còn mở

1. Chạy bản 66bdc7f có hiển thị trên máy thật. Kiểm tra giữ và nhả W qua Tab, Esc, kiểm tra hiện vật và mất tiêu điểm. Đối chiếu chuột và tư thế sau Tiếp tục với [bài hồi quy](MILESTONE_03_1_QA_REPORT.md).
2. Ghi CPU, GPU và I/O khi khựng trên Windows bằng Profiler. Tách thời gian trình bày khung, tạo vật chứng đầu tiên, ghi hồ sơ và shader. Yêu cầu tái hiện trước khi tối ưu tiếp.
3. Hoàn thiện ảnh gia đình theo nhân vật, ảnh nạn nhân, nhãn giấy và cân bằng độ sáng cửa kính. Duyệt cặp ảnh, bản chạy và độ đọc ở cỡ màn hình thực.
4. Giữ M04 đóng cho đến khi lỗi tự đi và tương tác đã được kiểm tra tay, khựng được xử lý và chủ dự án chấp thuận hình ảnh.
