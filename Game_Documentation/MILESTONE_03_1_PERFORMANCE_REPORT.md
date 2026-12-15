# M03.1 • Thời gian khung hình và giới hạn phép đo

**PARTIAL** • 15/12/2026 • Office_Dev • feature/chapter-01

Phòng trực nhẹ hơn ở hai góc cố định. Khi xoay máy ở 1080p, có lúc chi phí vượt mức 16,67 ms. Chưa xác nhận 60 FPS ổn định khi chơi hoặc loại trừ hiện tượng khựng mà người chơi báo.

## Điều kiện

Windows 11 Home 10.0.26300, AMD Ryzen AI 9 365 10 nhân, RAM khả dụng cho hệ điều hành 27,79 GiB, Radeon 880M tích hợp, driver 32.0.22076.9002. Unity 6000.3.30f1 DX12, Built-in, không đổi mức chất lượng hay cài thêm gói. Số liệu Editor và bản Windows được tách riêng.

## Play Mode trước và sau

Cùng Game View 881 × 436, sảnh nhìn dọc +Z tới cửa hoặc −Z tới bàn, vị trí XZ tại gốc, FOV 60°. Độ cao mắt từ 1,60 lên 1,626 m để tránh đẩy capsule khi chạm sàn. Mỗi góc lấy 600 lần Camera.onPreCull của camera chính bằng Unity ProfilerRecorder và Time.unscaledDeltaTime. Bản gốc a9557e2, dữ liệu đã lưu tại e84fbb7. Mốc Final đo sau khi sửa shader tại a21708f. Lần chỉnh bì và sổ tiếp theo chỉ ảnh hưởng khi mở màn kiểm tra.

Các CSV gốc giữ nguyên. Mẫu đầu trùng lúc khởi động phép đo qua MCP và có nhiều bộ đếm bằng 0. Mỗi lượt có đúng một khung trên 16,67 ms ở mẫu này. Cột đầu ghi riêng chi phí đó. Các cột tiếp dùng 599 khung còn lại, sắp tăng dần, chỉ số bắt đầu từ 0 bằng phần nguyên của N nhân phân vị. Đơn vị ms.

| Góc | Mẫu đầu | p50 | p95 | p99 | Max sau mẫu đầu | >16,67 sau mẫu đầu |
|---|---:|---:|---:|---:|---:|---:|
| [Cửa cũ](M031/BeforeDoor.csv) | 1014,487 | 2,361 | 3,732 | 5,397 | 10,636 | 0 |
| [Cửa mới](M031/FinalDoor.csv) | 1060,925 | 1,931 | 3,173 | 5,370 | 10,553 | 0 |
| [Bàn cũ](M031/BeforeDesk.csv) | 1021,616 | 2,825 | 4,101 | 6,094 | 10,357 | 0 |
| [Bàn mới](M031/FinalDesk.csv) | 996,519 | 2,022 | 3,041 | 5,176 | 8,345 | 0 |

[AfterDoor](M031/AfterDoor.csv) và [AfterDesk](M031/AfterDesk.csv) là hai lượt trung gian trước khi sửa bóng trong bản Windows. Thao tác điều khiển Editor bằng MCP có thể ngắt vòng lặp, vì vậy không dùng những lần gọi rời rạc để ước lượng FPS.

| Số đo Editor | Cửa cũ | Cửa mới | Bàn cũ | Bàn mới |
|---|---:|---:|---:|---:|
| Main Thread p50, ms | 2,343 | 1,921 | 2,803 | 2,014 |
| GPU p50, ms | 1,255 | 1,184 | 1,480 | 1,409 |
| BehaviourUpdate p50, µs | 38,4 | 15,2 | 44,4 | 16,0 |
| Physics.Simulate p95, µs | 219 | 186 | 194 | 186 |
| GC bytes mỗi khung p50 | 12.115 | 10.263 | 11.123 | 10.263 |
| Lệnh vẽ p50 | 310 | 148 | 935 | 350 |
| Batches p50 | 310 | 148 | 934 | 350 |
| SetPass p50 | 304 | 148 | 903 | 342 |
| Tam giác vẽ p50 | 16.296 | 14.232 | 135.756 | 101.590 |
| Bộ nhớ texture toàn phiên, byte p50 | 168.505.068 | 182.594.420 | 168.505.068 | 182.594.420 |

