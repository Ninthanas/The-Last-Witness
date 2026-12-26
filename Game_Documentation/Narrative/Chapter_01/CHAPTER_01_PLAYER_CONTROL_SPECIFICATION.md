# Chương 01 • Quyền điều khiển

## Ai giữ đầu vào

Office.Set hiện điều phối trạng thái. Walker là đối tượng duy nhất gọi CharacterController.Move. Trong bảng, “vật lý” chỉ quyền dịch capsule của người chơi. Máy quay phụ chỉ nhìn hiện vật. Âm nền có thể chạy khi capsule đứng yên.

| Trạng thái và mã | WASD | Nhìn | E thế giới | Trỏ | UI và phím | Camera | Vật lý | Đích hợp lệ |
|---|---|---|---|---|---|---|---|---|
| Trình đơn menu | tắt | tắt | tắt | hiện | chọn mới, tiếp tục, chỉnh, thoát | bàn cố định | tắt | chọn, tải, cài đặt, thoát |
| Chọn select, cài đặt settings | tắt | tắt | tắt | hiện | nhấp, Esc về | bàn | tắt | menu, stamp khi xác nhận |
| Đi bộ walk | bật | bật | bật | khóa ẩn | Tab sổ, I vật, J bảng, Esc dừng | mắt | bật khi có hướng | soi, hỏi, phim, sổ, đồ, bảng, dừng, tải có xác nhận |
| Soi inspect | tắt | tắt | tắt | hiện | kéo trái, cuộn, F, nút, Esc | xoay vật, mắt giữ nguyên | tắt | soi vật kế, nguồn gọi hoặc đi bộ |
| Hội thoại | tắt | tắt | tắt | hiện | nhấp câu hỏi, đưa thẻ, xem lại, rời | góc cận độc lập | tắt | xem thẻ, hỏi tiếp, nguồn gọi, dừng |
| Đồ mang theo | tắt | tắt | tắt | hiện | I đóng, chọn, xem | giữ góc | tắt | soi, trả về đi bộ |
| Sổ journal, bản đọc review, ghi chú note | tắt | tắt | tắt | hiện | Tab ở danh sách, Esc lùi, nhấp mục | nền giữ nguyên | tắt | bản đọc, soi, phát lại, nguồn gọi, menu |
| Bảng điều tra | tắt | tắt | tắt | hiện | J đóng, chọn thẻ, nối, gỡ, xác nhận | bảng 2D | tắt | xem nguồn, sổ, trở lại, báo cáo |
| Dừng | tắt | tắt | tắt | hiện | Esc, lưu, cài đặt, về menu | giữ khung | tắt | trạng thái trước hoặc menu |
| Phim stamp, memory, tape, call | tắt | tắt | tắt | hiện | dấu tự chạy, Space dừng thoại, Enter sang câu | khung phim hoặc mắt đứng yên | tắt | đoạn kế, đi bộ, sổ khi phát lại, tựa |
| Tựa title | tắt | tắt | tắt | hiện | sổ, trình đơn, xác nhận điểm đi khi có | tựa cố định | tắt | sổ, menu, tải |
| Tải loading | tắt | tắt | tắt | hiện chờ | chặn mọi lần nhấn | phủ đen | tắt | đích hợp lệ hoặc menu có báo lỗi |

**Phạm vi hiện tại.** Esc và Tab từ walk cùng mở journal, Tab hoặc Esc tại danh sách lưu và đóng. Sổ ở tựa trả về tựa. I chỉ mở lại bì hoặc nhãn đang dở, chưa có lưới đồ. J, tạm dừng riêng, hội thoại lựa chọn, đi liên cảnh và bảng là yêu cầu mới. Phim nghe băng và cuộc gọi hiện dùng phụ đề tuyến tính. Trong review, Esc về sổ, trong note về walk. Không đưa J hay bản đồ vào hướng dẫn bản thử.

## Trình tự xử lý một khung

