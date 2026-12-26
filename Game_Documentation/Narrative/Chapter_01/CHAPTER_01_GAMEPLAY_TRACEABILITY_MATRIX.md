# Ma trận Chương 01 • từ yêu cầu tới ca thử

Dùng ID bước để mở [thao tác chi tiết](CHAPTER_01_GAMEPLAY_WALKTHROUGH.md), ID vật tra [tương tác](CHAPTER_01_INTERACTION_DESIGN.md), TC tương ứng trong [kế hoạch thử](CHAPTER_01_TEST_PLAN.md). Tất cả dòng trong một mục dùng scene ghi ở đầu mục. 10B là giao diện trước S12, không thêm cảnh truyện. Các ID L chỉ đoạn kịch bản bao quanh bước, không tự phát cả đoạn cho từng vật. A và EV tham chiếu [danh mục](CHAPTER_01_ASSET_LIST.md), EV là mặt giấy hoặc vật phải tạo, A8 là UI không cần Blender. Với bảng dùng lại thẻ nguồn từ cột dữ liệu. P09 thuộc toàn S14.

**Cách đọc hiện trạng.** IMPLEMENTED có đường mã thực hiện chức năng. PARTIALLY IMPLEMENTED đã có một phần, còn thiếu trình bày, lựa chọn hoặc kiểm chứng kèm theo. NOT IMPLEMENTED là đích thiết kế. BUGGED có lỗi tái hiện chưa giải quyết hết. NOT TESTED chưa đo hoặc chưa thao tác trên thiết bị. Cột trạng thái ràng buộc chức năng, không chứng nhận đã bấm thử tay. Âm và diễn xuất ghi mục tiêu.

## Đối chiếu dự án

- Unity_Project/Assets/_Project/Chapter01/Office_Dev.unity có Office Prototype, Main Camera và Directional Light. Office.cs khởi tạo Investigator, Interior.cs tạo nội thất, Surface.cs gán vật liệu, Ambience.cs phát tín hiệu tạm, CaseData.cs giữ hồ sơ, OfficeTarget.cs giữ ID. Inspection.cs, Interior.cs, Surface.cs, OpeningUI.cs và Ambience.cs là các phần của Office. OfficeBenchmark.cs chỉ đo bản Development khi có cờ. Hai scene còn lại là bản sao và kiểm tra tích hợp. Không dùng chúng làm level.
- “runtime” là đối tượng hoặc giao diện tạo lúc chạy, chưa có prefab riêng. Tên ngắn Phone, LetterOpen… trỏ tới Blender_Project/Recovery/Exports và Resources/Recovery. PF_ cùng tên lớp của dòng chưa làm là đề xuất, không phải tệp đã tạo. S00–02 dùng Office.json, Opening.json với memory0–5, tape6–18, call19–24. Các lớp chức năng S03 trở đi và trạng thái thuộc cảnh chưa có phải bổ sung. Không suy có gameplay từ việc đã có một FBX.
- Sửa chênh lệch tài liệu cũ bằng cách lấy thứ tự chạy hiện tại là xem 01 trước nghe băng, sau đó điện thoại. call24 dừng ở “Chính ông ấy.” Phần dè dặt cuối L02 giữ làm chú giải khi xem 004, chưa có bản phiếu chi tiết trong UI. Hồi ức tự qua, không cần bấm vào ảnh để tiếp. Danh mục cũ ghi “chưa dựng” cả phòng trực, đối chiếu bộ Recovery cho bản hiện tại. Các thẻ 024, 025 là nhóm hiển thị, không phải lá thứ sáu và thứ tư.
- Quy định bổ sung để không kẹt tiến độ. Phiếu giao sách BOOK lấy độc lập ở sảnh. Biên bản thu cặp có sau 012 và 021, cùng dùng cho 023 và 024-A. CUP là ảnh kiểm kê trong S04. Tới S10 trước chỉ nhận phần đủ nguồn. Lượt 21:24 là lượt vào, không thể xác định từ đó ai đóng cửa hoặc giờ lấy trang. S11 diễn ra ngày 13, đọc trước S10 trong tuyến gợi ý dù số cảnh lớn hơn.

