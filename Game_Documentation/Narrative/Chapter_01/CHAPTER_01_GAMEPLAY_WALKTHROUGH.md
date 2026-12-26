# Chương 01 • Cuộc gọi của người chết
## Từ bàn hồ sơ đến bức ảnh · có lời giải

**Bản chơi M03.1 Controls dừng ở tựa chương 02.15.** Có thể mở sổ ở 02.16. Từ 02.17 là thiết kế để triển khai. [Tình trạng từng bước](CHAPTER_01_GAMEPLAY_TRACEABILITY_MATRIX.md) · [Lời giải và gợi ý](CHAPTER_01_PUZZLES.md) · [Sơ đồ đi lại](CHAPTER_01_LEVEL_DESIGN.md)

**Đường đi ngắn.** Chọn hồ sơ → hồi ức → cửa → kiện → 01 → ảnh → nhãn → máy băng → điện thoại → tựa. Theo thiết kế, đi tiếp tới cổng và sảnh, xem thư phòng, hỏi ba người nhà, lấy hai lời khai riêng, tra bưu điện và kho, về pháp y, ráp bảng rồi đối chất, nộp báo cáo và soi ảnh 02.

◇ là tùy chọn. Mỗi dòng kế thừa địa điểm, âm nền và mục đích ở đầu cảnh. Cột “cần” liệt kê các đầu vào cùng phải có. 005 là C01-E005. BOOK là phiếu giao sách, CUP là ảnh kiểm kê và SIGHT là góc nhìn của Cúc. Đây là dấu đã xem. Số có dấu chấm là bước đã hoàn tất. Tên trong ngoặc vuông là ID tương tác. Cột cuối gợi ý tuyến chính. Có thể ghé dòng ◇ khi đủ điều kiện.

“Ghi” mô tả phản hồi và cập nhật sổ. Dòng không cấp mã giữ nguyên chứng cứ. Không có thoại ngoài đoạn dẫn hoặc [L00–L15](CHAPTER_01_DIALOGUE.md). Bản hiện hành dùng phụ đề và âm tạm. CP00–02 tương ứng tiến độ lưu hiện tại. Các CP sau tựa là đề xuất, lưu sau thao tác đã xác nhận. “Giữ” duy trì mốc cũ. Nạp lại thoại dở từ đầu đoạn. Từng bước dùng điều khiển dưới đây trừ khi ghi rõ lệnh khác. Khi đã ở trong giao diện, không cần bấm E lần nữa. Tự đi giữa các vật trong cùng phòng, xác nhận điểm đến để đổi địa điểm.

| Chế độ | Đầu vào mặc định | Camera và di chuyển |
|---|---|---|
| Menu | Nhấp nút | Khung bàn cố định, khóa bước |
| Phim | Chờ hoặc Enter, Space dừng | Khung phim, khóa bước và nhìn |
| Đi bộ | WASD, chuột, E khi có nhắc | Mắt người chơi, tự đi |
| Soi | E nếu ngoài cảnh, nhấp chi tiết, F lật, cuộn phóng | Khung vật riêng, khóa bước |
| Hỏi | E gặp, nhấp câu hoặc đưa thẻ | Giữ chỗ, khóa hướng, cận người nói |
| Bảng | J mở, chọn hai đầu, nhấp Nối rồi Xác nhận | Bảng tĩnh, khóa bước |
| Sổ | Nhấp mục, Esc lùi | Giữ mắt, khóa bước |

## S00 · Văn phòng · bàn hồ sơ

**Chọn một đời sống duy nhất.** Mưa xa, đèn bàn và máy chữ. Vào từ trình đơn.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **00.01** ◇ · START | Menu [Settings] · Chọn Cài đặt, kéo độ nhạy và góc nhìn, bấm Lưu và trở về | Hai thước đổi số, tiếng nút nhẹ | Trở về menu với giá trị mới | Không muốn đổi thì Esc trước khi chỉnh | giữ → 00.03 |
| **00.02** ◇ · START | Menu [Continue] · Chọn Tiếp tục nếu có hồ sơ hợp lệ | Tờ hồ sơ cũ mở, tiếng giấy | Nạp mốc đã lưu rồi rời tuyến tạo mới | Nếu nút mờ, giữ tệp cũ và chọn lượt mới khi sẵn sàng | giữ → mốc hợp lệ |
| **00.03** · START | Menu [Menu] · Chọn Trò chơi mới | Hai tập hồ sơ trượt vào vùng sáng, sột soạt | Hiện tên hai điều tra viên, chưa ghi hồ sơ | Esc quay về trước khi xác nhận | giữ → 00.04 |
| **00.04** · 00.03 | Menu [Dossier] · Đọc hai thẻ sinh năm 1972. Giữ thẻ đang chọn hoặc bấm Chọn hồ sơ ở thẻ kia | Chân dung, dấu ĐÃ CHỌN và biểu tượng đổi bên, không thoại | Chỉ một thẻ có nút Tiếp nhận hồ sơ | Nhầm thẻ thì chọn lại trước khi đóng dấu | giữ → 00.05 |
| **00.05** · 00.04 | Menu [Stamp] · Bấm Tiếp nhận hồ sơ trên thẻ đã chọn | Dấu đỏ hạ xuống, tiếng dập giấy L00 | Lưu tên và cảnh, vào hồi ức sau 1,1 giây | Ô lưu hiện tại bị thay khi xác nhận. Nếu ghi lỗi, giữ phiên và thử lưu lại | CP00 → 01.01 |

## S01 · Sân dưới trăng · 1980

**Hiểu lời cha trước khi nhận vụ án.** Gió qua hiên, một nốt trầm. Vào từ 00.05.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **01.01** · 00.05 | Phim [Memory] · Xem cảnh cha gọi tên con tám tuổi. Chờ hết câu đầu | L01 memory0, bóng hai người, gió khẽ | Phong nghe về gió, Nguyệt nghe về trăng | Sai tên thì kiểm tra hồ sơ đã chọn | CP00 → 01.02 |
| **01.02** · 01.01 | Phim [Memory] · Theo dõi lời cha về sửa sai đến câu hỏi của đứa trẻ | memory1–5, cha đáp “Thì con cũng không được ngoại lệ.” Gió tắt | Trả góc nhìn văn phòng khi câu cuối kết thúc | Nếu dừng ở phụ đề, nhấn Space để tiếp tục | CP01 → 02.01 |

