# Office_Dev • Play Mode
Unity 6000.3.30f1, Built-in. Mở Assets/_Project/Chapter01/Office_Dev.unity và Play. Cảnh dựng lúc chạy. WASD và chuột, E chọn, Tab mở sổ. Sau khi mở cửa nhìn xuống kiện, nhìn vào chồng thư trên kiện rồi quay lại bàn.
- PASS Unity MCP biên dịch, Console cuối 0 lỗi hoặc cảnh báo. Tia nhìn ban đầu trúng Door. CharacterController.Move về bàn 4 m dừng tại z -1,62.
- PASS gọi Begin cho Phong và Nguyệt, thử đọc Phone sớm bị từ chối, Inspect và Finish theo Door, Parcel, Letter, Tape, Phone. Kiểm tra hai câu chào. Gán lựa chọn caller và đánh dấu ảnh qua API, đọc lại JSON từng hồ sơ thử riêng. Đúng tên, 5 bước, 4 chứng cứ, một đã kiểm, giữ lựa chọn, từ chối thêm trùng. Không kiểm tra nhấn nút thật.
- FAIL ban đầu bàn 3 × 1 × 0,9 m. PASS sau xoay X 90° ở instance của riêng mẫu này. Tâm y 0,45, kích thước 3 × 0,9 × 1, UV 120. Ảnh IntegrationTests/OfficeCamera.png là render camera không gồm UI.
- NOT TESTED điều khiển thủ công, chất lượng âm thanh, nút Continue, font trên máy đích, toàn chương, build và FPS. Dữ liệu thử tách tên tệp. Lưu tự động theo tương tác, chưa lưu tọa độ. Không đổi ProjectSettings.