| Phạm vi ngang | Cơ sở | Trạng thái |
|---|---|---|
| Focus, cửa và bì | Cửa đang mở từng cho chọn kiện, E trỏ điện thoại từng mở bì 01. Đã sửa, kiểm qua API. Phím I tiếp tục vật đang dở | IMPLEMENTED |
| Phím thật và đổi cửa sổ | Chờ thử giữ W, W+S, Alt+Tab và nhả khi đóng sổ | NOT TESTED |
| Thời gian khung | Từng vượt 16,67 ms khi đo riêng camera, chưa xác lập hết khựng ở thiết bị thật | BUGGED |
| Hồ sơ | Có lựa chọn và thoại, còn thiếu tay riêng, ảnh trẻ riêng, giọng thu | PARTIALLY IMPLEMENTED |
| Bảng, đồ mang theo đầy đủ, báo cáo | Chưa có trong C# | NOT IMPLEMENTED |
| Thang, va chạm ở biệt thự, tải liên cảnh | Chưa có scene để thử | NOT TESTED |

## S00 · Văn phòng · bàn hồ sơ · Office_Dev.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 00.01 · Cài đặt | L00 · START → 00.01 | OpeningUI.DrawControls · Menu | runtime Settings · Desk | Hai thước đổi số, tiếng nút nhẹ | TC-00.01 | PARTIALLY IMPLEMENTED |
| 00.02 · Tải hồ sơ | L00 · START → 00.02 | Office.Continue · Menu | runtime Continue · Desk | Tờ hồ sơ cũ mở, tiếng giấy | TC-00.02 | IMPLEMENTED |
| 00.03 · Trò chơi mới | L00 · START → 00.03 | Office.Menu · Menu | runtime Menu · Desk, Lamp | Hai tập hồ sơ trượt vào vùng sáng, sột soạt | TC-00.03 | PARTIALLY IMPLEMENTED |
| 00.04 · Thẻ điều tra viên | L00 · 00.03 → 00.04 | OpeningUI · Menu | runtime Dossier · Desk + A8-0 | Chân dung, dấu ĐÃ CHỌN và biểu tượng đổi bên, không thoại | TC-00.04 | IMPLEMENTED |
| 00.05 · Dấu nhận | L00 · 00.04 → 00.05 | Office.Begin · Menu | runtime Stamp · Desk | Dấu đỏ hạ xuống, tiếng dập giấy L00 | TC-00.05 | IMPLEMENTED |

## S01 · Sân dưới trăng · 1980 · Office_Dev.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 01.01 · Ký ức | L01 · 00.05 → 01.01 | Office.Play · Phụ đề | runtime Memory · A0-7, A11-0 | L01 memory0, bóng hai người, gió khẽ | TC-01.01 | PARTIALLY IMPLEMENTED |
| 01.02 · Ký ức | L01 · 01.01 → 01.02 | Office.Play · Phụ đề | runtime Memory · A0-7, A11-0 | memory1–5, cha đáp “Thì con cũng không được ngoại lệ.” Gió tắt | TC-01.02 | IMPLEMENTED |