## S02 · Phòng trực · 12/11, 22:30–22:40

**Nối kiện vô danh với người xin gặp.** Mưa kính, đèn vàng, tiếng máy cơ. Vào từ 01.02.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **02.01** · 01.02 | Đi bộ [Knock] · Đợi ba tiếng gõ, khoảng nghỉ rồi một tiếng nữa. Xoay về cửa cạnh lịch | Cửa vẫn đóng, tiếng gõ 3 + 1 | Hiện “Kiểm tra cửa phòng.” Mục tiêu mở ngay khi có quyền đi | Không nghe hết vẫn tìm cửa theo lịch | CP01 → 02.04 |
| **02.02** ◇ · 02.01 | Đi bộ [Photo] · Lại bàn, ngắm khung ảnh bên đèn rồi nhấn E | Ảnh nâng vào khung soi, giấy sột soạt | Xem tên cha con đúng hồ sơ. Esc để về phòng | Ngắm phần khung phía trên mặt bàn | giữ → 02.04 |
| **02.03** ◇ · 02.01 | Đi bộ [Radio] · Đến bàn phụ, chọn đài bằng E | L02 bản tin mưa bến phà, chữ trên màn hình | Đọc rồi đóng. Không thêm chứng cứ | Nếu ngắm nhầm máy chữ, chỉnh lên mặt số radio | giữ → 02.04 |
| **02.04** · 02.01 | Đi bộ [Door] · Đi đến cửa, đặt tâm lên cánh, bấm E một lần | Cửa xoay 90°, tiếng bản lề. Hành lang trống | Lưu bước Door, chờ cửa mở hết | Chưa có nhắc thì tiến trong 2,5 m, nhìn chính giữa | Door → 02.05 |
| **02.05** · 02.04 | Đi bộ [Parcel] · Nhìn xuống nền bên kia ngưỡng, bấm E khi hiện Kiểm tra kiện hàng | Thùng buộc dây vào khung trái, tiếng giấy | Hiện nhãn Phòng điều tra, chưa nhận vật | Đứng lùi khỏi kiện để thấy mặt trên. Esc rồi ngắm lại | Door → 02.07 |
| **02.06** ◇ · 02.05 | Soi [Parcel] · Nhấn F đọc biên giao và dùng con lăn xem nhãn | Mặt sau quay ra, hiện 22:30, không thoại | Biết bên nhận, chưa xác định người gửi | F lật lại. Thao tác này không khóa bước nhận | Door → 02.07 |
| **02.07** · 02.05 | Soi [Parcel] · Bấm Nhận kiện hàng | Kiện biến khỏi nền, bì mở hiện lên, giấy lật | **001** · Sổ có kiện vô danh và câu hỏi ai gửi. Mười bì, chỉ 01 mở | Nếu đã nhận, I mở lại vật đang dở | Parcel → 02.08 |
| **02.08** · 02.07 | Soi [Letter] · Kiểm tra số 01 và mép ảnh. Bấm Xem ảnh trong bì | Ảnh thay bì, tiếng giấy. Bì 02–10 vẫn niêm | Hiện tên Thẩm Đức Viễn, đường Hòa Bình, 12/11 | Esc rồi I mở lại 01, không cho xem trước 02 | Parcel → 02.09 |
| **02.09** · 02.08 | Soi [Victim] · Lật ảnh nếu cần rồi bấm Ghi nhận | Ảnh được cất, nhãn băng hiện lên, tiếng giấy | **003** · Lưu ảnh và địa chỉ chờ đối chiếu | Nếu vừa đặt ảnh xuống, I rồi chọn Xem ảnh trong bì | Letter → 02.10 |
| **02.10** · 02.09 | Soi [Cassette] · Đọc “Đừng nghe nếu vẫn còn tin cha mình.” rồi Ghi nhận | Cuộn băng xoay về nhãn, tiếng cất vật | **002** · Ghi băng vào sổ, mục tiêu về bàn | I mở lại nhãn trước khi xác nhận | Cassette → 02.11 |
| **02.11** · 02.10 | Đi bộ [Tape] · Tự quay về bàn. Ngắm máy giữa khung ảnh và điện thoại rồi bấm E | Bắt đầu phát băng, tiếng cơ và phụ đề tape6 | Chuyển sang nghe, ngừng đi | Nếu chỉ xem máy, hoàn tất nhãn ở bước trước | Cassette → 02.12 |
| **02.12** · 02.11 | Phim [Tape] · Nghe hết tape6–18, chú ý lời hẹn hụt và chín lời khai | L02 “Ông ấy đã không đến.” Băng dừng, điện thoại reo | Sổ mở câu hỏi về giọng băng, chín lời khai và cha | Space tiếp tục. Có thể nghe lại từ sổ sau khi hết băng | Tape → 02.13 |
| **02.13** · 02.12 | Đi bộ [Phone] · Đến đầu bàn bên phải khi nhìn từ cửa, nhắm ống nghe, bấm E | Chuông ngừng, Khiêm gọi đúng tên qua call19 | Hiện người báo tin là Khiêm | Nếu máy chưa reo, kiểm tra đã hết tape18 | Tape → 02.14 |
| **02.14** · 02.13 | Phim [Phone] · Theo dõi câu hỏi về nạn nhân, đối chiếu ảnh 01 khi nghe tên Viễn | call20–22, lời nhắc trùng ngày và địa chỉ | Mở câu hỏi về người báo án. Đích thiết kế cho chọn ảnh 003 bằng tay | Nếu quên tên, xem lại 003 sau đoạn thoại | Tape → 02.15 |
| **02.15** · 02.14 | Phim [Phone] · Nghe “Ai báo án?” và “Chính ông ấy.” đến khi chuyển tựa | call23–24, ngắt tiếng, tựa chương hiện | **004** · Ghi phiếu gộp, đánh dấu ảnh trùng, chưa xác minh người gọi | Nếu còn tạm dừng, Space. Nạp lại sau cuộc gọi sẽ về tựa | CP02 → 02.17 |
| **02.16** ◇ · 02.15 | Sổ [Journal] · Chọn Sổ tay, lần lượt mở kiện, ảnh, băng và điện thoại | Bốn dòng chứng cứ, âm giấy. Nút nghe lại trên băng | Có thể đọc lại, trở về tựa bằng Lưu và về tựa chương | Nếu đang ở bản đọc, Esc về danh sách trước | CP02 → 02.17 |
| **02.17** · 02.15 | Menu [Travel] · Chọn đi đường Hòa Bình trên màn tựa, xác nhận địa điểm | Địa chỉ trên phiếu sáng lên, mưa lớn dần | Tải lề phố. Đây là điểm nối còn thiếu ở bản Windows | Hủy giữ tựa. Bản hiện có dừng tại đây | CP02 → 03.01 |

