# Chương 01 • Không gian và đường đi

Office_Dev là scene chơi duy nhất đang có. S00–S14 là cảnh kể chuyện, không đòi 15 scene Unity. Kích thước văn phòng lấy từ Interior.cs và Office.cs. Các kích thước còn lại là đề xuất theo mét, sơ đồ thể hiện kết nối, không theo tỷ lệ. Chưa dựng hoặc nghiệm thu các mặt bằng mới.

## S02 · Phòng trực, cũng dùng cho S00, bảng, S13 và S14

```text
                 +Z 5 m
┌─────────────────────────────────┐
│ Hành lang    Kiện (0,3.7)       │
├────── Lịch ─── Cửa ─ Đồng hồ ───┤ z=3
│                         Móc áo  │
│                    →      Đài   │
│        Điểm vào ↑ (0,0)  Máy chữ│
│ Tủ       lối quay về bàn        │
│ Tủ                     Ghế khách│
│ Tủ    Điện thoại  Máy  Ảnh Đèn  │ z=−2.7
│ Tủ         Ghế trực             │
│   Giá      Cửa kính mưa    Giá  │
└─────────────────────────────────┘
                 −Z 5 m
```

Phòng rộng 8, dài 10 kể cả hành lang, cao tới trần khoảng 3,5. X tăng sang phải trên bản vẽ. Người đứng từ cửa nhìn về bàn sẽ thấy điện thoại bên phải. Lối cửa 1,6 × 2,3. Giữ trống trục x=0 từ z=−1,2 tới 2,3. Không đặt vật dưới chân ở điểm xuất phát. Khi xuống hành lang người chơi tự lùi để nhìn kiện. Không ép quay về bàn.

- Bắt buộc đi cửa → kiện 001 → bì và ảnh 003 → băng 002 → máy → điện thoại 004. Một mình trong cảnh. Đài, hình cha, sổ, lịch và máy chữ là nhánh đọc thêm. Quay lại cuối vụ chỉ kích hoạt bì 02 và cuộc gọi cuối sau nộp. Tựa hiện tại chưa mở hành trình.
- Đèn ấm từ bên ảnh, kính xanh từ sau bàn, giảm chói trên giấy. Khay giấy và ghế tạo dấu đang trực. Sàn liên tục, va chạm theo khối đồ, không dùng collider vệt mưa. Vật liệu dùng chung, kiểm hai góc cửa và bàn theo báo cáo M03.1. Không bật camera soi khi đi.
- S00 phủ hai hồ sơ trên cảnh bàn. S01 là khung sân dưới trăng riêng, cha bên cạnh trẻ, tiền cảnh ảnh gia đình, gió từ trái và ánh trăng viền vai. Không có lối đi hay va chạm, không cấp vật. Có thể dùng tranh lớp trên cùng scene, chỉ giữ tranh biến thể đã chọn. Hết lời cha trả về điểm vào S02.
- Bảng 10B và báo cáo S13 dùng mặt bàn 3 × 1,08 và UI toàn màn hình. Khiêm ở ghế khách sau đối chất. Chủ động chọn báo cáo, giữ chân khi xem. Tắt lớp soi khi đổi hồ sơ.

## S03 · Phố Hòa Bình và nhà bên

```text
[Phòng khách Cúc]─[Cửa sổ] ··· chỉ thấy [Cổng]──[Mái gác]──[Sảnh]
       │                                    │
[Hiên nhà bên]───────── Vỉa hè ────────[Xe đội]
```

- HB_Street giới hạn đoạn phố 24 × 12, đường 6, vỉa hè 2, mái gác 2 × 2,4. Xuất phát cạnh xe, Khiêm chờ dưới đèn, gác cổng phía trong quầy. Đi tới 012 ở quầy, xác nhận lượt khách rồi đi qua cửa lấy BOOK ở sảnh. Trước đó chỉ được xem trích lục và nói chuyện. Đường ướt phản sáng vàng, hiên xanh mờ. Biển tên phố, cuốn sổ nhòe mưa và áo trực thay cho giải thích.
- Nhà Cúc 4 × 5, ghế sát vách, cửa sổ hướng chéo ra cổng, Cúc đứng lệch kính. Đi cửa bên hông, hỏi 014, tự đứng sát ô kính lấy SIGHT rồi về. Không cần vào để kết án. Bật sáng ấm bên rèm. Bắt buộc vách và cột che toàn bộ bàn thư phòng, thử cả hai đầu cửa sổ.
- Dùng khối chắn thấp cho xe, vách đặc, không cho mép vỉa hè đẩy nhân vật. Lối sang nhà bên rộng 1,4. Phố xa là mặt dựng, mưa trong vùng nhìn, không phản xạ thời gian thực toàn phố. Nhà bên có thể ẩn khi ở biệt thự.

## S04–07 và S11 · Nhà họ Thẩm

```text
Tầng trệt · mặt phố phía dưới
[Sân cân]──[Bếp]──[Phòng ăn]──[Phòng khách]
              │        │              │
[Phòng Nghĩa]─┴─[Hành lang]───────[Sảnh + BOOK]──[Phòng khách ngủ]
[Kho đồ]───────────────┴──[Thang ↑]   │
                                    [Cổng]
Tầng trên
[Phòng chính + két]──[Hành lang]──[Phòng Văn]
                          │
[Kho hồ sơ]─────────[Chiếu nghỉ]──[Thư phòng]
                          ↓
```

Nhà khoảng 16 × 12 mỗi tầng, cao thông thủy 3,1. Hành lang 1,6, cửa ≥1,0, thang 1,35 có chiếu nghỉ và lan can. Hiện Walker chỉ đi sàn bằng. Trước khi mở tầng phải thử trọng lực khi đi xuống, giới hạn dốc và va chạm thang bằng ramp liên tục. Không tự đặt người lên tầng hai. Kho đồ dưới nhà khác kho hồ sơ trên lầu.

