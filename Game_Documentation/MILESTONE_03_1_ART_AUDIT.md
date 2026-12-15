# THE LAST WITNESS • Thẩm định mỹ thuật M03.1

## Kết luận

Bộ 15 đạo cụ đã có hình dáng riêng ở khoảng cách chơi. Những phần còn yếu nhất khi đưa sát máy là ảnh gia đình, ảnh thẩm phán, chữ trên nhãn và mặt sau giấy. Chưa có mẫu nào được xếp A. Cần chủ dự án xem lại trong bản chơi trước khi nghiệm thu.

![Cảnh bàn cũ](M031/Before/Desk.png)

![Cảnh bàn sau chỉnh sửa](M031/After/Desk.png)

Bàn hai hộc, đèn chụp xanh và cửa kính đọng nước giúp nhận ra phòng làm việc về đêm. Điện thoại và máy băng tách rõ hơn qua hình khối. Điểm sáng bên ngoài cửa sổ còn hút mắt hơn tập giấy. Các tủ hồ sơ lặp cùng một nhãn và cùng tình trạng đóng. Gợi ý giảm vùng sáng trên cửa kính và thay đổi nhãn ở các ngăn gần lối đi.

## Đánh giá từng mẫu

A đủ dùng cho bản phát hành. B dùng được ở tầm chơi nhưng cần chỉnh. C chỉ đủ làm mẫu thử. D cần thay. Số tam giác đo trong Blender cho một bản mỗi mẫu, theo thứ tự cũ → mới.

| Mẫu | Hạng cũ → mới | Tam giác | Lỗi và thay đổi | Cần làm tiếp |
|---|---|---|---|---|
| Phone | D → B | 3.908 → 4.790 | Ống nghe khối vuông đổi thành thân cong có tai nghe, mặt số nghiêng, dây xoắn | In số đúng hướng, kiểm tra độ nổi của phím quay và đầu dây |
| Tape | D → B | 2.000 → 2.056 | Trước trùng hình radio. Nay có cửa băng, nút cơ và lưới loa | Thêm ký hiệu chức năng, kiểm tra độ đọc cuộn băng dưới ánh đèn |
| Cassette | D → C | 2.000 → 1.012 | Bản cũ to và dày như máy phát. Vỏ mới có cửa sổ, trục, vít và dải giấy | Kích thước phục vụ kiểm tra cận cảnh, cần chỉnh tỉ lệ theo khe máy trước khi làm động tác nạp |
| Desk | D → B | 60 → 3.632 | Tấm phẳng bốn chân đổi sang gỗ hai bệ, sáu hộc, tay nắm đồng, tấm lót | Mặt bàn cao 0,9 m theo bố trí cũ. Cần kiểm chiều cao ghế và tầm với khi ngồi |
| Chair | C → B | 648 → 928 | Đệm da bo mép, đinh đầu đồng, chân xòe và tựa nghiêng | Xem độ xuyên mặt khi đẩy ghế vào gầm |
| Lamp | C → B | 1.136 → 1.446 | Đĩa đặc đổi thành chụp cong, giá uốn, chân đèn tiện, dây kéo | Kiểm tra mặt trong và độ chói ở cự ly sát |
| Files | C → B | 972 → 1.768 | Bổ sung chân đế, khe ngăn, tay kéo, khóa và khung nhãn | Thay đổi nội dung từng nhãn, độ cũ các ngăn |
| Radio | D → B | 2.000 → 2.328 | Tách khỏi máy băng bằng thang dò đài, kim, hai núm và quai | Thêm tần số và ký hiệu khi chốt kiểu máy |
| Writer | C → B | 11.576 → 3.836 | Phím đơn giản đổi thành ba hàng phím vành đồng, trục cuốn và giấy có dòng chữ | Cần ký tự từng phím nếu thêm kiểm tra cận cảnh |
| Door | C → B | 1.256 → 3.504 | Hai mặt có phào nổi, biển, tay nắm và nẹp chân | Kiểm lại độ rộng theo lối đi khi làm hoạt ảnh |
| Parcel | C → B | 540 → 856 | Có nắp, nhãn riêng, dây ôm kiện và dấu | Dòng chữ vật lý còn tượng trưng, giữ bản chép đọc được |
| Letter | D → C | 432 → 270 | Sửa 32 tam giác gần suy biến trên bì cũ, tạo nếp gấp và dấu sáp | Bì đóng giữ lại trong bộ mẫu. Bản chơi dùng LetterOpen bên dưới |
| Photo | D → C | 1.108 → 392 | Hai hình tròn thành minh họa cha con | Cần ảnh nguyên bản riêng từng hồ sơ, cân tuổi và bố cục |
| Victim | D → C | 716 → 226 | Chân dung đơn sắc có tóc bạc, cổ áo | Thay bằng ảnh thẻ chi tiết khi khóa tạo hình |
| Books | C → B | 4.968 → 4.500 | Tách đợt kệ, thay độ cao và màu gáy | Giảm lặp nhãn và độ thẳng hàng |

## Điều chỉnh sau khi kiểm tra cận cảnh