## S02 · Phòng trực · 12/11, 22:30–22:40 · Office_Dev.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 02.01 · Nhịp gõ cửa | L02 · 01.02 → 02.01 | Office.Knocks · Nhắc E | runtime Knock · Door | Cửa vẫn đóng, tiếng gõ 3 + 1 | TC-02.01 | IMPLEMENTED |
| 02.02 · Ảnh gia đình | L02 · 02.01 → 02.02 | Walker.Focus + Office.Act · Nhắc E | runtime Photo · Photo | Ảnh nâng vào khung soi, giấy sột soạt | TC-02.02 | PARTIALLY IMPLEMENTED |
| 02.03 · Đài | L02 · 02.01 → 02.03 | Walker.Focus + Office.Act · Nhắc E | runtime Radio · Radio | L02 bản tin mưa bến phà, chữ trên màn hình | TC-02.03 | PARTIALLY IMPLEMENTED |
| 02.04 · Cửa phòng trực | L02 · 02.01 → 02.04 | Walker.Focus + Office.Act · Nhắc E | runtime Door · Door | Cửa xoay 90°, tiếng bản lề. Hành lang trống | TC-02.04 | IMPLEMENTED |
| 02.05 · Kiện giao đêm | L02 · 02.04 → 02.05 | Walker.Focus + Office.Act · Nhắc E | runtime Parcel · Parcel | Thùng buộc dây vào khung trái, tiếng giấy | TC-02.05 | IMPLEMENTED |
| 02.06 · Kiện giao đêm | L02 · 02.05 → 02.06 | Office.View · Vật và bản chữ | runtime Parcel · Parcel | Mặt sau quay ra, hiện 22:30, không thoại | TC-02.06 | IMPLEMENTED |
| 02.07 · Kiện giao đêm | L02 · 02.05 → 001 | Office.View · Vật và bản chữ | runtime Parcel · Parcel | Kiện biến khỏi nền, bì mở hiện lên, giấy lật | TC-02.07 | IMPLEMENTED |
| 02.08 · Bì 01 | L02 · 02.07 → 02.08 | Office.View · Vật và bản chữ | runtime Letter · LetterOpen | Ảnh thay bì, tiếng giấy. Bì 02–10 vẫn niêm | TC-02.08 | IMPLEMENTED |
| 02.09 · Ảnh Viễn | L02 · 02.08 → 003 | Office.View · Vật và bản chữ | runtime Victim · Victim | Ảnh được cất, nhãn băng hiện lên, tiếng giấy | TC-02.09 | IMPLEMENTED |
| 02.10 · Cuộn băng | L02 · 02.09 → 002 | Office.View · Vật và bản chữ | runtime Cassette · Cassette | Cuộn băng xoay về nhãn, tiếng cất vật | TC-02.10 | IMPLEMENTED |
| 02.11 · Máy phát | L02 · 02.10 → 02.11 | Walker.Focus + Office.Act · Nhắc E | runtime Tape · Tape | Bắt đầu phát băng, tiếng cơ và phụ đề tape6 | TC-02.11 | PARTIALLY IMPLEMENTED |
| 02.12 · Máy phát | L02 · 02.11 → 02.12 | Office.Advance · Phụ đề | runtime Tape · Tape | L02 “Ông ấy đã không đến.” Băng dừng, điện thoại reo | TC-02.12 | IMPLEMENTED |
| 02.13 · Điện thoại trực | L02 · 02.12 → 02.13 | Walker.Focus + Office.Act · Nhắc E | runtime Phone · Phone | Chuông ngừng, Khiêm gọi đúng tên qua call19 | TC-02.13 | PARTIALLY IMPLEMENTED |
| 02.14 · Điện thoại trực | L02 · 02.13 → 02.14 | Office.Advance · Phụ đề | runtime Phone · Phone | call20–22, lời nhắc trùng ngày và địa chỉ | TC-02.14 | PARTIALLY IMPLEMENTED |
| 02.15 · Điện thoại trực | L02 · 02.14 → 004 | Office.Advance · Phụ đề | runtime Phone · Phone | call23–24, ngắt tiếng, tựa chương hiện | TC-02.15 | IMPLEMENTED |
| 02.16 · Sổ điều tra | L02 · 02.15 → 02.16 | OpeningUI.DrawJournal · Danh sách sổ | runtime Journal · A8-1 | Bốn dòng chứng cứ, âm giấy. Nút nghe lại trên băng | TC-02.16 | IMPLEMENTED |
| 02.17 · Điểm đến | L02 · 02.15 → 02.17 | LocationTravel · Menu | PF_Travel · A2-1 | Địa chỉ trên phiếu sáng lên, mưa lớn dần | TC-02.17 | NOT IMPLEMENTED |

## S03 · Đường Hòa Bình · 23 giờ, 12/11 · HB_Street.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 03.01 · Sổ cổng | L03 · 02.17 → 03.01 | WorldInteraction · Nhắc E | PF_Gate · EV012 | Bản trích dừng ở 19:00, mưa gõ mái | TC-03.01 | NOT IMPLEMENTED |
| 03.02 · Sổ cổng | L03 · 03.01 → 03.02 | WorldInteraction · Vật và bản chữ | PF_Gate · EV012 | Ba dòng cùng tên sáng lần lượt, tiếng giấy lật | TC-03.02 | NOT IMPLEMENTED |
| 03.03 · Người gác | L03 · 03.02 → 012 | InterviewSession · Thoại và nguồn | PF_Guard · người gác | Ông chỉ từng dòng, chìa khóa khẽ chạm | TC-03.03 | NOT IMPLEMENTED |
| 03.04 · Phiếu sách | L03 · 03.03 → BOOK | WorldInteraction · Nhắc E | PF_Delivery · phiếu sách | Tên Mai và chữ ký Viễn, giấy sột soạt | TC-03.04 | NOT IMPLEMENTED |
| 03.05 · Lý Thu Cúc | L03 · 012 → 014 | InterviewSession · Thoại và nguồn | PF_Cuc · A0-10 | L03 Cúc chỉ cửa sổ. Chỉ nghe chữ tiền | TC-03.05 | NOT IMPLEMENTED |
| 03.06 · Ô nhìn nhà bên | L03 · 014 → SIGHT | WorldInteraction · Nhắc E | PF_Window · A2-3 | Khung cửa che thư phòng, tiếng mưa ngắt quãng | TC-03.06 | NOT IMPLEMENTED |

