# 📦 TÀI LIỆU ĐẶC TẢ THIẾT KẾ & KỊCH BẢN XỬ LÝ FORM BÁO CÁO TỒN KHO (`BaoCaoTonKho.cs`)

Tài liệu này đặc tả chi tiết thiết kế giao diện người dùng (UI Controls), sơ đồ đặt tên điều khiển và kịch bản xử lý ngắn gọn các nút chức năng của phân hệ **Báo cáo tồn kho**.

---

## 🖥️ 1. BẢNG MÔ TẢ THIẾT KẾ GIAO DIỆN FORM BÁO CÁO TỒN KHO

| Điều khiển | Name | Text | Mô tả chức năng & Ràng buộc UI |
| :--- | :--- | :--- | :--- |
| **Form** | `BaoCaoTonKho` | `Báo cáo tồn kho` | Form quản lý báo cáo tồn kho, cố định kích thước, mở giữa màn hình (`CenterScreen`). |
| **Label** | `labelTitle` | `QUẢN LÝ BÁO CÁO TỒN KHO` | Tiêu đề chính của Form, font in đậm, cỡ chữ 18. |
| **Label** | `labelMonth` | `Tháng:` | Nhãn bên cạnh ComboBox chọn tháng. |
| **ComboBox** | `cbThang` | `1` đến `12` | Danh sách chọn tháng báo cáo từ tháng 1 đến tháng 12. |
| **Label** | `labelYear` | `Năm:` | Nhãn bên cạnh TextBox nhập năm. |
| **TextBox** | `txtNam` | Trống (Mặc định) | Ô nhập năm báo cáo tồn kho. |
| **Button** | `btnFilter` | `Xem báo cáo` | Nút kích hoạt truy vấn báo cáo theo tháng/năm đã chọn. |
| **TabControl** | `tabControl1` | - | Chứa tab hiển thị lưới dữ liệu và biểu đồ trực quan. |
| **TabPage** | `tabPageGrid` | `Bảng dữ liệu` | Tab hiển thị báo cáo dạng bảng lưới. |
| **DataGridView** | `dataGridView1` | - | Lưới hiển thị kết quả báo cáo (Mã NL, Tên NL, ĐVT, HSD, Lượng Nhập, Đã dùng, Còn lại). |
| **TabPage** | `tabPageChart` | `Biểu đồ trực quan` | Tab hiển thị báo cáo dạng đồ thị. |
| **Chart** | `chart1` | Series: `Tồn kho` | Biểu đồ cột thể hiện trực quan lượng tồn kho thực tế của các nguyên liệu. |
| **GroupBox** | `groupBoxDetail` | `Chi Tiết Nguyên Liệu` | Nhóm hiển thị thông tin chi tiết nguyên liệu được chọn. |
| **Label** | `lblMaNL` | `Mã NL:` | Nhãn hiển thị mã nguyên liệu. |
| **TextBox** | `txtMaNL` | Trống (Mặc định) | Ô hiển thị Mã nguyên liệu (Luôn khóa / Read-only). |
| **Label** | `lblTenNL` | `Tên NL:` | Nhãn hiển thị tên nguyên liệu. |
| **TextBox** | `txtTenNL` | Trống (Mặc định) | Ô nhập/sửa Tên nguyên liệu. |
| **Label** | `lblDVT` | `ĐVT:` | Nhãn hiển thị đơn vị tính. |
| **TextBox** | `txtDVT` | Trống (Mặc định) | Ô nhập/sửa Đơn vị tính của nguyên liệu. |
| **Label** | `lblHSD` | `Hạn Sử Dụng:` | Nhãn hiển thị hạn sử dụng. |
| **DateTimePicker** | `dtpHanSuDung` | Định dạng Short Date | Trình chọn ngày/tháng sửa đổi hạn sử dụng của nguyên liệu. |
| **Label** | `lblConLai` | `Còn Lại:` | Nhãn hiển thị số lượng còn lại trong kho. |
| **TextBox** | `txtConLai` | Trống (Mặc định) | Ô nhập/sửa số lượng hiện có thực tế trong kho. |
| **GroupBox** | `groupBoxActions` | `Thao Tác` | Khung chứa các nút chức năng quản lý. |
| **Button** | `btnSua` | `Sửa` | Nút chuyển đổi giao diện sang chế độ chỉnh sửa chi tiết. |
| **Button** | `btnXoa` | `Xóa` | Nút thực thi xóa bỏ nguyên liệu đang chọn. |
| **Button** | `btnLuu` | `Lưu` | Nút thực thi cập nhật các sửa đổi chi tiết vào CSDL. |
| **Button** | `btnLamMoi` | `Làm mới` | Nút tải lại báo cáo mặc định và làm trống các ô nhập. |
| **Button** | `btnExport` | `Xuất/In báo cáo` | Nút kết xuất báo cáo tồn kho ra file CSV mã hóa UTF-8. |
| **Button** | `btnThoat` | `Thoát` | Nút đóng form hiện tại, mở lại Dashboard hệ thống. |

---

## ⚙️ 2. KỊCH BẢN XỬ LÝ LỚP DỰ LIỆU & ĐIỀU KHIỂN CHI TIẾT