## S03 · Đường Hòa Bình · 23 giờ, 12/11

**Kiểm tra lần đến của khách.** Mưa dưới đèn đường, tiếng xe đội tắt máy. Vào từ 02.17.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **03.01** · 02.17 | Đi bộ [Gate] · Từ xe đi bộ tới mái che. Bấm E trên sổ của người gác | Bản trích dừng ở 19:00, mưa gõ mái | Mở câu hỏi về lượt khách cuối | Cổng chưa mở thì tìm quầy bên cạnh, không cần hỏi Cúc | CP03.01 → 03.02 |
| **03.02** · 03.01 | Soi [Gate] · Lật sang trang sau. Đánh dấu cả 18:10, 19:42 và 21:24 | Ba dòng cùng tên sáng lần lượt, tiếng giấy lật | Sổ ghi ba lượt cần xác minh | Thiếu một dòng thì trở lại trang gốc | CP03.02 → 03.03 |
| **03.03** · 03.02 | Hỏi [Guard] · Hỏi người gác có phải cùng một người. So câu trả lời với cả hai trang | Ông chỉ từng dòng, chìa khóa khẽ chạm | **012** · Lưu sổ đầy đủ, mở bản đồ các hồ sơ S04–11 | Nếu chỉ có bản trích, quay lại bàn gác | CP03.03 → 03.04 hoặc hồ sơ 04–11 |
| **03.04** · 03.03 | Đi bộ [Delivery] · Qua cổng vào sảnh, ngắm phiếu giao sách cạnh sổ nhận rồi E | Tên Mai và chữ ký Viễn, giấy sột soạt | **BOOK** · Giữ bản đối chiếu 19:50 để tìm Mai và ghép lời Bảo | Có thể quay lại sảnh từ bất kỳ hồ sơ nào sau 012 | CP03.04 → 04.01 |
| **03.05** ◇ · 012 | Hỏi [Cuc] · Sang nhà bên, hỏi “Bác thấy từ đâu?” rồi hỏi riêng chuyện tiền | L03 Cúc chỉ cửa sổ. Chỉ nghe chữ tiền | **014** · Ghi tin đồn, chưa xác nhận đòi thừa kế | Nếu hỏi đảo thứ tự vẫn cho hỏi lại | ghi phụ 03.05 → 03.06 hoặc bản đồ |
| **03.06** ◇ · 014 | Đi bộ [Window] · Đứng cạnh cửa sổ Cúc, bấm E xác nhận đường nhìn tới cổng | Khung cửa che thư phòng, tiếng mưa ngắt quãng | **SIGHT** · Đánh dấu phạm vi lời kể để làm P08 | Đổi vị trí trong phòng, giữ lời khai | ghi phụ 03.06 → bản đồ hoặc P08 |

## S04 · Tầng trên · thư phòng đêm 12/11

**Tách tình trạng cửa và nội dung trang đầu.** Đèn bàn rọi giấy, tích tắc xa. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **04.01** · 012 | Đi bộ [StudyDoor] · Từ sảnh lên thang, đi theo biển thư phòng. Xem cửa cùng Nghi | Chìa ở ngoài, Nghi hỏi ai thấy cửa đóng, L04 | Đặt câu hỏi cửa khóa từ bao giờ | Nếu lối bị chắn, đợi người đứng tránh, giữ điểm đứng | CP04.01 → 04.02 |
| **04.02** · 04.01 | Hỏi [Nghi] · Hỏi có người quan sát liên tục không. Xin đọc biên bản của thợ và người mở | Nghi chỉ ghi nhận lúc phát hiện, tiếng lật sổ | Ghi Tĩnh Lan thấy khóa 21:41 | Nếu chọn khóa từ trong, hỏi lại về chìa ngoài | CP04.02 → 04.03 |
| **04.03** · 04.02 | Soi [Latch] · Chọn xem thử khép cửa trong bản minh họa rồi đánh dấu chốt tự bắt | Lẫy khép kêu tách. Không đóng lối thật | **007** · Lưu cơ chế và giới hạn thời gian quan sát | Không đoán người khép. Chọn xem lại nếu bỏ lỡ | CP04.03 → 04.04 |
| **04.04** · 04.03 | Đi bộ [Page] · Vào phòng, E trên tờ rời giữa bàn, đọc hai câu đầu | Ánh đèn qua vết gấp, giấy mở | Ghi giả thuyết tự sát đang tranh chấp | Tránh chọn đồng hồ sát bên, xem bản chữ nếu lóa | CP04.04 → 04.05 |
| **04.05** · 04.04 | Soi [Page] · Phóng lề, đánh dấu 1/2, chữ ê lệch và góc giấy sót. Yêu cầu so giấy | Ba dấu ghim, tiếng bút chì | **005** · Lưu trang đầu và yêu cầu tìm phần sau | Thiếu dấu nào thì thu nhỏ và chọn lại vùng đó | CP04.05 → 04.07 |
| **04.06** ◇ · 04.05 | Soi [Clock] · E trên đồng hồ, so kim với phiếu thợ | Kim 20:47, phiếu ghi chạy thất thường, không có tiếng máy | **006** · Ghi giờ chỉ trên mặt, chưa phải giờ chết | Tháo ghim giờ chết nếu đã gắn nhầm | ghi phụ 04.06 → 04.07 |
| **04.07** · 04.05 | Đi bộ [Cup] · Tại mép bàn, chọn ảnh kiểm kê cốc xanh, khay và ấm, chuyển yêu cầu mẫu cho Nghi | Ba nhãn hiện tách biệt, tiếng máy ảnh | **CUP** · Ghi mẫu cốc riêng, trà riêng. Có biên bản để nhận E ở S10 | Nếu quay lại muộn, dùng bản kiểm kê tại bàn | CP04.07 → 05.01 |