## S04 · Tầng trên · thư phòng đêm 12/11 · Tham_House.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 04.01 · Cửa thư phòng | L04 · 012 → 04.01 | DoorController · Nhắc E | PF_StudyDoor · A2-2, EV007 | Chìa ở ngoài, Nghi hỏi ai thấy cửa đóng, L04 | TC-04.01 | NOT IMPLEMENTED |
| 04.02 · Nghi ở hiện trường | L04 · 04.01 → 04.02 | InterviewSession · Thoại và nguồn | PF_Nghi · A0-9 | Nghi chỉ ghi nhận lúc phát hiện, tiếng lật sổ | TC-04.02 | NOT IMPLEMENTED |
| 04.03 · Biên bản chốt | L04 · 04.02 → 007 | EvidenceReader · Vật và bản chữ | PF_Latch · EV007 | Lẫy khép kêu tách. Không đóng lối thật | TC-04.03 | NOT IMPLEMENTED |
| 04.04 · Tờ 1/2 | L04 · 04.03 → 04.04 | WorldInteraction · Nhắc E | PF_Page · EV005 | Ánh đèn qua vết gấp, giấy mở | TC-04.04 | NOT IMPLEMENTED |
| 04.05 · Tờ 1/2 | L04 · 04.04 → 005 | WorldInteraction · Vật và bản chữ | PF_Page · EV005 | Ba dấu ghim, tiếng bút chì | TC-04.05 | NOT IMPLEMENTED |
| 04.06 · Đồng hồ thư phòng | L04 · 04.05 → 006 | WorldInteraction · Vật và bản chữ | PF_Clock · EV006 | Kim 20:47, phiếu ghi chạy thất thường, không có tiếng máy | TC-04.06 | NOT IMPLEMENTED |
| 04.07 · Ảnh cốc và khay | L04 · 04.05 → CUP | WorldInteraction · Nhắc E | PF_Cup · cốc và khay | Ba nhãn hiện tách biệt, tiếng máy ảnh | TC-04.07 | NOT IMPLEMENTED |

## S05 · Phòng khách tầng trệt · 13/11 · Tham_House.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 05.01 · Đỗ Tĩnh Lan | L05 · 012 → 05.01 | InterviewSession · Thoại và nguồn | PF_Wife · A0-3 | L05 bà chỉ khay, tách chạm đĩa | TC-05.01 | NOT IMPLEMENTED |
| 05.02 · Thư đe dọa | L05 · 05.01 → 011 | EvidenceReader · Vật và bản chữ | PF_Threat · EV011 | Mép thư sờn, tiếng giấy | TC-05.02 | NOT IMPLEMENTED |
| 05.03 · Đỗ Tĩnh Lan | L05 · 05.01 → 05.03 | InterviewSession · Thoại và nguồn | PF_Wife · A0-3 | Bà đưa sổ, nhắc cô y tá | TC-05.03 | NOT IMPLEMENTED |
| 05.04 · Hồ sơ y tá | L05 · 05.03 → 025-A | EvidenceReader · Vật và bản chữ | PF_Nurse · EV025-A | Các mốc nối trên dải giờ, bút gạch | TC-05.04 | NOT IMPLEMENTED |

## S06 · Phòng Văn và két gia đình · 13/11 · Tham_House.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 06.01 · Thẩm Thiệu Văn | L06 · 012 → 06.01 | InterviewSession · Thoại và nguồn | PF_Son · A0-2 | L06 Văn chỉ ngăn kéo, cựa ghế | TC-06.01 | NOT IMPLEMENTED |
| 06.02 · Ngăn bàn Văn | L06 · 06.01 → 06.02 | DoorController · Nhắc E | PF_Drawer · A3-0 | Ngăn trượt, gỗ kêu | TC-06.02 | NOT IMPLEMENTED |
| 06.03 · Giấy nợ | L06 · 06.02 → 010 | EvidenceReader · Vật và bản chữ | PF_Debt · EV010 | Hai ngày 13/11 cạnh nhau, giấy lật | TC-06.03 | NOT IMPLEMENTED |
| 06.04 · Két gia đình | L06 · 06.03 → 06.04 | DoorController · Nhắc E | PF_Safe · két gia đình | Cánh két mở, tiếng tay nắm | TC-06.04 | NOT IMPLEMENTED |
| 06.05 · Di chúc | L06 · 06.04 → 009 | EvidenceReader · Vật và bản chữ | PF_Will · EV009 | Gạch dưới phần của Văn, bút chì | TC-06.05 | NOT IMPLEMENTED |
| 06.06 · Thẩm Thiệu Văn | L06 · 06.05 → 06.06 | InterviewSession · Thoại và nguồn | PF_Son · A0-2 | L06 Văn đưa vé, tiếng xé cuống cũ | TC-06.06 | NOT IMPLEMENTED |
| 06.07 · Vé và sổ trạm | L06 · 06.06 → 025-B | EvidenceReader · Vật và bản chữ | PF_Bus · EV025-B | Vé đặt giữa hai dòng trạm, tiếng đóng dấu | TC-06.07 | NOT IMPLEMENTED |

