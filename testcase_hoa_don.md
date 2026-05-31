# 🧪 Tài Liệu Đặc Tả Kịch Bản Kiểm Thử Giao Diện Hóa Đơn (Billing & Invoice UI Test Cases)

Tài liệu này đặc tả chi tiết các kịch bản kiểm thử (Test Cases) dùng để nghiệm thu và kiểm thử chất lượng giao diện **Quản lý Hóa đơn (`QLHD`)**, **Chi tiết Hóa đơn (`CTHD`)** và **Lập hóa đơn (`LapHD`)** trong ứng dụng QLCHCF.

---

## 📋 1. Thông Tin Chung & Môi Trường Kiểm Thử (Test Environment)

* **Đối tượng kiểm thử**: Giao diện Hóa đơn (`QLHD.cs`, `LapHD.cs`, `CTHD.cs`).
* **Kiểu kiểm thử**: Kiểm thử hộp đen (Black-box Testing), Kiểm thử giao diện (UI Testing), Kiểm thử chức năng (Functional Testing).
* **Môi trường yêu cầu**:
  - Hệ điều hành: Windows 10/11.
  - Cơ sở dữ liệu: SQL Server (`QuanLyQuanCaFe` hoạt động bình thường).
  - Tài khoản kiểm thử: Tài khoản Quản lý (`admin` / `1234567`) hoặc Nhân viên bán hàng.

---

## 📊 2. Ma Trận Kịch Bản Kiểm Thử Chi Tiết (Detailed Test Cases)

### Phân Hệ 1: Lập Hóa Đơn Mới (`LapHD.cs`)

| Mã TC | Tên Kịch Bản | Các Bước Thực Hiện | Dữ Liệu Đầu Vào | Kết Quả Kỳ Vọng | Trạng Thái |
| :--- | :--- | :--- | :--- | :--- | :---: |
| **TC_LH_01** | Kiểm thử trực quan giao diện (Aesthetic UI) | 1. Đăng nhập và chọn menu Lập Hóa Đơn.<br>2. Quan sát màu sắc, phông chữ, bố cục của form. | Không có | - Form hiển thị tông màu Be-Nâu ấm áp chuẩn tiệm cà phê.<br>- Không bị lỗi phông chữ tiếng Việt trên nhãn và nút.<br>- Các ô nhập liệu thẳng hàng, lưới dữ liệu rõ ràng. | 🟩 Sẵn sàng |
| **TC_LH_02** | Chọn sản phẩm & Tự động tính giá | 1. Click chọn một sản phẩm từ danh sách xổ xuống (`ComboBox`). | Chọn sản phẩm bất kỳ (ví dụ: *Cà phê sữa*) | - Hệ thống tự động điền đơn giá chính xác của sản phẩm đó vào ô Đơn giá.<br>- Ô Đơn giá ở trạng thái Chỉ đọc (Read-only) để tránh sửa giá thủ công. | 🟩 Sẵn sàng |
| **TC_LH_03** | Thêm sản phẩm với Số lượng Hợp lệ | 1. Nhập Số lượng hợp lệ.<br>2. Nhấp nút "Thêm vào hóa đơn". | - Số lượng: `2`<br>- Sản phẩm: *Cà phê sữa* (Giá: `25.000`) | - Sản phẩm được thêm vào danh sách hóa đơn bên dưới.<br>- Cột Thành tiền tính đúng: $2 \times 25.000 = 50.000$đ.<br>- Tổng tiền hóa đơn cập nhật chính xác là `50.000`đ. | 🟩 Sẵn sàng |
| **TC_LH_04** | Nhập Số lượng không hợp lệ (Trường hợp Biên) | 1. Nhập số lượng âm hoặc bằng 0.<br>2. Nhấp nút "Thêm vào hóa đơn". | - Số lượng: `-5` hoặc `0`<br>- Hoặc nhập chữ cái: `abc` | - Hệ thống hiển thị cảnh báo: *"Số lượng nhập vào không hợp lệ!"*.<br>- Không thêm bản ghi sai vào danh sách. | 🟩 Sẵn sàng |
| **TC_LH_05** | Thanh toán & Lưu cơ sở dữ liệu | 1. Chọn Bàn và nhập thông tin Khách hàng.<br>2. Click nút "Thanh toán" hoặc "Lưu hóa đơn". | Bàn: `Bàn số 3` | - Hiển thị thông báo *"Thanh toán hóa đơn thành công!"*.<br>- Dữ liệu được ghi chính xác vào bảng `HoaDonBan` và `ChiTietHoaDonBan` trong cơ sở dữ liệu.<br>- Làm trống form để sẵn sàng lập hóa đơn tiếp theo. | 🟩 Sẵn sàng |

---

