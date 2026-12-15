# Version control — THE LAST WITNESS

## Baseline Phase 0.1
Repository local tại C:/Users/ADMIN/Desktop/THE_LAST_WITNESS, nhánh main. Không remote, không push. Git 2.56.0.windows.1; Git LFS 3.8.0 đã có sẵn. Identity chưa cấu hình lúc audit; chỉ dùng tên/email người dùng cung cấp, cấu hình riêng repository.

## Phạm vi theo dõi
Giữ Unity_Project/Assets và toàn bộ .meta, Packages, ProjectSettings; giữ Blender source, FBX đã xác minh và Game_Documentation.
IntegrationTests/Phase0_20261215: giữ riêng .blend (nguồn test), .fbx (export tham chiếu), blender_result.json (số đo), unity_mesh_result.txt (mesh/UV), playmode_result.txt (runtime), unity_playmode.png (bằng chứng hình), unity_setup.cs.txt (bản ghi lệnh). Bản FBX trong Assets cần giữ để Unity import; prefab/material/scene test và backup untitled cần giữ để tái kiểm tra.
Library, Temp, Obj, Logs, Build/Builds, UserSettings và IDE files là dữ liệu tái tạo hoặc riêng máy, bỏ khỏi Git nhưng không xóa trên đĩa. Không ignore chung .blend/.fbx/.meta.
Blender_Project và References đang trống: Git không lưu thư mục trống; chúng vẫn tồn tại trên máy.
.gitignore chặn các tên credential phổ biến, không thể bảo đảm phát hiện mọi bí mật. Trước mỗi commit phải kiểm tra staged diff; không đưa token vào code hay tài liệu. .env.example chỉ chứa placeholder.
manifest.json đang tham chiếu MCP bằng đường dẫn local tuyệt đối; không phải credential, nhưng máy khác cần cấu hình dependency tương đương. Giữ nguyên theo phạm vi Phase 0.1.

## Quy trình hằng ngày và checkpoint
1. Kiểm tra git status; lưu scene và model có chủ đích trước khi stage.
2. Với thay đổi đã được duyệt, tạo nhánh ngắn: git switch -c task/<ten-cong-viec>.
3. Làm từng phần nhỏ; xem git diff và git diff --cached; stage file liên quan bằng git add <path>.
4. Kiểm tra Unity Console, test đúng phạm vi; commit mô tả kết quả, không gom việc chưa hoàn tất.
5. Trước thay đổi lớn: commit checkpoint sạch và có thể gắn tag local; checkpoint chỉ bảo vệ file đã commit, không thay thế backup ổ đĩa.
6. Merge về main sau review/test. Không push hoặc thêm remote khi chưa được cho phép.

## Phục hồi an toàn
- Xem git log --oneline và git show <hash> trước.
- Dùng git worktree add --detach <thu-muc-moi> <hash> để xem bản cũ ở vị trí riêng, không thay working tree hiện tại. Cấu hình lại dependency local nếu cần.
- Đảo một commit bằng git revert <hash> sau khi đã bảo toàn thay đổi chưa commit và được duyệt. Revert tạo commit mới; xử lý conflict từng file.
- Không dùng reset --hard, clean hoặc restore ghi đè thay đổi chưa lưu. Không xóa file để làm sạch status.
- File .meta đi cùng asset: mất hoặc đổi GUID có thể làm hỏng tham chiếu scene/prefab.

## Binary và Git LFS
Baseline dùng Git thường: file source lớn nhất là .blend 191,173 bytes; FBX 20,044 bytes, PNG 22,683 bytes. Chưa có PSD/audio/video lớn. Không thêm LFS filters/hooks hoặc cài dependency trong Phase 0.1.
Khuyến nghị xem xét LFS trước lần commit đầu của .blend/.fbx/.psd lớn hoặc cập nhật thường xuyên; textures/audio/video dung lượng lớn cũng phù hợp. Ngưỡng review nội bộ: từ 10 MiB/file hoặc binary thay đổi nhiều gây tăng repository; đây không phải giới hạn kỹ thuật Git.
Khi áp dụng cần duyệt phạm vi pattern, nhu cầu tất cả máy có LFS và nơi backup/store object (remote hiện chưa có). Lưu .gitattributes cùng repo; kiểm tra git lfs ls-files và khả năng checkout đầy đủ. Không migrate lịch sử tự động; migration viết lại hash cần phê duyệt riêng.
Không bật LFS cho .meta, YAML scenes/prefabs/materials hoặc tài liệu text. .gitattributes hiện chỉ kiểm soát text/binary và line endings, không bật LFS.

## Trạng thái nghiệm thu
Phase 0.1 không chạy lại gameplay/Play Mode vì không thay code hoặc scene. Kết quả Phase 0 được lưu làm bằng chứng lịch sử. Dừng chờ Story Bible được duyệt.

## Kết quả kiểm tra baseline
Đã review danh sách 62 file staged (15 tài liệu, 7 bằng chứng IntegrationTests, 38 file Unity, .gitignore và .gitattributes). Bỏ qua 3.038 file generated/local tại thời điểm audit: Library 3.009, Logs 18, Temp 7, UserSettings 4.
Quét text theo mẫu private key/token/password không phát hiện giá trị nghi vấn; đây là kiểm tra heuristic, không phải chứng nhận không có mọi loại bí mật. Không có source lớn hơn 10 MiB. Assets và thư mục con có .meta; Packages/ProjectSettings không bị bỏ sót. Binary staged khớp byte với file trên đĩa.
git diff --cached --check báo whitespace có sẵn trong baseline (11 dòng trống EOF và 314 dòng trailing whitespace), không phải lỗi compile; giữ nguyên source/scene đã có. Line ending normalization trong index do .gitattributes/core.autocrlf không sửa file production trên đĩa.