## S07 · Bếp và sân cân · 13/11 · Tham_House.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 07.01 · Phan Trọng Nghĩa | L07 · 012 → 07.01 | InterviewSession · Thoại và nguồn | PF_Keeper · A0-1 | L07 “Đầu tối ông chủ ở một mình.” Tiếng cân dừng | TC-07.01 | NOT IMPLEMENTED |
| 07.02 · Phan Trọng Nghĩa | L07 · 07.01 → 015 | InterviewSession · Thoại và nguồn | PF_Keeper · A0-1 | Nghĩa nhận đã gặp Nhược Lan, chỉ hướng tủ | TC-07.02 | NOT IMPLEMENTED |
| 07.03 · Biên nhận gạo | L07 · 07.02 → 025-C | EvidenceReader · Vật và bản chữ | PF_Rice · EV025-C | Các hàng 19:40–20:00, giấy cân sột soạt | TC-07.03 | NOT IMPLEMENTED |

## S08 · Phòng hỏi · hai lượt riêng ngày 13/11 · Interview.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 08.01 · Từ Nhược Lan | L08 · 012 → 08.01 | InterviewSession · Thoại và nguồn | PF_Secretary · A0-4 | L08 bà nói về lúc 18:50, phủ nhận cả hai việc, tiếng bút | TC-08.01 | NOT IMPLEMENTED |
| 08.02 · Bản khai ký | L08 · 08.01 → 021 | EvidenceReader · Thoại và nguồn | PF_Statement · EV021 | Bà giữ lời, hai dòng cổng hiện riêng | TC-08.02 | NOT IMPLEMENTED |
| 08.03 · Người giao sách | L09 · 012 BOOK → 08.03 | InterviewSession · Thoại và nguồn | PF_Mai · A0-12 | L09 Mai nhận cả hai người, chỉ thấy nhãn rách | TC-08.03 | NOT IMPLEMENTED |
| 08.04 · Người giao sách | L09 · 08.03 → 024-C | InterviewSession · Thoại và nguồn | PF_Mai · A0-12 | Mai nhắc phòng khám, trao lọ và dùng ngay với cốc xanh, tiếng lật phiếu | TC-08.04 | NOT IMPLEMENTED |

## S09 · Bưu điện · 13/11 · PostOffice.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 09.01 · Quầy nối máy | L10 · 012 → 09.01 | WorldInteraction · Nhắc E | PF_Switch · A2-4 | Phiếu chỉ có tuyến và giờ, chuông quầy | TC-09.01 | NOT IMPLEMENTED |
| 09.02 · Phiếu trực | L10 · 09.01 → 09.02 | EvidenceReader · Vật và bản chữ | PF_Calls · EV016 | Hai thẻ người gọi tách khỏi phiếu gộp, bút gạch | TC-09.02 | NOT IMPLEMENTED |
| 09.03 · Lê Bảo | L10 · 09.02 → 016 | InterviewSession · Thoại và nguồn | PF_Bao · A0-13 | L10 Bảo chỉ 20:03 và 21:06, tiếng chuông dứt | TC-09.03 | NOT IMPLEMENTED |
| 09.04 · Sổ bàn giao ca | L10 · 09.03 BOOK → 024-D | EvidenceReader · Vật và bản chữ | PF_BaoLog · EV024-D | Hai mốc trên nền giấy, tiếng kẹp | TC-09.04 | NOT IMPLEMENTED |
| 09.05 · Phiếu chuyển kiện | L10 · 016 001 002 → 027 | EvidenceReader · Vật và bản chữ | PF_Courier · EV027 | Dòng hẹn vắng và hai dấu giao, tiếng lật | TC-09.05 | NOT IMPLEMENTED |