## S05 · Phòng khách tầng trệt · 13/11

**Kiểm tra vai trò người vợ.** Trà nguội trên khay, mưa thưa. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **05.01** · 012 | Hỏi [Wife] · Ngồi đối diện theo góc thoại hoặc đứng cạnh ghế. Hỏi Tĩnh Lan về trà và cốc xanh | L05 bà chỉ khay, tách chạm đĩa | Ghi 20:20 bà mang trà, cốc đã ở đó | Nếu hỏi lá thư trước thì trở lại chủ đề khay | CP05.01 → 05.03 |
| **05.02** ◇ · 05.01 | Soi [Threat] · Xin xem thư cất trong khăn, lật dấu bưu điện | Mép thư sờn, tiếng giấy | **011** · Ghi thư có trước 06/11, chưa rõ người viết | Từ chối lần đầu thì quay lại L05 | ghi phụ 05.02 → 05.03 |
| **05.03** · 05.01 | Hỏi [Wife] · Hỏi “Ai ở dưới với bác?” và xin sổ khám | Bà đưa sổ, nhắc cô y tá | Mở đối chiếu thời gian chăm sóc | Hỏi lại dù đã chất vấn bà | CP05.03 → 05.04 |
| **05.04** · 05.03 | Soi [Nurse] · Đánh dấu các lần đo và mở lời y tá ký kèm. Kéo thành đoạn 19:35–20:10 | Các mốc nối trên dải giờ, bút gạch | **025-A** · Lưu đối chứng người vợ ở tầng trệt | Nếu gắn nhầm giờ mang trà, đặt lại theo giờ đo | CP05.04 → 06.01 |

## S06 · Phòng Văn và két gia đình · 13/11

**Kiểm tra tiền bạc và hành trình.** Tiếng xe qua cầu, giấy vé nhàu. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **06.01** · 012 | Hỏi [Son] · Lên phòng Văn, hỏi hạn trả và lý do xin tiền tối ấy | L06 Văn chỉ ngăn kéo, cựa ghế | Ghi áp lực tài chính cần kiểm tra | Hỏi lại sau câu chất vấn thừa kế | CP06.01 → 06.02 |
| **06.02** · 06.01 | Đi bộ [Drawer] · Đứng lệch khỏi ngăn kéo, E mở ngăn bàn được chỉ | Ngăn trượt, gỗ kêu | Hiện giấy đòi nợ | Nếu vướng, tự lùi rồi mở lại | CP06.02 → 06.03 |
| **06.03** · 06.02 | Soi [Debt] · Chọn giấy nợ, so ngày đến hạn với xác nhận của chủ nợ | Hai ngày 13/11 cạnh nhau, giấy lật | **010** · Lưu khoản nợ được xác nhận | Đừng dùng ngày ký làm hạn trả | CP06.03 → 06.04 |
| **06.04** · 06.03 | Đi bộ [Safe] · Tới két gia đình ở phòng chính, xin bản di chúc đã được mở cho đội | Cánh két mở, tiếng tay nắm | Hiện bản gia đình và bản lưu công chứng | Không cần mã. Chọn hồ sơ được phép xem | CP06.04 → 06.05 |
| **06.05** · 06.04 | Soi [Will] · Đối chiếu đoạn người hưởng và bản lưu | Gạch dưới phần của Văn, bút chì | **009** · Văn hưởng một phần, chưa có chứng cứ về hành vi | Nếu chọn toàn bộ, đọc tiếp điều khoản chia | CP06.05 → 06.06 |
| **06.06** · 06.05 | Hỏi [Son] · Trở về hỏi chuyến qua cầu. Xin vé và lời phụ xe | L06 Văn đưa vé, tiếng xé cuống cũ | Gắn tên Văn vào hành trình cần kiểm | Nếu chỉ có vé thì hỏi thêm người nhận mặt | CP06.06 → 06.07 |
| **06.07** · 06.06 | Soi [Bus] · Ghép vé với lời phụ xe và hai dấu trạm xa 19:45, 20:05 | Vé đặt giữa hai dòng trạm, tiếng đóng dấu | **025-B** · Lưu đối chứng Văn trên xe trong khoảng giao | Thiếu trạm sau thì lật sổ và kiểm tên hành khách | CP06.07 → 07.01 |

## S07 · Bếp và sân cân · 13/11

**Tìm lý do giấu buổi gặp đầu.** Bếp nguội, cân sắt va nhẹ. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **07.01** · 012 | Hỏi [Keeper] · Từ phòng ăn xuống bếp, hỏi Nghĩa về đầu tối | L07 “Đầu tối ông chủ ở một mình.” Tiếng cân dừng | Giữ lời đầu nguyên văn | Nếu đã xem tủ vẫn lấy lời đầu trước khi đưa giấy | CP07.01 → 07.02 |
| **07.02** · 07.01 | Hỏi [Keeper] · Đưa 012, chỉ dòng 18:10. Hỏi về lời hứa và bìa bản than | Nghĩa nhận đã gặp Nhược Lan, chỉ hướng tủ | **015** · Lưu lời sửa riêng, chưa xác nhận lý do | Chọn nhầm 21:24 thì trở về lần đầu | CP07.02 → 07.03 |
| **07.03** · 07.02 | Soi [Rice] · Ra sân bếp. Đọc phiếu cân liên tiếp, đối chiếu chữ ký Nghĩa và hai người giao gạo | Các hàng 19:40–20:00, giấy cân sột soạt | **025-C** · Lưu đối chứng tại sân bếp. Không lẫn người giao sách | Mở phụ lục hãng gạo nếu thiếu người xác nhận | CP07.03 → 08.01 |

## S08 · Phòng hỏi · hai lượt riêng ngày 13/11