### Phân Hệ 2: Quản Lý Hóa Đơn (`QLHD.cs`)

| Mã TC | Tên Kịch Bản | Các Bước Thực Hiện | Dữ Liệu Đầu Vào | Kết Quả Kỳ Vọng | Trạng Thái |
| :--- | :--- | :--- | :--- | :--- | :---: |
| **TC_QL_01** | Tải danh sách hóa đơn tự động | 1. Đăng nhập với quyền Quản lý/Nhân viên bán hàng.<br>2. Chọn menu Quản Lý Hóa Đơn.<br>3. Kiểm tra danh sách hiển thị. | Không có | - Grid hiển thị toàn bộ danh sách hóa đơn đang có trong bảng `HoaDonBan`.<br>- Thông tin bao gồm: Mã HD, Ngày lập, Mã NV, Tổng tiền. | 🟩 Sẵn sàng |
| **TC_QL_02** | Tìm kiếm Hóa đơn theo Mã (Tích cực) | 1. Nhập Mã hóa đơn hợp lệ vào ô tìm kiếm.<br>2. Nhấp nút "Tìm kiếm". | Mã HD: `HDB01` (đã có trong hệ thống) | - Grid chỉ hiển thị duy nhất hóa đơn có mã `HDB01`.<br>- Tổng tiền ở góc dưới cập nhật đúng bằng giá trị hóa đơn đó. | 🟩 Sẵn sàng |
| **TC_QL_03** | Tìm kiếm Hóa đơn không tồn tại (Tiêu cực) | 1. Nhập mã hóa đơn không tồn tại.<br>2. Nhấp nút "Tìm kiếm". | Mã HD: `HDB999` | - Grid không hiển thị dòng dữ liệu nào.<br>- Nhãn hiển thị Tổng tiền cập nhật về `0`đ.<br>- Không xảy ra lỗi crash ứng dụng. | 🟩 Sẵn sàng |
| **TC_QL_04** | Xem chi tiết Hóa đơn (`CTHD.cs`) | 1. Click đúp vào một dòng hóa đơn trong Grid.<br>2. Hoặc click chọn dòng và nhấn nút "Chi tiết". | Chọn dòng hóa đơn `HDB01` | - Form Chi tiết hóa đơn (`CTHD`) mở ra dạng Dialog.<br>- Grid chi tiết hiển thị đúng danh sách sản phẩm của hóa đơn đó: Mã SP, Tên SP, Số lượng, Đơn giá, Thành tiền. | 🟩 Sẵn sàng |
| **TC_QL_05** | Xóa Hóa đơn hệ thống | 1. Chọn một hóa đơn bất kỳ trên Grid.<br>2. Nhấn nút "Xóa". | Chọn hóa đơn `HDB05` | - Hệ thống hiển thị hộp thoại xác nhận: *"Bạn có chắc chắn muốn xóa hóa đơn này khỏi hệ thống?"*.<br>- Nhấn "No": Hóa đơn không bị xóa.<br>- Nhấn "Yes": Hóa đơn biến mất khỏi Grid, cơ sở dữ liệu bảng `HoaDonBan` và `ChiTietHoaDonBan` tự động xóa các dòng liên quan. | 🟩 Sẵn sàng |

---

## 🛠️ 3. Danh Sách Các Lỗi Thường Gặp Cần Lưu Ý (Common UI Defect Checklist)

Khi tiến hành kiểm thử thực tế trên giao diện, kiểm thử viên (Tester) cần đối chiếu thêm danh sách kiểm tra lỗi (Checklist) sau để đảm bảo phần mềm hoạt động hoàn hảo:

1. **Lỗi Phông chữ (Font Corruption)**: Ô Đơn vị tính hoặc Tên sản phẩm có bị chuyển thành ký tự lạ dạng `?`, `` hay `o^` hay không? *(Đã được xử lý triệt để bằng cách dùng UTF-8 BOM)*.
2. **Lỗi Tràn chữ (Label Truncation)**: Các nút như **Xuất báo cáo** hay **Thống kê** có bị cắt mất chữ do kích thước nút quá hẹp không? *(Đã được xử lý bằng cách nới rộng kích thước nút lên 100)*.
3. **Lỗi Rò rỉ Tiến trình (Process Leak)**: Khi tắt các form con như `QLHD` hay `ThongKe` quay lại Form chính, phần mềm có bị chạy ngầm và khóa file `QLCHCF.exe` trong Task Manager không? *(Đã được xử lý bằng cách tái sử dụng form cũ thay vì khởi tạo mới)*.
4. **Lỗi Nhập liệu trống (Null Inputs)**: Nhấn "Thêm món" khi chưa chọn sản phẩm hoặc số lượng trống có làm chương trình bị crash/văng ra ngoài không?