## S11 · Kho trên tầng và bản sao tòa · 13/11 · Tham_House.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 11.01 · Tủ bản than | L12 · 012 → 11.01 | DoorController · Nhắc E | PF_Archive · A3-1 | Cánh tủ mở, dây buộc tuột | TC-11.01 | NOT IMPLEMENTED |
| 11.02 · Hai trang than | L12 · 11.01 → 11.02 | EvidenceReader · Vật và bản chữ | PF_Carbon · EV008 | Dòng tiếp nói sẽ công khai tài liệu, tiếng giấy than | TC-11.02 | NOT IMPLEMENTED |
| 11.03 · Bìa có lời dặn | L12 · 11.02 → 008 | EvidenceReader · Vật và bản chữ | PF_Cover · EV008 | Bìa lật, bút gạch | TC-11.03 | NOT IMPLEMENTED |
| 11.04 · Ảnh cơ quan | L12 · 11.03 → 013 | EvidenceReader · Vật và bản chữ | PF_StaffPhoto · EV013 | Hai tên thuộc cùng cơ quan, giấy ảnh lật | TC-11.04 | NOT IMPLEMENTED |
| 11.05 · Vương Chính Nghiêm | L12 · 11.03 → 11.05 | InterviewSession · Thoại và nguồn | PF_Chief · A0-11 | L12 ông chỉ cuối tập, tiếng bìa cứng | TC-11.05 | NOT IMPLEMENTED |
| 11.06 · VA-1980-09 | L12 · 11.05 → 018 | EvidenceReader · Vật và bản chữ | PF_CaseFile · EV018 | Chữ ký hiện ở trang chuyển, âm nền hạ | TC-11.06 | NOT IMPLEMENTED |
| 11.07 · Chín chữ ký | L12 · 11.06 → 019 | EvidenceReader · Vật và bản chữ | PF_Nine · EV019 | Chín dòng được người chơi đánh dấu, giấy lật | TC-11.07 | NOT IMPLEMENTED |
| 11.08 · Thư chưa gửi | L12 · 11.07 → 020 | EvidenceReader · Vật và bản chữ | PF_Unsent · EV020 | Phong thư chưa gửi, tiếng giấy | TC-11.08 | NOT IMPLEMENTED |
| 11.09 · Mục lục | L12 · 11.08 → 11.09 | EvidenceReader · Vật và bản chữ | PF_Index · EV022 | Khoảng trống giữa hai số, tiếng thước | TC-11.09 | NOT IMPLEMENTED |
| 11.10 · Biên nhận tại bến | L12 · 11.09 → 11.10 | EvidenceReader · Vật và bản chữ | PF_Receipt · EV022 | Hai vị trí khác nhau tại cùng mốc, giấy kéo | TC-11.10 | NOT IMPLEMENTED |
| 11.11 · Phiếu sửa | L12 · 11.10 → 022 | EvidenceReader · Vật và bản chữ | PF_Revision · EV022 | Hai chữ ký song song, tiếng bút | TC-11.11 | NOT IMPLEMENTED |

## S10 · Pháp y · hồ sơ ngày 15/11 · Forensic.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 10.01 · Nghi tại pháp y | L11 · 012 → 017 | InterviewSession · Thoại và nguồn | PF_Examiner · A0-9 | L11 Nghi nói K gây tử vong, lật biên bản | TC-10.01 | NOT IMPLEMENTED |
| 10.02 · Giám định giấy | L11 · 005 008 012 021 → 023 | EvidenceReader · Vật và bản chữ | PF_PaperLab · EV023 | Hai mép trùng, tiếng giấy chạm | TC-10.02 | NOT IMPLEMENTED |
| 10.03 · Cặp vật chứng | L11 · 012 021 → 024-A | EvidenceReader · Vật và bản chữ | PF_Bag · EV024-A | Hai nửa nhãn khớp, âm khóa hộp | TC-10.03 | NOT IMPLEMENTED |
| 10.04 · Sổ nhà thuốc | L11 · 10.03 → 10.04 | EvidenceReader · Vật và bản chữ | PF_Pharmacy · EV024-B | Mở dòng ký nhận Nhược Lan, giấy sổ | TC-10.04 | NOT IMPLEMENTED |
| 10.05 · Cảnh báo đã ký | L11 · 10.04 → 024-B | EvidenceReader · Vật và bản chữ | PF_Clinic · EV024-B | Hai giấy cạnh nhau, tiếng kẹp | TC-10.05 | NOT IMPLEMENTED |
| 10.06 · Bảng mã | L11 · 017 024-A CUP → 10.06 | EvidenceReader · Vật và bản chữ | PF_Lab · EV024-E | Ba dòng mang dấu K, âm bút | TC-10.06 | NOT IMPLEMENTED |
| 10.07 · Mẫu đối chứng | L11 · 10.06 → 024-E | EvidenceReader · Vật và bản chữ | PF_Controls · EV024-E | Bảng mở cột đối chứng, tiếng lật | TC-10.07 | NOT IMPLEMENTED |