**Ghi lời độc lập trước khi đối chiếu.** Quạt chậm, ghế kéo. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **08.01** · 012 | Hỏi [Secretary] · Chọn phiên Nhược Lan. Hỏi giờ về, có quay lại và có đưa vật gì không | L08 bà nói về lúc 18:50, phủ nhận cả hai việc, tiếng bút | Lưu lời gốc chưa tranh luận | Nếu đã đưa sổ, vẫn mở biên bản lời đầu | CP08.01 → 08.02 |
| **08.02** · 08.01 | Hỏi [Statement] · Yêu cầu ký, chọn lưu bản khai rồi đặt 012 bên cạnh | Bà giữ lời, hai dòng cổng hiện riêng | **021** · Đánh dấu phủ nhận đang tranh chấp. Cho yêu cầu thu cặp | Nếu chọn chất vấn trước, quay lại mục ký | CP08.02 → 08.03 |
| **08.03** · 012 BOOK | Hỏi [Mai] · Chọn phiên riêng của Mai theo phiếu giao sách. Hỏi quen ai và có đọc số lọ không | L09 Mai nhận cả hai người, chỉ thấy nhãn rách | Lưu giới hạn nhận diện. Không cho Mai xem ghi chú Bảo | Thiếu phiếu thì về sảnh S03.04 | CP08.03 → 08.04 |
| **08.04** · 08.03 | Hỏi [Mai] · Đề nghị kể liền mạch từ khi đợi ký tới khi rời phòng | Mai nhắc phòng khám, trao lọ và dùng ngay với cốc xanh, tiếng lật phiếu | **024-C** · Lưu nhân chứng giao nhận, số lọ vẫn bỏ trống | Chọn sai người đọc số thì xem lại lời kể | CP08.04 → 09.01 |

## S09 · Bưu điện · 13/11

**Phân biệt lời nhắn và cuộc gọi thật.** Máy bàn và tiếng lật sổ ca. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **09.01** · 012 | Đi bộ [Switch] · Tới quầy, E lấy phiếu nối máy đêm 12 và sổ trực đội | Phiếu chỉ có tuyến và giờ, chuông quầy | Đặt 004 ở cột đối chiếu | Nếu chọn nhầm ngày, đổi lại 12/11 | CP09.01 → 09.02 |
| **09.02** · 09.01 | Soi [Calls] · Đọc từng dòng người nhận ghi. Tách 19:18 Viễn xin giao giấy và 21:48 Tĩnh Lan báo tin | Hai thẻ người gọi tách khỏi phiếu gộp, bút gạch | Ghi hai chủ thể và mục đích khác nhau | Nếu cho rằng phiếu nối máy ghi lời thoại, chọn sổ người nhận | CP09.02 → 09.03 |
| **09.03** · 09.02 | Hỏi [Bao] · Hỏi Lê Bảo giờ nghe và giờ sao. Mở hai cột trên sổ gốc | L10 Bảo chỉ 20:03 và 21:06, tiếng chuông dứt | **016** · Lưu 016 với ba cuộc gọi và một dòng sao | Nếu đếm bốn cuộc, mở cột đổi ca | CP09.03 → 09.04 |
| **09.04** · 09.03 BOOK | Soi [BaoLog] · Đặt ghi chú 20:03 cạnh phiếu sách 19:50 có chữ ký Viễn. Khoanh V17 và tên người giao | Hai mốc trên nền giấy, tiếng kẹp | **024-D** · Lưu lời người nhận điện về số lọ trước tử vong | Thiếu giờ giao thì lấy phiếu tại S03.04 | CP09.04 → 11.01 |
| **09.05** ◇ · 016 001 002 | Soi [Courier] · Xin sổ phòng đọc cùng phiếu chạy thư. Sắp 21:00, 21:15, 21:30, 22:30 trước 22:40 | Dòng hẹn vắng và hai dấu giao, tiếng lật | **027** · Lưu cơ chế dự phòng. Không gán giờ thu chính xác hay danh tính | Đặt “Ông ấy đã không đến” sau hết chờ. Giờ thu để trống | ghi phụ 09.05 → 11.01 |

## S11 · Kho trên tầng và bản sao tòa · 13/11

**Khôi phục văn bản và phạm vi chữ ký.** Bụi trong vệt sáng, tiếng dây buộc. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **11.01** · 012 | Đi bộ [Archive] · Từ chiếu nghỉ đến phòng lưu, mở tủ theo nhãn bản đánh máy | Cánh tủ mở, dây buộc tuột | Hiện bản than và bìa. Không bắt buộc biết lời Nghĩa | Nếu chưa hỏi Nghĩa vẫn được đọc nhãn tủ | CP11.01 → 11.02 |
| **11.02** · 11.01 | Soi [Carbon] · Mở cả hai tờ, so chữ ê và sổ đánh máy ghi hai trang | Dòng tiếp nói sẽ công khai tài liệu, tiếng giấy than | Đọc lại ý nghĩa “kết thúc” | Nếu mới có trang sau, lật về 1/2 | CP11.02 → 11.03 |
| **11.03** · 11.02 | Soi [Cover] · Lật bìa, khoanh lời dặn giấu cuộc gặp đầu. So bút tích với sổ Viễn | Bìa lật, bút gạch | **008** · Lưu trọn bản than và nguồn lời dặn | Nếu đến trước S07, để chờ lời sửa | CP11.03 → 11.05 |
| **11.04** ◇ · 11.03 | Soi [StaffPhoto] · Xem ảnh cơ quan bên cạnh, lật chú thích và mở danh bạ | Hai tên thuộc cùng cơ quan, giấy ảnh lật | **013** · Ghi quan hệ công việc, chưa quy trách nhiệm | Không dựa vào hình dáng nếu thiếu chú thích | ghi phụ 11.04 → 11.05 |
| **11.05** · 11.03 | Hỏi [Chief] · Hỏi Nghiêm về chữ ký và xin đối chiếu sổ tòa | L12 ông chỉ cuối tập, tiếng bìa cứng | Có bản chuyển và sổ tòa để so | Sau câu chất vấn vẫn hỏi tiếp quyền đối chiếu | CP11.05 → 11.06 |
| **11.06** · 11.05 | Soi [CaseFile] · Chọn VA-1980-09. So ngày án 14/09/1980 và khoanh vị trí Hạ Hoài Chính ký chuyển | Chữ ký hiện ở trang chuyển, âm nền hạ | **018** · Ghi vai trò đã biết của cha | Nếu ghi “ra lệnh”, đọc lại tên cột | CP11.06 → 11.07 |
| **11.07** · 11.06 | Soi [Nine] · Mở phụ lục, đếm chín chữ ký rồi đặt lời tóm tắt cạnh danh sách | Chín dòng được người chơi đánh dấu, giấy lật | **019** · Lưu lời đặt Nguyễn Văn Lâm tại kho. Chưa rõ từng người biết gì | Nếu đếm cả người ký chuyển, bỏ trang bìa | CP11.07 → 11.08 |
| **11.08** · 11.07 | Soi [Unsent] · Đọc thư đề tên Chính, so nét với sổ Viễn và kiểm dấu gửi | Phong thư chưa gửi, tiếng giấy | **020** · Lưu ý muốn giao cho con Chính. Chưa chứng minh cha đã đọc | Nếu ghi đã nhận, xem lại tình trạng chưa gửi | CP11.08 → 11.09 |
| **11.09** · 11.08 | Soi [Index] · Đặt mục lục gốc cạnh bản sửa. Khoanh số tờ biên nhận biến mất | Khoảng trống giữa hai số, tiếng thước | Tìm chứng từ còn lưu theo số tờ | Chọn sai bản thì kiểm dấu gốc | CP11.09 → 11.10 |
| **11.10** · 11.09 | Soi [Receipt] · So nơi và giờ Lâm ký tại bến xa với giờ cháy được ghi ở kho | Hai vị trí khác nhau tại cùng mốc, giấy kéo | Ghi mâu thuẫn với bản tóm tắt | Nếu chỉ khớp ngày, mở cột giờ | CP11.10 → 11.11 |
| **11.11** · 11.10 | Soi [Revision] · So chữ ký phiếu sửa với hồ sơ nhân sự Nhược Lan | Hai chữ ký song song, tiếng bút | **022** · Lưu người sửa và chứng từ bị loại. Không suy người chỉ đạo | Tách chữ ký chuyển và chữ ký sửa | CP11.11 → 10.01 |