1. Ưu tiên mất tiêu điểm hoặc mở bảng dừng, sau đó đóng màn hiện tại, thao tác UI, cuối cùng mới tới di chuyển và E. Một sự kiện chỉ có một nơi nhận. Trả về ngay khi chuyển trạng thái. Đóng UI không kích hoạt mục tiêu bên dưới.
2. Rời walk thì xóa nhắc, mục tiêu, cờ bước chân, vận tốc chủ động và quyền motor. Không đặt lại pitch. Ghi nơi gọi để rời soi từ sổ trở lại bản đọc. Esc khi đang xem ảnh 01 chưa ghi nhận sẽ để tiếp tục từ bì.
3. Khi mất focus trong walk, mở sổ. Trong phim thoại dừng tiến độ. Khi trở lại, cần thao tác tiếp tục. Chỉ đọc điều khiển khi cửa sổ có focus và con trỏ đã khóa. Bỏ delta chuột hai khung đầu. Đợi **tất cả** WASD nhả. W và S cùng giữ vẫn đang có phím xuống. Sau nhả phải bấm hướng mới.
4. Đọc phím riêng theo mỗi Update. Chuẩn hóa đường chéo, nhân tốc độ 2,35 m/s với delta tối đa 0,05 s. Mouse X/Y thô nhân độ nhạy 0,4–6. Không nhân thêm delta cho chuột. Giới hạn nhìn dọc ±82°, FOV 50–85°. Không có quán tính, lắc đầu hoặc đi theo chuột. Không thêm lực từ Rigidbody, hoạt ảnh hoặc Timeline.
5. Tia và nhắc dùng cùng mục tiêu của khung hiện tại. Chỉ E mới nhấn kích hoạt một lần. Lúc đang xem giấy trong tay, I có nhiệm vụ riêng. Không lấy ID của vật trên tay thay cho vật trước mắt.
6. Chỉ cho đặt tư thế lúc bắt đầu, nạp hoặc người chơi xác nhận đổi địa điểm. Kiểm tên, cảnh, thứ tự tiến độ, chứng cứ và tọa độ. Khi tọa độ cũ không hợp lệ dùng điểm an toàn của cảnh. Dự kiến kiểm thêm chồng lấn capsule trước khi bật motor ở cảnh mới. Mở cửa hay ngăn kéo không được đẩy người.
7. Tạm dừng riêng về sau cần giữ chỉ số câu, thời gian còn lại, tiến trình cửa và âm đồng bộ. Không để phím đang giữ kết thúc cả hai lớp. Lưu đề xuất gồm ID hồ sơ, mốc, phòng, tư thế, nguồn, ghi chú, lựa chọn A/B, độ tin cậy, liên kết và kết quả, trạng thái vật và nguồn gọi. Không lưu delta, phím hoặc collider đang chuyển động.

## Hai biến thể loại trừ nhau

| Thành phần | Hạ Minh Phong | Hạ Minh Nguyệt |
|---|---|---|
| Hồ sơ duy nhất · sinh 1972, 26 tuổi | tóc ngắn, áo nâu, biểu tượng gió | tóc buộc, áo xám, biểu tượng trăng |
| L01 lúc tám tuổi | “Phong là gió. Con không nhìn thấy gió, nhưng con có thể nhìn thấy những gì nó để lại.” | “Nguyệt là trăng. Ngay cả trong đêm tối nhất, vẫn có những thứ ánh trăng có thể soi sáng.” |
| L02 Khiêm | “Anh Minh Phong? Xin lỗi vì gọi muộn.” và “Cấp trên muốn anh trực tiếp phụ trách.” | “Chị Minh Nguyệt? Xin lỗi vì gọi muộn.” và “Cấp trên muốn chị trực tiếp phụ trách.” |
| Chân dung, tay và ảnh cha con | thẻ Phong, tay áo nâu, ảnh Chính và Phong | thẻ Nguyệt, tay áo xám, ảnh Chính và Nguyệt |
| Dữ liệu | PlayerProfile.name khớp Hạ Minh Phong, dùng vi | PlayerProfile.name khớp Hạ Minh Nguyệt, chọn female khi có, còn lại vi |

Lời “cháu”, “con”, “tôi” và “Mười.” dùng chung. Chân dung hiện minh họa, ảnh gia đình dùng chung mesh và đổi dòng chữ, tay riêng và hình trẻ riêng còn thiếu. Cùng mắt cao 1,626 m, bán kính 0,29 m, capsule cao 1,8 m, cùng tầm với, điểm xuất phát, độ khó, nguồn và kết thúc. Khi nạp dùng tên lưu làm chuẩn, không lấy thẻ đang xem. Hồ sơ còn lại chỉ xuất hiện ở màn chọn.