Bản a21708f còn hiển thị bì 01 nguyên dấu niêm. Bản sau chuyển màn kiểm tra sang [LetterOpen.blend](../Blender_Project/Recovery/LetterOpen.blend) và [FBX tương ứng](../Blender_Project/Recovery/Exports/LetterOpen.fbx). Đánh giá B. Nắp gập mở, góc ảnh nhô ra, dấu sáp vỡ và số 01 trên cả hai mặt. Unity đọc kích thước 0,330 × 0,268 × 0,0655 m, 1.500 tam giác, 1.944 UV ở đỉnh và 5 khe vật liệu. Bộ hình học dùng trong trò chơi khi thay riêng Letter bằng LetterOpen là 32.774 tam giác cho mỗi mẫu một bản. Mẫu đóng vẫn được lưu để đối chiếu.

[Mặt trước](M031/After/Letter.png) · [Mặt sau phóng lớn](M031/After/LetterBack.png) · [Lịch trực](M031/After/Calendar.png) · [Sổ bàn giao](M031/After/Notebook.png). Hai mẫu cuối là mô hình tạm hạng C dựng bằng Unity, thay cho ảnh bì dùng chung. Mặt sau còn đơn giản và chữ giảng giải vẫn nằm ở cột phải.

Bản Windows đầu tiên làm bóng giả dưới bàn thành mảng đen. So sánh [lỗi](M031/BuildShadowDefect.png) và [bản đã sửa](M031/OfficeCamera.png) từ cùng camera tại 1920 × 1080. Đây là ảnh từ camera trong bản Development không có lớp giao diện. Hình trong bảng dưới lấy từ Play Mode ở Editor, một số góc cận đặt camera bằng mã.

## Kiểm tra kỹ thuật

- Blender MCP 4.5.17 LTS kiểm tra hai scene nguồn VA98 và DeskProxy, đối chiếu scene VA98 Recovery. Bộ cũ tổng 33.320 tam giác, bộ mới 31.544. Số này chưa nhân số lần đặt và không đo trực tiếp chi phí mỗi khung hình.
- Kiểm tra 15 mesh mới bằng loop_triangles với ngưỡng diện tích dưới 1e-13. Không phát hiện tam giác dưới ngưỡng. Mỗi mesh có một lớp UV và scale (1,1,1). Kết quả đối chiếu của Unity cho thấy đủ 15 mesh với số tam giác khớp và mảng UV có dữ liệu.
- Chi tiết kích thước, vật liệu, số tam giác và dung lượng nằm trong [Geometry.json](../Blender_Project/Recovery/Geometry.json). Kích thước theo trục Blender X, Y, Z. Pivot đáy cho đồ đặt, mép bản lề cho cửa. Nguồn [VA98_Recovery.blend](../Blender_Project/Recovery/VA98_Recovery.blend) bố trí mẫu cách nhau để dễ mở xem. Các FBX xuất riêng tại gốc, mặt trước theo -Y của Blender.
- Hình học tự tạo bằng Blender Python. Mặt cong dùng chuẩn hóa hướng theo vòng, các cạnh hộp có tiết diện bo. UV chiếu theo trục chính từng mặt ở cùng tỷ lệ cho vật liệu lặp. UV có chồng lấp và chưa đóng gói để vẽ riêng hoặc bake ánh sáng. Chưa kiểm thủ công toàn bộ tiếp tuyến, bao bề mặt kín hoặc lật pháp tuyến ở từng góc khuất. Họa tiết và chữ ghép có lớp mặt đơn. Không dùng chúng làm collider.
- Nguồn hình học là nguyên bản cho dự án. Không nhập mẫu thương mại hoặc tài sản trò chơi khác. Nhận diện lịch sử ở mức thiết kế hư cấu, chưa xác thực mẫu thiết bị thực tế cụ thể tại Việt Nam năm 1998. Vật liệu Blender là cơ sở định màu, cần đánh giá vật liệu chạy trong Unity qua ảnh trong game.
- Khung cửa sổ và kiến trúc là phần dựng môi trường Unity. Không tính chúng thành mẫu FBX. Hồ sơ chọn nhân vật vẫn dùng tranh minh họa. Tách hai biến thể bằng dáng tóc và biểu tượng, chưa có ảnh nhân sự cuối.

## Bằng chứng hình ảnh

[Render Blender cũ](M03/Blender.png) · [Render Workbench mới](M03_1/Blender_Kit.png). Ảnh mới chuẩn hóa tỉ lệ từng mẫu để duyệt hình dáng. Đối chiếu kích thước qua JSON hoặc cảnh thật.

| Cảnh Unity | Mốc gốc | Bản sửa |
|---|---|---|
| Office | [Trước](M031/Before/Office.png) | [Sau](M031/After/Office.png) |
| Desk | [Trước](M031/Before/Desk.png) | [Sau](M031/After/Desk.png) |
| Phone | [Trước](M031/Before/Phone.png) | [Sau](M031/After/Phone.png) |
| Player | [Trước](M031/Before/Player.png) | [Sau](M031/After/Player.png) |
| Cassette | [Trước](M031/Before/Cassette.png) | [Sau](M031/After/Cassette.png) |
| Parcel | [Trước](M031/Before/Parcel.png) | [Sau](M031/After/Parcel.png) |
| Letter | [Trước](M031/Before/Letter.png) | [Sau](M031/After/Letter.png) |
| Photo | [Trước](M031/Before/Photo.png) | [Sau](M031/After/Photo.png) |
| Files | [Trước](M031/Before/Files.png) | [Sau](M031/After/Files.png) |
| Door | [Trước](M031/Before/Door.png) | [Sau](M031/After/Door.png) |
| Selection | [Trước](M031/Before/Selection.png) | [Sau](M031/After/Selection.png) |