## S10 · Pháp y · hồ sơ ngày 15/11

**Nối vật, người biết nguy cơ và nguyên nhân.** Đèn trắng dịu, giấy lật. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **10.01** · 012 | Hỏi [Examiner] · Hỏi Nghi về bệnh cũ. Đọc báo cáo và so mã niêm phong với hồ sơ | L11 Nghi nói K gây tử vong, lật biên bản | **017** · Đánh dấu khoảng 20:30–21:10, loại nguyên nhân tự nhiên đơn thuần | Nếu lấy 20:47 làm điểm chết, chuyển sang dải giờ | CP10.01 → 10.02 |
| **10.02** · 005 008 012 021 | Soi [PaperLab] · Nộp 005 và 008, ghép góc sót với trang thu trong cặp, so câu tiếp | Hai mép trùng, tiếng giấy chạm | **023** · Xác minh trang hai từng ở trong cặp. Thời điểm lấy chưa rõ | Nếu thiếu trang thu, đối chiếu 012 với 021 để mở biên bản thu | CP10.02 → 10.03 |
| **10.03** · 012 021 | Soi [Bag] · Dùng 012 và 021 yêu cầu xem biên bản thu. Chọn ảnh lọ trong cặp và mảnh nhãn trên bàn | Hai nửa nhãn khớp, âm khóa hộp | **024-A** · Ghi liên hệ vật lý V17 với bàn. K riêng lẻ không định danh | Thiếu lời ký thì trở về S08.02 | CP10.03 → 10.04 |
| **10.04** · 10.03 | Soi [Pharmacy] · Tra số riêng V17 trong sổ nhà thuốc, xem chữ ký người nhận | Mở dòng ký nhận Nhược Lan, giấy sổ | Biết ai nhận vật, chưa biết ai giao | Nếu chỉ khớp loại, chọn số riêng | CP10.04 → 10.05 |
| **10.05** · 10.04 | Soi [Clinic] · Đọc xác nhận phòng khám không cử bà và cảnh báo có chữ ký đã đọc trước 12/11 | Hai giấy cạnh nhau, tiếng kẹp | **024-B** · Ghi người biết nguy hiểm và mâu thuẫn với lời mạo nhận | Nếu chỉ có đơn nhận, mở cả hai phụ lục | CP10.05 → 10.06 |
| **10.06** · 017 024-A CUP | Soi [Lab] · Chọn riêng hàng lọ, cốc xanh và mẫu Viễn. So từng mã với phiếu niêm phong | Ba dòng mang dấu K, âm bút | Ghi liên hệ vật với hậu quả, chưa gắn tên người | Nếu gộp ấm và cốc thì trở lại ảnh kiểm kê | CP10.06 → 10.07 |
| **10.07** · 10.06 | Soi [Controls] · Đọc thêm trà và thuốc thường. Xác nhận hai đối chứng âm tính | Bảng mở cột đối chứng, tiếng lật | **024-E** · Lưu phụ lục. Nhóm 024 chỉ hiện đủ khi có cả A–E | Thiếu mã thì sửa hàng sai, giữ hàng khác | CP10.07 → 10B.01 |

## S10B · Bảng tại đội · trước đối chất