## S10B · Bảng tại đội · trước đối chất · Office_Dev.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 10B.01 · Dòng thời gian | trục giờ · 012 004 012 016 017 024-D → TIME | TimelineBoard · Thẻ và phản hồi | PF_Time · A8-2 | Hai hàng sự kiện và ghi chép, tiếng ghim | TC-10B.01 | NOT IMPLEMENTED |
| 10B.02 · Người gọi | P01 · 004 016 020 → D01 | DeductionBoard · Thẻ và phản hồi | PF_CallBoard · A8-2 | Hai ô chủ thể, tiếng ghim | TC-10B.02 | NOT IMPLEMENTED |
| 10B.03 · Thư và cửa | P02 · 005 007 008 017 023 → D02 | DeductionBoard · Thẻ và phản hồi | PF_RoomBoard · A8-2 | Bản than phủ trang một, chốt khẽ kêu | TC-10B.03 | NOT IMPLEMENTED |
| 10B.04 · Hồ sơ cũ | P03 · 008 018 019 022 → D03 | DeductionBoard · Thẻ và phản hồi | PF_History · A8-2 | Trang bị thiếu trở về đúng dòng, tiếng giấy | TC-10B.04 | NOT IMPLEMENTED |
| 10B.05 · Hồ sơ cũ | P03 · 008 022 018 → D07 | DeductionBoard · Thẻ và phản hồi | PF_History · A8-2 | Hai vùng chữ ký tách riêng, tiếng ghim | TC-10B.05 | NOT IMPLEMENTED |
| 10B.06 · Lượt khách | P04 · 012 021 024-D → D04 | DeductionBoard · Thẻ và phản hồi | PF_Visits · A8-2 | Ba lượt vào trên trục, tiếng bút | TC-10B.06 | NOT IMPLEMENTED |
| 10B.07 · Lượt khách | P04 · 012 015 008 → D05 | DeductionBoard · Thẻ và phản hồi | PF_Visits · A8-2 | Hai lời cùng được giữ, kẹp giấy | TC-10B.07 | NOT IMPLEMENTED |
| 10B.08 · Đối chứng | P05 · 009 010 025-B → D06 | DeductionBoard · Thẻ và phản hồi | PF_Alibi · A8-2 | Vé nằm giữa hai dấu trạm, tiếng ghim | TC-10B.08 | NOT IMPLEMENTED |
| 10B.09 · Đối chứng | P05 · D06 025-A 025-B 025-C 024-C BOOK → P05 | DeductionBoard · Thẻ và phản hồi | PF_Alibi · A8-2 | Ba dải giao đường dọc, tiếng ghim | TC-10B.09 | NOT IMPLEMENTED |
| 10B.10 · Nhánh vật | P06 · 017 024-A 024-B 024-E → P06 | DeductionBoard · Thẻ và phản hồi | PF_Samples · A8-2 | Hai nhánh riêng, tiếng nối thẻ | TC-10B.10 | NOT IMPLEMENTED |
| 10B.11 · Tin đồn | P08 · 014 SIGHT 009 010 → P08 | DeductionBoard · Thẻ và phản hồi | PF_Rumor · A8-2 | Thẻ tin đồn giữ màu riêng, tiếng giấy | TC-10B.11 | NOT IMPLEMENTED |
| 10B.12 · Nguồn kiện | sổ hẹn · 001 002 027 → D09 | DeductionBoard · Thẻ và phản hồi | PF_Sender · A8-2 | Ba thẻ giấy cạnh băng, tiếng tua | TC-10B.12 | NOT IMPLEMENTED |
| 10B.13 · Vai trò cha | chữ ký · 018 020 → D10 | DeductionBoard · Thẻ và phản hồi | PF_Father · A8-2 | Hai mép giấy thẳng hàng, tiếng bút | TC-10B.13 | NOT IMPLEMENTED |
| 10B.14 · Trách nhiệm | P07 · D01 D02 D03 D04 D05 D06 D07 TIME P05 P06 024-A 024-C 024-D → LINK | DeductionBoard · Thẻ và phản hồi | PF_Chain · A8-2 | Đặt người, vật, người nhận vào ba ô, tiếng ghim | TC-10B.14 | NOT IMPLEMENTED |
| 10B.15 · Trách nhiệm | P07 · 10B.14 017 023 024-A 024-B 024-C 024-D 024-E 025-A 025-B 025-C → D08 | DeductionBoard · Thẻ và phản hồi | PF_Chain · A8-2 | Bảng giữ toàn bộ liên kết, bút dừng | TC-10B.15 | NOT IMPLEMENTED |