Giảm 52% lệnh vẽ hướng cửa, 63% hướng bàn. Cảnh dùng một sàn, kính mưa có texture, bớt collider trang trí, vật liệu dùng chung và bóng tiếp xúc nhẹ. Texture tăng khoảng 13,44 MiB toàn phiên. Không tách được phần chiếm bởi riêng scene. GI, LOD, occlusion culling và post-processing giữ nguyên. Hai lần đo Final mỗi lần ghi một lượt GC thế hệ 0 và dịch chuyển 0 m. Đây là mẫu đứng yên ngắn. Chưa chứng minh GC là nguồn khựng. Đo riêng 40 lần lưu tệp thử cho trung vị 3,269 ms, p95 khoảng 4,74 ms, tối đa 5,951 ms. Ghi đĩa đồng bộ tại checkpoint vẫn góp vào ngân sách khung hình.

## Windows x64 Development

BuildPipeline.BuildPlayer với duy nhất Assets/_Project/Chapter01/Office_Dev.unity. Kết quả Succeeded, 0 lỗi. Tệp cục bộ Builds/M031/LastWitness.exe, chạy cùng các thư mục đi kèm. Mã đo [OfficeBenchmark.cs](../Unity_Project/Assets/_Project/Chapter01/OfficeBenchmark.cs) chỉ chạy trong Development khi có tham số `-tlwOfficeProfile`, dùng bản lưu QA riêng và thoát sau khi ghi kết quả. Không dùng tham số này khi chơi.

Lượt ẩn ban đầu không vẽ khung nào, trả về 0 draw calls và 0 GPU. Đã loại lượt đó. Phép đo thay thế dựng camera trực tiếp vào RenderTexture 1920 × 1080 và đồng bộ bằng đọc một điểm ảnh. Quay 0,4° mỗi khung, bỏ 120 khung làm nóng rồi lấy đủ 900 khung trong trạng thái walk. [Ảnh camera từ bản chạy](M031/OfficeCamera.png) khớp SHA-256 qua cả ba lượt. Không gồm quá trình hiển thị lên màn hình, tương tác, HUD hay VSync. Đọc đồng bộ làm thay đổi thời gian. Không quy đổi số dưới đây thành FPS thực chơi.

| CSV | p50 ms | p95 ms | p99 ms | Max ms | Trên 16,67 ms |
|---|---:|---:|---:|---:|---:|
| [Sau sửa bóng](M031/Offscreen-1920x1080.csv) | 5,419 | 7,812 | 11,002 | 79,067 | 6/900 |
| [Lặp lại](M031/Offscreen-repeat-1920x1080.csv) | 5,382 | 7,345 | 8,677 | 14,637 | 0/900 |
| [Bản 66bdc7f](M031/Offscreen-final-1920x1080.csv) | 5,496 | 8,012 | 11,277 | 20,526 | 3/900 |

Ở lượt đầu, khung 129 mất 79,067 ms, trong đó 78,319 ms là dựng và chờ đọc camera. Lượt lặp không có đợt tương tự. Ở lượt cuối, ba khung 362, 558, 655 vượt ngưỡng, lượng cấp phát báo về bằng 0 ở cả ba. Khung 558 mất 20,526 ms nhưng chỉ 5,198 ms nằm trong đoạn camera. Không đủ bằng chứng kết luận về trình điều khiển, biên dịch shader, hệ điều hành hoặc tải nền. Render Thread trả −1, GPU standalone trả 0 nên không dùng hai cột này. Phần khởi động, chi phí từng lần khởi tạo prefab, âm thanh, biên dịch shader và thời gian tải scene chưa được đo tách biệt.

## Cách ghi lại lúc khựng trên màn hình thật

1. Mở bản Development không kèm tham số, đặt cửa sổ 1920 × 1080. Trong Unity mở Window → Analysis → Profiler, chọn WindowsPlayer tại Attach to Player.
2. Bật CPU Usage với Timeline, Rendering, Memory và GPU Usage nếu được hỗ trợ. Tắt Deep Profile. Bắt đầu ghi sau khi vào phòng. Đứng yên 15 giây, quay một vòng, đi đến cửa, mở kiện, lật bì, phát băng rồi nạp lại.
3. Dừng ghi khi có khung chậm, lưu bản ghi cục bộ qua Save. So sánh Main Thread, Render Thread, GPU, GC.Alloc và hoạt động I/O ở khung đó với hai khung lân cận. Ghi riêng thời điểm chuyển cửa sổ. Lặp lại với tuyến còn lại trước khi kết luận.