**Tự phục dựng và thử giả thuyết.** Đèn bàn, tiếng ghim trên bảng. Vào từ 012.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **10B.01** · 012 004 012 016 017 024-D | Bảng [Time] · Mở bảng bằng J, đặt các thẻ người gọi, lượt khách, phiếu sách và khoảng tử vong theo giờ | Hai hàng sự kiện và ghi chép, tiếng ghim | **TIME** · Đánh dấu riêng 21:06 là bản sao. Đặt dải chết đúng hai đầu | Mở lại 016 hoặc 017 nếu lẫn thời điểm | CP10B.01 → 10B.02 |
| **10B.02** · 004 016 020 | Bảng [CallBoard] · P01 ghép đúng hai người trên phiếu gộp rồi nối thư chưa gửi | Hai ô chủ thể, tiếng ghim | **D01** · Chốt mục đích Viễn xin gặp con Chính | Bỏ suy đoán tự báo tử | CP10B.02 → 10B.03 |
| **10B.03** · 005 007 008 017 023 | Bảng [RoomBoard] · P02 ghép trang, chỉ giới hạn cửa và chọn mức chắc chắn về tự sát | Bản than phủ trang một, chốt khẽ kêu | **D02** · Chốt chứng cứ ban đầu chưa đủ. Xét tiếp chủ thể | Gỡ khẳng định giờ khép | CP10B.03 → 10B.04 |
| **10B.04** · 008 018 019 022 | Bảng [History] · P03 đặt biên nhận vào mục lục gốc, chỉ phần bị bỏ và điều Viễn định công bố | Trang bị thiếu trở về đúng dòng, tiếng giấy | **D03** · Chốt sai lệch hồ sơ năm 1980 | Nếu chọn công bố di chúc thì đọc tiếp trang hai | CP10B.04 → 10B.05 |
| **10B.05** · 008 022 018 | Bảng [History] · P03 nối phiếu sửa với nguy cơ bị truy trách nhiệm khi công bố | Hai vùng chữ ký tách riêng, tiếng ghim | **D07** · Chốt động cơ cản công bố. Chưa kết tội | Đọc đúng chức năng chữ ký | CP10B.05 → 10B.06 |
| **10B.06** · 012 021 024-D | Bảng [Visits] · P04 gắn lời phủ nhận với hai dòng sau và ghi chú Bảo | Ba lượt vào trên trục, tiếng bút | **D04** · Chốt hai lần trở lại. Không gọi 21:24 là lúc giao | Xem trang sau 012 | CP10B.06 → 10B.07 |
| **10B.07** · 012 015 008 | Bảng [Visits] · P04 đặt lời đầu và lời sửa của Nghĩa cạnh bút tích trên bìa | Hai lời cùng được giữ, kẹp giấy | **D05** · Chốt lý do giấu buổi đầu | Nếu gán lời hứa cho lượt cuối, sửa mốc | CP10B.07 → 10B.08 |
| **10B.08** · 009 010 025-B | Bảng [Alibi] · P05 đặt ngày nợ và di chúc cạnh hành trình Văn | Vé nằm giữa hai dấu trạm, tiếng ghim | **D06** · Chốt áp lực tiền và hành trình | Thiếu nhận mặt thì mở phụ lục xe | CP10B.08 → 10B.09 |
| **10B.09** · D06 025-A 025-B 025-C 024-C BOOK | Bảng [Alibi] · P05 đặt đường dọc 19:50. Gắn từng hồ sơ y tá, xe và cân vào đúng người | Ba dải giao đường dọc, tiếng ghim | **P05** · Loại từng người khỏi vai trò trực tiếp trao. Gom 025 | Đổi mốc tử vong về giờ phiếu sách | CP10B.09 → 10B.10 |
| **10B.10** · 017 024-A 024-B 024-E | Bảng [Samples] · P06 ghép A với E và 017. Đặt B ở nhánh người nhận cảnh báo | Hai nhánh riêng, tiếng nối thẻ | **P06** · Chốt nguồn vật và hậu quả, vẫn cần người chứng kiến | Không dùng chữ ký nhận thay hành vi | CP10B.10 → 10B.14 |
| **10B.11** ◇ · 014 SIGHT 009 010 | Bảng [Rumor] · P08 đánh giá lời Cúc bằng di chúc và giấy nợ | Thẻ tin đồn giữ màu riêng, tiếng giấy | **P08** · Chọn đúng một phần. Chưa chứng minh đòi thừa kế | Đọc lại góc nhìn cửa sổ | ghi phụ 10B.11 → 10B.14 |
| **10B.12** ◇ · 001 002 027 | Bảng [Sender] · So giờ hẹn hụt với biên giao và lời băng | Ba thẻ giấy cạnh băng, tiếng tua | **D09** · Để mở danh tính người gửi | Không suy giờ thu chính xác từ biên giao | ghi phụ 10B.12 → 10B.14 |
| **10B.13** ◇ · 018 020 | Bảng [Father] · Đặt bút tích người ký chuyển cạnh thư chưa gửi | Hai mép giấy thẳng hàng, tiếng bút | **D10** · Để mở mức cha biết | Gỡ kết luận cha đã đọc thư | ghi phụ 10B.13 → 10B.14 |
| **10B.14** · D01 D02 D03 D04 D05 D06 D07 TIME P05 P06 024-A 024-C 024-D | Bảng [Chain] · P07 chọn người giao, nối lời Mai với ghi chú Bảo và mảnh nhãn | Đặt người, vật, người nhận vào ba ô, tiếng ghim | **LINK** · Gắn đúng số với cảnh trao, không dùng lời thú nhận | Nếu gán Mai đọc số thì chuyển nguồn sang Bảo | CP10B.14 → 10B.15 |
| **10B.15** · 10B.14 017 023 024-A 024-B 024-C 024-D 024-E 025-A 025-B 025-C | Bảng [Chain] · P07 nối lời mạo nhận với cảnh báo, cốc và hậu quả. Giải thích trang hai và từng đối chứng | Bảng giữ toàn bộ liên kết, bút dừng | **D08** · Chọn Từ Nhược Lan rồi xác nhận lập luận, mở đối chất | Nếu chỉ có động cơ, kiểm tra nhánh hành vi và mẫu | CP10B.15 → 12.01 |

## S12 · Phòng hỏi · 15/11

**Cho người bị nêu tên phản hồi.** Ghế kéo, quạt dừng. Vào từ D08.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **12.01** · D08 | Hỏi [Confront] · Xác nhận đến phòng hỏi. Đưa cảnh báo 024-B hoặc sổ Bảo 024-D | L13 Nhược Lan im lặng hoặc từ chối, giấy đặt xuống | Ghi nội dung đã trình. Không tăng trọng lượng kết tội | Đưa nhầm tài liệu thì mở lại bảng, giữ D08 | CP12.01 → 12.02 |
| **12.02** · 12.01 | Hỏi [Confront] · Hỏi có bổ sung biên bản không, chọn ghi đúng lời từ chối | Biên bản đóng, tiếng bút | **HEARD** · Lưu đã đối chất, trở về đội qua xác nhận | Không chờ nhận tội. Có thể đọc lại L13 | CP12.02 → 13.01 |

## S13 · Bàn báo cáo của đội · tối 15/11

