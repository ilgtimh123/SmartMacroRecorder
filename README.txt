SMART MACRO RECORDER V2 — Windows x64

# Smart Macro Recorder V2 — Windows x64

## Hướng dẫn
1. Chạy SmartMacroRecorder.exe. Mặc định chọn **TOÀN DESKTOP — mọi cửa sổ**; tùy chọn cửa sổ riêng vẫn có.
2. Bật Ghi bàn phím nếu cần ghi nội dung nhập văn bản. Chỉ dùng khi không có mật khẩu, OTP hoặc dữ liệu nhạy cảm. Không phải mọi trường mật khẩu được nhận diện. Không có ghi ngầm, mạng, upload hay tự chạy khi đăng nhập.
3. Ghi mới, xác nhận, chờ 4 giây. App thu nhỏ khi ghi desktop; thao tác chuột, chuyển cửa sổ, Windows Search, gõ nội dung. Ctrl+Shift+F11 để dừng. Không ghi màn hình dạng video.
4. Lưu macro (.macro.xml). Tệp có thể chứa nội dung bàn phím và ảnh mẫu, giữ cục bộ; không chia sẻ macro có dữ liệu riêng.
5. Chọn phạm vi đúng với macro; bấm Phát, xác nhận, chờ 4 giây. Bắt đầu từ trạng thái màn hình giống lúc ghi, giữ nguyên bố trí màn hình/DPI. Mỗi lần nhấn chuột/gõ có kiểm tra tên tiến trình đích nếu ghi nhận được, chờ tối đa 10 giây nếu không khớp. Không bảo đảm đúng cửa sổ/nội dung nếu cùng ứng dụng nhưng khác trạng thái.
6. Bấm Ctrl+Shift+F11 để dừng khẩn cấp. Số vòng và tốc độ có thể chỉnh. Chỉ chạy macro đáng tin; tránh giao dịch, xóa dữ liệu hoặc hành động nhạy cảm. Không chạy khi có công việc khác đang làm.
7. **Thêm ảnh PNG**: dùng Snipping Tool cắt một biểu tượng có họa tiết riêng (12–160 px mỗi chiều; PNG dưới 256 KiB). Bấm Thêm ảnh PNG, chọn file. Thêm bước tìm ảnh vào cuối macro desktop hoặc tạo macro desktop mới. Khi phát, tìm ảnh duy nhất trên desktop trong tối đa 10 giây, click tâm ảnh; nếu không xuất hiện/không duy nhất thì dừng. Ảnh mẫu cần đúng DPI/tỷ lệ/giao diện, không hỗ trợ thay đổi tỷ lệ/AI/OCR. Có thể xóa bước ảnh bằng nút Xóa bước ảnh. Ảnh không gửi đi; được nhúng vào file macro.
8. Mở cửa sổ thử để tập ghi và phát trước khi dùng với tài liệu.

## Build/test
Windows x64, .NET Framework 4.x, Windows Forms, dựng bằng build.ps1 (không cần cài gói).
`powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1`
Self-test không điều khiển desktop: XML round-trip, kiểm tra tọa độ/cặp phím, input structure, UI, mẫu PNG duy nhất/không duy nhất, desktop metadata.
Giới hạn: không bỏ qua UAC, không hỗ trợ secure desktop, không bảo đảm ứng dụng có quyền cao hơn, game hoặc remote desktop; không có nhận dạng ngữ nghĩa tự động từ video, không chỉnh sửa tùy ý toàn bộ bước. Ghi bàn phím mặc định tắt. Không ghi ngoài thời gian người dùng bật. Thao tác input thật cần thử thủ công trên cửa sổ demo.

## English
V2 records explicitly started mouse and optional keyboard actions across the interactive desktop, with a four-second countdown, emergency hotkey, saved XML, finite/infinite replay and optional single-window mode. It verifies display layout and (where available) target process names. Optional local PNG template matching adds an image-click step; unique match required, otherwise timeout. No automatic semantic/UI recognition, no background capture or upload. Do not type secrets while recording and never run untrusted macros. Only code/docs are distributed.

V1 remains in repository history. V2 was compiled and passed the automated self-test on Windows; real interactive record/replay still needs user verification. The executable is not code-signed. No reuse license has been selected; public visibility does not itself grant an open-source license.