## S12 · Phòng hỏi · 15/11 · Interview.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 12.01 · Phiên đối chất | L13 · D08 → 12.01 | InterviewSession · Thoại và nguồn | PF_Confront · A0-4 | L13 Nhược Lan im lặng hoặc từ chối, giấy đặt xuống | TC-12.01 | NOT IMPLEMENTED |
| 12.02 · Phiên đối chất | L13 · 12.01 → HEARD | InterviewSession · Thoại và nguồn | PF_Confront · A0-4 | Biên bản đóng, tiếng bút | TC-12.02 | NOT IMPLEMENTED |

## S13 · Bàn báo cáo của đội · tối 15/11 · Office_Dev.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 13.01 · Báo cáo | L14 · HEARD D08 → 13.01 | CaseReport · Báo cáo | PF_Report · A8-4 | Trang nháp hiện các ô nguồn, máy chữ gõ | TC-13.01 | NOT IMPLEMENTED |
| 13.02 · Khiêm | L14 · 13.01 → 13.02 | InterviewSession · Thoại và nguồn | PF_Partner · A0-8 | L14 Khiêm hỏi phần về cha, tiếng máy dừng | TC-13.02 | NOT IMPLEMENTED |
| 13.03 · Báo cáo | L14 · 13.02 D01 D02 D03 D04 D05 D06 D07 D08 HEARD → FILED | CaseReport · Báo cáo | PF_Report · A8-4 | Dấu nhận hồ sơ, giấy rút khỏi máy | TC-13.03 | NOT IMPLEMENTED |

## S14 · Văn phòng · tối 15/11 · Office_Dev.unity

| Bước · yêu cầu | Dữ liệu → kết quả | C# · UI | Prefab · nguồn | Hoạt ảnh và âm | Ca thử | Trạng thái |
|---|---|---|---|---|---|---|
| 14.01 · Bì 02 | L15 · FILED → 14.01 | WorldInteraction · Nhắc E | PF_Second · bao 02 | Giấy tách, ảnh trượt ra, tiếng giấy | TC-14.01 | NOT IMPLEMENTED |
| 14.02 · Ảnh nhóm | L15 · 14.01 → 14.02 | EvidenceReader · Vật và bản chữ | PF_Group · EV026 | Mỗi dấu có thể gỡ, bút chạm giấy | TC-14.02 | NOT IMPLEMENTED |
| 14.03 · Ảnh nhóm | L15 · 14.02 → 14.03 | EvidenceReader · Vật và bản chữ | PF_Group · EV026 | Ảnh lật, điện thoại reo | TC-14.03 | NOT IMPLEMENTED |
| 14.04 · Điện thoại cuối | L15 · 14.03 → 14.04 | EndingCall · Thoại | PF_FinalCall · Phone | L15 “Cháu nhìn thấy bao nhiêu người?” Chuông tắt | TC-14.04 | NOT IMPLEMENTED |
| 14.05 · Điện thoại cuối | L15 · 14.04 → 14.05 | EndingCall · Thoại | PF_FinalCall · Phone | L15 giọng nữ nhắc cha, đường dây ngắt | TC-14.05 | NOT IMPLEMENTED |
| 14.06 · Bóng trong kính | L15 · 14.05 → 14.06 | EvidenceReader · Vật và bản chữ | PF_Reflection · EV026 | Vùng kính rõ dần, tiếng giấy | TC-14.06 | NOT IMPLEMENTED |
| 14.07 · Bao ảnh | L15 · 14.06 → 026 | EvidenceReader · Vật và bản chữ | PF_Sleeve · EV026 | Hai dòng mực nổi trong khung đọc, rè nhẹ | TC-14.07 | NOT IMPLEMENTED |
| 14.08 · Vị trí máy | L15 · 14.07 026 → D11 | DeductionBoard · Thẻ và phản hồi | PF_PhotoBoard · A8-2 | Câu hỏi “AI LÀ NGƯỜI ĐỨNG SAU MÁY ẢNH?” hiện, một nốt trầm | TC-14.08 | NOT IMPLEMENTED |
