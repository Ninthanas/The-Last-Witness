# M03.1 • Kiểm thử hồi quy

**PARTIAL** • Windows 11 • Unity 6000.3.30f1 • 15/12/2026 • Bản mã 66bdc7f

Play Mode trong Office_Dev được điều khiển qua Unity MCP và C# bằng [các phép thử lưu tại đây](M031/PLAY_MODE_CHECKS.md). PASS trong bảng chỉ xác nhận điều kiện cụ thể của phép thử đã chạy. Không dùng tài khoản mạng, không ghi vào hồ sơ chính.

## Bằng chứng thực thi

| Hạng mục | Kết quả | Bằng chứng và giới hạn |
|---|---|---|
| Đứng yên khi không nhập | PASS | Hai lượt Final, mỗi lượt 600 khung. Camera.onPreCull ghi độ dịch chuyển bằng 0 m. Không loại trừ lỗi khác khi đổi cửa sổ |
| Tốc độ và dừng | PASS | Truyền vector tiến trong nửa giây ở 30, 60 và 120 bước/s, cùng vị trí (0, 1,076, 1,175) m. Một giây tiếp theo không đổi. Không đo được nhịp phím vật lý |
| Không trôi sau đóng UI | PASS | Truyền hướng tiến ngay khi lấy lại quyền, đứng yên đến khi đầu vào về 0. Kiểm tra sau ExitInspection với ảnh, máy, điện thoại, sổ và lịch |
| Tạm dừng, kiểm tra, hội thoại, phim | PASS | Bơm vector đi trong journal, inspect, memory, tape, call, title. Không đổi vị trí. Khi xem vật, kiểm tra cả hướng nhìn |
| Chuột mô phỏng | PASS | Delta (12, 7) cho góc đổi 13,88594°, vị trí không đổi. Không đánh giá cảm giác tay |
| Ngắm và vật cản | PASS | Ngoài 2,5 m không thấy cửa. Thêm hộp trước cửa, kết quả null. Đặt thành trigger, nhận Door. Đi chéo 240 bước không xuyên tường |
| Tương tác tùy chọn | PASS | Raycast đúng Photo, Tape, Phone, Desk, Calendar, Writer, Notebook, Radio. Điện thoại sớm chỉ cho xem. Radio về note |
| Xem kiện, bì, ảnh, băng | PASS | Mở và đặt xuống, tiếp tục bằng E qua cùng hàm Act, ghi nhận bằng Accept. [Bì mặt trước](M031/After/Letter.png), [mặt sau](M031/After/LetterBack.png) ở góc đích 360° và zoom 1,35 đặt qua mã. Nút F, Esc và cuộn vật lý chưa thử |
| Tiến độ Phong | PASS | Log VA98 ROUTE Hạ Minh Phong PASS Door Parcel Tape Phone, 5,75749 m, 275 khung tới title |
| Tiến độ Nguyệt | PASS | Log VA98 ROUTE Hạ Minh Nguyệt PASS Door Parcel Tape Phone, 5,75749 m, 275 khung tới title |
| Lưu, Tiếp tục, hướng mắt | PASS | Từ chối tệp thiếu và {}. Nạp lại trước và sau các mốc, so khớp vị trí và hướng sau cửa, kiện, băng và cuộc gọi. Giữ tên, lời mở đầu Anh Minh P… hoặc Chị Minh N… và tựa. Một CharacterController sau cả hai lượt |
| Bằng chứng và sổ | PASS | 4 ID theo thứ tự E001, E003, E002, E004, Add E001 lần hai trả false. [Sổ cuối đoạn](M031/After/Journal.png) |
| Không kẹt trong các tuyến thử | PASS | Bài đường đi dùng Drive hướng dần về mục tiêu, điều kiện bước 1/60 giây, raycast thật trước Act. Không đặt lại vị trí giữa các mục tiêu. Bài lưu riêng chủ động đặt vị trí. Cả hai rút ngắn thoại bằng Advance và bỏ thời gian chờ dấu hồ sơ |
| Biên dịch và Console | PASS | Truy vấn cuối trong Play Mode có 0 warning, 0 error. Cảnh báo font khi reload Editor vẫn được theo dõi riêng |
| Windows x64 Development | PASS | BuildPipeline báo Succeeded 0, chạy được benchmark, ảnh camera 1080p có ánh sáng và bóng tiếp xúc. Assembly-CSharp.dll SHA-256 7C7080302199300A5982ED22C68E19BEE9D6C575E7BE63DB04E738D7F1751CC7 |
| Đo thời gian | PASS | [Số liệu và hạn chế](MILESTONE_03_1_PERFORMANCE_REPORT.md). Kiểm tra ngưỡng mọi khung ≤16,67 ms ở lượt Windows cuối là FAIL, 3/900 vượt ngưỡng |
| Phím, chuột, focus và click | BLOCKED | Computer Use thiếu @oai/sky và @oai/cua/tinyskyAlt sau lần thử lại. Không chứng nhận nhả phím thật, click, F, Esc, kéo, cuộn, Alt+Tab, độ mượt và snap khi bắt lại chuột |
| Trải nghiệm người chơi | NOT TESTED | Chưa có lần duyệt của chủ dự án trên bản mới, đo 60 FPS có hiển thị, chạy hết thoại đúng thời gian, cấu hình nhiều DPI hay thử tay cầm thật |

## Kiểm tra trực tiếp còn cần

Mở Builds/M031/LastWitness.exe cùng các thư mục đi kèm. Không thêm tham số đo. Xác nhận Trò chơi mới sẽ dùng ô lưu hiện tại khi chọn hồ sơ. Nếu muốn giữ lượt đang chơi, bắt đầu bằng Tiếp tục.

1. Đứng yên 15 giây, xoay chuột, đi chéo, nhả W, giữ W khi mở Tab, thả rồi đóng. Thử thêm Alt+Tab. Không đi tiếp khi chưa nhấn mới. Thử đổi độ nhạy và FOV.
2. Đến gần cửa. Nhấn E, nhìn xuống và kiểm tra kiện. Kéo, cuộn, nhấn F, Esc rồi mở lại. Đọc bì 01, kiểm tra ảnh và băng. Quay về máy băng rồi nhấc điện thoại. Mỗi lần bấm chỉ tác động một lần.
3. Thử Tiếp tục sau khi lấy kiện và nghe băng. Đối chiếu góc nhìn và sổ. Kiểm tra cả hai hồ sơ. Nếu còn khựng, ghi lại bước xảy ra, thời điểm và hướng nhìn theo [hướng dẫn Profiler](MILESTONE_03_1_PERFORMANCE_REPORT.md).

Chưa nghiệm thu đồ họa hoặc tiến sang M04.