**Tách trách nhiệm hiện tại khỏi bí ẩn cũ.** Tiếng máy chữ ngắt dần. Vào từ HEARD D08.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **13.01** · HEARD D08 | Bảng [Report] · Mở báo cáo, điền người chịu trách nhiệm và gắn lại chuỗi đã chọn | Trang nháp hiện các ô nguồn, máy chữ gõ | Kiểm lại D01–08, từng nhánh trực tiếp và ngoại phạm | Nếu sửa kết luận thì xác nhận lại liên kết, giữ nguồn | CP13.01 → 13.02 |
| **13.02** · 13.01 | Hỏi [Partner] · Trả lời Khiêm. Chọn cha ký chuyển, chưa rõ mức biết và chưa rõ người gửi | L14 Khiêm hỏi phần về cha, tiếng máy dừng | Lưu giới hạn kết luận ngay cả khi bỏ D09 và D10 | Không ép đặt tên người gửi, chọn chưa biết | CP13.02 → 13.03 |
| **13.03** · 13.02 D01 D02 D03 D04 D05 D06 D07 D08 HEARD | Bảng [Report] · Đọc lại bản xem trước, bấm Ký và nộp rồi xác nhận | Dấu nhận hồ sơ, giấy rút khỏi máy | **FILED** · Khóa bản đã nộp và cho mở bì 02 | Nếu sai tên hoặc thiếu mắt xích, trở về đúng ô. Lưu lỗi thì giữ nháp | CP13.03 → 14.01 |

## S14 · Văn phòng · tối 15/11

**Tìm góc nhìn ngoài nhóm.** Chuông bàn, kính tối, một nốt trầm. Vào từ FILED.

| Bước · cần | Thao tác và mục tiêu | Hình, động tác và tiếng | Ghi khi thành công | Nếu vướng | Lưu → tiếp |
|---|---|---|---|---|---|
| **14.01** · FILED | Đi bộ [Second] · Tới bàn và E mở bì 02. Lấy ảnh nhóm | Giấy tách, ảnh trượt ra, tiếng giấy | Mở ảnh để kiểm tra, các bì sau vẫn đóng | Nếu chưa nộp thì trở lại báo cáo | CP14.01 → 14.02 |
| **14.02** · 14.01 | Soi [Group] · Đánh dấu từng người đứng trong nhóm trên mặt ảnh | Mỗi dấu có thể gỡ, bút chạm giấy | Đủ mười người trong nhóm, chưa cộng bóng | Đếm theo hàng và bỏ dấu trùng | CP14.02 → 14.03 |
| **14.03** · 14.02 | Soi [Group] · Lật ảnh, đếm chín tên rồi cất tạm | Ảnh lật, điện thoại reo | Ghi chênh một tên, trở về quyền đi | Nếu lẫn tên hiệu, chỉ đếm danh sách | CP14.03 → 14.04 |
| **14.04** · 14.03 | Đi bộ [FinalCall] · Đi tới điện thoại, E nhấc máy, chọn “Mười.” | L15 “Cháu nhìn thấy bao nhiêu người?” Chuông tắt | Nghe “Nhưng ngày hôm đó có mười một người.” | Nếu chọn chín, mở lại mặt ảnh và đếm lại | CP14.04 → 14.05 |
| **14.05** · 14.04 | Hỏi [FinalCall] · Hỏi người còn lại ở đâu rồi chọn “Người chụp ảnh?” | L15 giọng nữ nhắc cha, đường dây ngắt | Ghi lời gợi ý chưa kiểm chứng | Nghe lại bản chép, chưa gán danh tính | CP14.05 → 14.06 |
| **14.06** · 14.05 | Soi [Reflection] · Mở lại ảnh qua sổ, phóng ô kính sau nhóm, khoanh bóng người sau máy hướng về nhóm | Vùng kính rõ dần, tiếng giấy | Ghi bằng chứng có người ở vị trí máy | Nếu chỉ vào người thiếu tên, thu nhỏ rồi tìm hướng ống kính | CP14.06 → 14.07 |
| **14.07** · 14.06 | Soi [Sleeve] · Lật bao, đánh dấu HIỆU ẢNH TRI VI — 1980 và TV-80-441 | Hai dòng mực nổi trong khung đọc, rè nhẹ | **026** · Lưu ảnh đầy đủ, có hướng tra âm bản nếu còn | Thiếu mã thì đổi từ mặt ảnh sang bao | CP14.07 → 14.08 |
| **14.08** · 14.07 026 | Bảng [PhotoBoard] · P09 nối bóng với góc máy, mã lưu và dòng hiệu. Chọn chưa rõ danh tính | Câu hỏi “AI LÀ NGƯỜI ĐỨNG SAU MÁY ẢNH?” hiện, một nốt trầm | **D11** · Ghi D11, lưu hoàn thành. CASE 01 — SOLVED rồi CHAPTER 02 — THE ELEVENTH PHOTOGRAPH | Thiếu vùng thì quay lại đúng mặt. Không cần tìm âm bản | CP14.08 → Kết thúc |

## Khi đi khác thứ tự

- Sau 03.03, mỗi hồ sơ giữ ngày gốc. Trở về 13/11 sau khi mở báo cáo 15/11 là xem lại sự kiện có ngày ghi trên bìa. Nhân chứng không biết tài liệu thu sau buổi khai. Chỉ chú thích đối chiếu trên bảng riêng.
- Có thể đi 03 → 11 → 08 → 09 → 07 → 06 → 05 → 04 → 10. Đọc tủ trước vẫn phải hỏi Nghĩa để xác minh lời hứa. Nếu bỏ phiếu ở sảnh, quay lại 03.04 để mở lời Mai và đối chiếu Bảo.
- Đến pháp y sớm vẫn đọc 017. Phiếu chờ liệt kê nguồn còn thiếu từng hàng. Trở lại bằng bản đồ sau khi tìm đủ, không yêu cầu tua ngày.
- 10B là bảng dùng chung, mở từng dòng khi đủ nguồn. Được bỏ 006, 011, 013, 014, 027, P08, D09 và D10. D01–08 cùng chuỗi kiểm tra mở đối chất. Không dùng im lặng, ảnh 02 hoặc kiến thức chương sau để kết tội.
- Dừng tại tựa tiếp theo. Danh tính người chụp, người gửi, người gọi và mức cha biết vẫn để ngỏ.