### 🚀 Khởi động chương trình
* Tự động cấu hình thủ tục lưu trữ Stored Procedure `sp_GetBaoCaoTonKho` trong SQL Server nếu chưa có.
* Thiết lập bộ chọn `cbThang` và `txtNam` về Tháng và Năm hiện tại của hệ thống.
* Tự động chạy truy vấn báo cáo tồn kho của tháng hiện hành lên Grid và Biểu đồ.
* Khóa tất cả các trường nhập liệu chi tiết.

### 🔒 Trạng thái giao diện mặc định
* Khóa và vô hiệu hóa sửa đổi các ô chi tiết: `txtMaNL` (luôn khóa), `txtTenNL`, `txtDVT`, `dtpHanSuDung`, `txtConLai`.
* Grid kết quả và Biểu đồ ở trạng thái chỉ đọc.

### 🖱️ Tương tác Grid (`dataGridView1_Click`)
* Khi click chọn một dòng trên Grid, hệ thống tự động gán dữ liệu nguyên liệu lên các ô tương ứng: `txtMaNL`, `txtTenNL`, `txtDVT`, `dtpHanSuDung` (nếu ngày rỗng gán ngày hiện tại), và `txtConLai`.
* Thiết lập các trường chi tiết về trạng thái khóa chỉ đọc.

---

## 📋 3. KỊCH BẢN XỬ LÝ RÚT GỌN CÁC NÚT CHỨC NĂNG

### 1. Nút "Xem báo cáo" (`btnFilter`)
* **Bước 1**: Xác thực không để trống Tháng (`cbThang`) hoặc Năm (`txtNam`).
* **Bước 2**: Thực thi thủ tục `sp_GetBaoCaoTonKho` theo điều kiện Tháng, Năm.
* **Bước 3**: Cập nhật lại Grid `dataGridView1` và vẽ lại biểu đồ cột tồn kho `chart1`.

### 2. Nút "Sửa" (`btnSua`)
* **Bước 1**: Kiểm tra nếu chưa có nguyên liệu nào được chọn (ô `txtMaNL` trống) thì hiển thị cảnh báo yêu cầu người dùng chọn.
* **Bước 2**: Mở khóa các trường dữ liệu để cho phép sửa đổi bao gồm: `txtTenNL`, `txtDVT`, `dtpHanSuDung`, `txtConLai`.

### 3. Nút "Lưu" (`btnLuu`)
* **Bước 1**: Xác thực không để trống bất kỳ trường thông tin nào, và đảm bảo lượng tồn nhập vào `txtConLai` là chữ số hợp lệ.
* **Bước 2**: Thực thi câu lệnh SQL `UPDATE NguyenLieu` cập nhật các giá trị đã hiệu chỉnh vào CSDL theo `MaNguyenLieu`.
* **Bước 3**: Hiển thị thông báo cập nhật thành công, khóa lại toàn bộ các ô nhập chi tiết, và tự động gọi lại dữ liệu báo cáo mới nhất.

### 4. Nút "Xóa" (`btnXoa`)
* **Bước 1**: Kiểm tra nếu chưa chọn nguyên liệu trên Grid, hiển thị thông báo nhắc nhở.
* **Bước 2**: Hiển thị hộp thoại xác nhận cảnh báo ràng buộc (ảnh hưởng đến phiếu nhập hoặc công thức).
* **Bước 3**: Nếu người dùng đồng ý (Yes), thực thi câu lệnh SQL `DELETE FROM NguyenLieu`. Cập nhật lại Grid và làm trống các ô chi tiết.

### 5. Nút "Làm mới" (`btnLamMoi`)
* **Bước 1**: Đặt `cbThang` và `txtNam` về tháng/năm hiện hành của hệ thống.
* **Bước 2**: Làm sạch toàn bộ dữ liệu đang nhập dở dang trên ô chi tiết và khóa các trường.
* **Bước 3**: Nạp lại dữ liệu báo cáo gốc.

### 6. Nút "Xuất/In báo cáo" (`btnExport`)
* **Bước 1**: Khởi động `SaveFileDialog` lưu tệp dạng `.csv` với tên tệp mẫu: `BaoCaoTonKho_Thang[Thang]_[Nam].csv`.
* **Bước 2**: Chèn Byte Order Mark (`\uFEFF`) ở đầu chuỗi dữ liệu để Microsoft Excel nhận diện mã UTF-8 tiếng Việt chính xác.
* **Bước 3**: Duyệt Grid để ghi dòng tiêu đề và nội dung dữ liệu (bọc dấu nháy kép `""` cho các chuỗi chứa dấu phẩy `,` hoặc xuống dòng).
* **Bước 4**: Hoàn tất lưu đĩa và hiển thị thông báo thành công.

### 7. Nút "Thoát" (`btnThoat`)
* **Bước 1**: Tìm kiếm Dashboard chính (`hethong`) trong danh sách các Form đang chạy ẩn.
* **Bước 2**: Hiển thị lại Dashboard (`hethong.Show()`).
* **Bước 3**: Đóng và giải phóng toàn bộ tài nguyên của form Báo cáo tồn kho hiện tại (`this.Close()`).