| Vùng và kích thước | Điểm đứng, đích và người | Ánh sáng, dấu sinh hoạt | Giới hạn, va chạm và chi phí |
|---|---|---|---|
| Sảnh 4 × 4 | Phiếu sách trên bàn hông, chiếu nghỉ nằm bên trái khi vào | Đèn trần vàng, ô ướt và phiếu nhận | BOOK mở Mai và đối chiếu sổ Bảo. Không chặn thang. Tắt nội thất xa khi khuất |
| Thư phòng 5 × 4,5 | Nghi né cửa. 007 ở ngưỡng, 005 giữa bàn, CUP bên phải, 006 tùy chọn ở kệ | Đèn chiếu xiên lộ số trang và góc rách. Giữ vị trí cốc, khay tách nhau | Cửa minh họa không đóng lối. Collider riêng theo vùng, không cho đồng hồ che trang. Chỉ phóng ảnh khi chọn |
| Phòng khách 5 × 4 | Tĩnh Lan cạnh ghế, sổ y tá ở bàn trà 025-A, thư 011 do bà đưa | Rèm sáng mờ, trà nguội, khăn gấp | Giữ lối 1,2 vòng ghế, không cần thư để hỏi sổ. Dùng ánh sáng tĩnh |
| Phòng Văn 4 × 4 | Văn cạnh giường, bàn có 010, vé và lời phụ xe mở 025-B | Ánh sáng bên bàn, áo sờn và giấy nợ | Hộc mở không đẩy người. Vé chưa đủ để đối chứng. Dùng chung tủ |
| Phòng chính 4 × 4 | Kiểm tra 009 và bản công chứng trong két có phép | Đèn cạnh tủ, ảnh cũ úp mặt | Két chỉ mở khay tài liệu. Không có khóa số. Không tải phòng kế khi soi |
| Bếp 4 × 3 và sân 4 × 3 | Nghĩa cạnh bàn bếp, đưa 012 để có 015. Sổ cân 025-C cạnh cửa sau | Bếp nguội, ánh sáng trời và bao gạo hai hãng giao khác nhau với sách | Không chắn lối ra sân. Cân không mô phỏng vật lý. Thấy giấy dưới mái |
| Kho hồ sơ 4 × 3,5 | 008 để sát cửa tủ. 013 tùy chọn ngăn trên. Nghiêm đưa bản tòa tại bàn dưới cửa sổ, xem 018–020, 022 | Bụi trong tia sáng, dây buộc và bìa giấy than | Mở sau 012 dù chưa gặp Nghĩa. Nội dung trong khay, chỉ một ngăn mở. Tránh ánh sáng làm mất nét chữ |
| Phòng ăn 4 × 3, phòng khách ngủ 3 × 3, phòng Nghĩa 3 × 3, kho đồ 2 × 2 | Đi ngang phòng ăn đến bếp. Các phòng phụ không chứa nguồn bắt buộc | Ghế xô, khăn gấp, tạp dề và thùng gỗ | Cửa không dùng không hiện E. Lối chính luôn thông. Ưu tiên mặt dựng kín, không chi tiết phòng xa |

## Cơ quan điều tra và hồ sơ ngoài nhà

| Không gian | Tuyến và điểm tương tác | Ánh sáng và thông tin | Giới hạn, va chạm, hiệu năng |
|---|---|---|---|
| Interview 4 × 5, S08 và S12 | Vào từ cuối bàn 1,6 × 0,8. Chọn Nhược Lan lấy 021, đổi phiên gặp Mai sau BOOK lấy 024-C. S12 gặp Nhược Lan sau D08 | Quạt chậm, ghế đối diện, đèn rọi biên bản, tiếng im sau câu hỏi | Một người được hỏi mỗi lượt. Không cho Mai xem sổ Bảo trước lời khai. Hai lối quanh bàn ≥1,1. Tái dùng phòng, thay người sau chuyển phiên có xác nhận |
| PostOffice 6 × 4, S09 | Đi từ cửa tới quầy giữa. Sổ đội và phiếu bên trái, Bảo ngồi bên phải với sổ 016 và 024-D. 027 tùy chọn ở khay ngoài | Đèn cao, lịch giấy, bảng ca tách cột nhận và chép | Quầy cao 1,0 không chắn mục tiêu. Không cần vào khu nhân viên. Dùng một giao diện giấy, không dựng tổng đài đầy đủ |
| Forensic 6 × 5, S10 | Nghi ở bàn trung tâm. Trái 017 và 023, giữa biên bản cặp A, phải hồ sơ B và phụ lục E. Chọn bản sao tay để đọc lại | Ánh trắng khuếch tán, mã mẫu rõ, khay đối chứng riêng | Giữ lối chữ U rộng ≥1,2. Không mở mẫu thật. Chỉ tạo bản xem đang chọn, trì hoãn phụ lục thiếu nguồn, không khóa cả phòng |

## Điều kiện duyệt bố cục trước khi sản xuất

Đi hai chiều từ điểm vào đến mọi vật, thử góc nhìn 50°, 60°, 85°, đứng sát mép, ray xuyên tường, đi lùi trên thang và nạp tại ngưỡng. Chừa lối không phải đẩy NPC. Chụp ảnh tại cửa, ghế, bàn và điểm tối nhất. Đo p95, p99 và đỉnh ở cùng độ phân giải khi quay và mở khay lần đầu. Giữ mốc 16,67 ms để điều tra từng đỉnh. Các phép thử căn nhà và cơ quan còn NOT TESTED.
