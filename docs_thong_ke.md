# 📊 TÀI LIỆU ĐẶC TẢ THIẾT KẾ & KỊCH BẢN XỬ LÝ FORM THỐNG KÊ (`ThongKe.cs`)

Tài liệu này đặc tả thiết kế giao diện người dùng và viết lại kịch bản xử lý logic một cách trực quan, mạch lạc, đồng bộ theo cấu trúc tiêu chuẩn của phân hệ **Quản lý công thức**.

---

## 🖥️ 1. BẢNG MÔ TẢ THIẾT KẾ GIAO DIỆN FORM THỐNG KÊ

| Loại Điều khiển (Control) | Tên Điều khiển (Name) | Văn bản hiển thị (Text) / Dữ liệu (Items) | Mô tả chức năng & Ràng buộc UI |
| :--- | :--- | :--- | :--- |
| **Form** | `ThongKe` | `Thống Kê` | Giao diện chính của phân hệ Thống kê, cố định kích thước, mở ở giữa màn hình (`CenterScreen`). |
| **Label** | `label1` | `THỐNG KÊ` | Tiêu đề lớn của form, font Segoe UI cỡ 20, in đậm, tone màu nâu Espresso tối sang trọng. |
| **ComboBox** | `comboBox1` | - `Thống kê hàng nhập`<br>- `Thống kê doanh thu` | Bộ chọn loại thống kê chính. Lựa chọn sẽ chuyển đổi chế độ truy vấn dữ liệu từ hóa đơn nhập hoặc hóa đơn bán. |
| **ComboBox** | `cbtimkiem` | Danh sách mã sản phẩm/nguyên liệu | Dùng để chọn mã sản phẩm hoặc mã nguyên liệu cụ thể để lọc tìm kiếm chi tiết. |
| **Button** | `btntim` | `Tìm kiếm` | Nút kích hoạt chức năng lọc dữ liệu theo một mặt hàng cụ thể đã chọn trong ComboBox `cbtimkiem`. |
| **TabControl** | `tabControl1` | - | Vùng chứa cho phép chuyển đổi qua lại giữa dạng xem lưới dữ liệu và biểu đồ trực quan. |
| **TabPage** | `tabPageGrid` | `Bảng dữ liệu` | Tab hiển thị kết quả thống kê dưới dạng bảng chi tiết. |
| **DataGridView** | `dataGridView1` | - | Lưới hiển thị danh sách kết quả truy vấn gồm các cột: Mã sản phẩm, Số lượng, Đơn giá/Thành tiền, Tên sản phẩm/Nguyên liệu. |
| **TabPage** | `tabPageChart` | `Biểu đồ thống kê` | Tab hiển thị trực quan dữ liệu thống kê dưới dạng biểu đồ cột. |
| **Chart** | `chart1` | - | Biểu đồ cột (`Column Chart`) tự động vẽ cột tương ứng với sản lượng nhập hoặc bán ra của từng mặt hàng. |
| **GroupBox** | `groupBox1` | `Thao tác` | Khung nhóm các lựa chọn phạm vi thời gian thống kê. |
| **RadioButton** | `radioButton1` | `Thống kê theo tháng` | Lựa chọn phạm vi theo Tháng/Năm. Khi chọn, kích hoạt `cbthang` và `txtnamt`. |
| **Label** | `label2` | `Tháng` | Nhãn hiển thị bên cạnh ô chọn tháng. |
| **ComboBox** | `cbthang` | `1` đến `12` | Danh sách chọn tháng từ 1 đến 12. |
| **Label** | `label3` | `Năm` | Nhãn hiển thị bên cạnh ô nhập năm cho thống kê tháng. |
| **TextBox** | `txtnamt` | Trống (Mặc định) | Ô nhập năm phục vụ cho bộ lọc thống kê theo Tháng. |
| **RadioButton** | `radioButton2` | `Thống kê theo quý` | Lựa chọn phạm vi theo Quý/Năm. Khi chọn, kích hoạt `cbquy` và `txtnamq`. |
| **Label** | `label4` | `Quý` | Nhãn hiển thị bên cạnh ô chọn quý. |
| **ComboBox** | `cbquy` | `1`, `2`, `3`, `4` | Danh sách chọn quý gồm 4 quý trong năm. |
| **Label** | `label5` | `Năm` | Nhãn hiển thị bên cạnh ô nhập năm cho thống kê quý. |
| **TextBox** | `txtnamq` | Trống (Mặc định) | Ô nhập năm phục vụ cho bộ lọc thống kê theo Quý. |
| **RadioButton** | `radioButton3` | `Thống kê theo năm` | Lựa chọn phạm vi theo cả Năm. Khi chọn, kích hoạt ô nhập `txtnamn`. |
| **Label** | `label6` | `Năm` | Nhãn hiển thị bên cạnh ô nhập năm cho thống kê năm. |
| **TextBox** | `txtnamn` | Trống (Mặc định) | Ô nhập năm phục vụ cho bộ lọc thống kê theo Năm. |
| **Label** | `label7` | `Tổng tiền` | Nhãn mô tả tổng trị giá của kết quả thống kê. |
| **TextBox** | `txttt` | `0` (Mặc định) | Hiển thị tổng trị giá thống kê (Read-only), tự động tính tổng của cột trị giá/đơn giá từ Grid. |
| **Button** | `btntk` | `Thống kê` | Nút thực thi chính, tổng hợp toàn bộ dữ liệu theo điều kiện thời gian đã thiết lập. |
| **Button** | `btnExport` | `Xuất báo cáo` | Nút hỗ trợ xuất toàn bộ kết quả đang hiển thị trên Grid ra tệp tin CSV (hỗ trợ UTF-8 cho tiếng Việt). |
| **Button** | `btnthoat` | `Quay lại` | Nút thoát form thống kê, tự động kiểm tra và hiển thị lại Dashboard hệ thống (`hethong.cs`). |

---

## ⚙️ 2. KỊCH BẢN XỬ LÝ LỚP DỰ LIỆU & ĐIỀU KHIỂN CHI TIẾT

### 🚀 Khởi động chương trình
* Tự động kết nối cơ sở dữ liệu và tải danh sách Mã sản phẩm từ bảng `SanPham` vào ComboBox tìm kiếm (`cbtimkiem`) để phục vụ bộ lọc tìm kiếm sản phẩm.

### 🔒 Trạng thái giao diện mặc định
* Khóa và vô hiệu hóa tất cả các trường nhập liệu thời gian trên form, bao gồm:
  * TextBox năm của tháng (`txtnamt`).
  * ComboBox chọn tháng (`cbthang`).
  * TextBox năm của quý (`txtnamq`).
  * ComboBox chọn quý (`cbquy`).
  * TextBox năm (`txtnamn`).
* Vô hiệu hóa ô hiển thị tổng tiền (`txttt`) ở chế độ chỉ đọc.
* DataGridView hiển thị kết quả (`dataGridView1`) ở trạng thái chỉ đọc để tránh sửa đổi dữ liệu thống kê.

### 🔄 Tương tác thay đổi bộ lọc thời gian (RadioButtons)
Khi người dùng thay đổi lựa chọn thời gian bằng các `RadioButton`, giao diện sẽ tự động chuyển đổi trạng thái điều khiển:
* **Khi click chọn "Thống kê theo tháng" (`radioButton1`)**:
  * Mở khóa các trường dữ liệu: `cbthang` (chọn tháng) và `txtnamt` (nhập năm tương ứng).
  * Khóa và vô hiệu hóa các trường: `cbquy`, `txtnamq`, `txtnamn`.
  * Thiết lập cờ loại thời gian `ktrb = 1`.
* **Khi click chọn "Thống kê theo quý" (`radioButton2`)**:
  * Mở khóa các trường dữ liệu: `cbquy` (chọn quý) và `txtnamq` (nhập năm tương ứng).
  * Khóa và vô hiệu hóa các trường: `cbthang`, `txtnamt`, `txtnamn`.
  * Thiết lập cờ loại thời gian `ktrb = 2`.
* **Khi click chọn "Thống kê theo năm" (`radioButton3`)**:
  * Mở khóa trường dữ liệu: `txtnamn` (nhập năm).
  * Khóa và vô hiệu hóa các trường: `cbthang`, `txtnamt`, `cbquy`, `txtnamq`.
  * Thiết lập cờ loại thời gian `ktrb = 3`.

---

## 📋 3. KỊCH BẢN XỬ LÝ CÁC NÚT CHỨC NĂNG TRÊN FORM THỐNG KÊ

| Tên nút chức năng | Kịch bản xử lý chi tiết |
| :--- | :--- |
| **Thống kê** (`btntk`) | **1. Kiểm tra loại thống kê**:<br>- Đọc loại thống kê từ `comboBox1`: Nếu chọn dòng 1 thì `kt = 0` (Thống kê hàng nhập); nếu chọn dòng 2 thì `kt = 1` (Thống kê doanh thu).<br>**2. Xác thực bộ lọc thời gian**:<br>- Kiểm tra xem người dùng đã tích chọn loại thời gian nào chưa (dựa vào biến cờ `ktrb`). Nếu chưa, hiển thị cảnh báo: *"Yêu cầu chọn kiểu thống kê!"*.<br>- Lấy năm tương ứng từ các TextBox. Nếu để trống năm, hệ thống tự động gán năm hiện tại (`DateTime.Now.Year.ToString()`) để tránh lỗi truy vấn.<br>**3. Thực thi câu lệnh SQL trong Cơ sở dữ liệu**:<br>- **Nếu kt == 0 (Thống kê hàng nhập)**: Thực hiện kết nối và lấy dữ liệu chi tiết hóa đơn nhập liên kết với danh mục nguyên liệu theo khoảng thời gian đã chọn (Tháng/Quý/Năm).<br>- **Nếu kt == 1 (Thống kê doanh thu)**: Thực hiện kết nối và lấy dữ liệu chi tiết hóa đơn bán liên kết với danh mục sản phẩm theo khoảng thời gian đã chọn (Tháng/Quý/Năm).<br>**4. Hiển thị kết quả**:<br>- Đổ kết quả trả về từ cơ sở dữ liệu vào DataGridView (`dataGridView1`).<br>- Duyệt qua tất cả các dòng dữ liệu để tính tổng cột Trị giá và hiển thị số tiền tổng cộng vào ô Tổng tiền `txttt`.<br>- Tự động vẽ và đồng bộ hóa biểu đồ cột trực quan (`chart1`) tại Tab `Biểu đồ thống kê`. |
| **Tìm kiếm** (`btntim`) | **1. Kiểm tra điều kiện**:<br>- Lấy mã mặt hàng/sản phẩm đã được chọn trên ComboBox `cbtimkiem`. Nếu chưa chọn, hiển thị thông báo yêu cầu người dùng chọn mã để lọc chi tiết.<br>**2. Thực thi câu lệnh SQL bổ sung**:<br>- Hoạt động dựa trên logic thời gian của nút "Thống kê" nhưng bổ sung thêm mệnh đề lọc chính xác mã hàng hóa:<br>  * *Nếu kt == 0 (Hàng nhập)*: Thêm `AND ctdn.MaNguyenLieu = '[Mã hàng lọc]'`.<br>  * *Nếu kt == 1 (Doanh thu)*: Thêm `AND ct.MaSanPham = '[Mã sản phẩm lọc]'`.<br>**3. Hiển thị kết quả chi tiết**:<br>- Cập nhật lưới Grid hiển thị bản ghi duy nhất khớp điều kiện lọc.<br>- Cập nhật ô Tổng tiền `txttt` và biểu đồ trực quan tương ứng của duy nhất sản phẩm đó. |
| **Xuất báo cáo** (`btnExport`) | **1. Mở hộp thoại lưu file**:<br>- Hiển thị `SaveFileDialog` mặc định lọc đuôi mở rộng `.csv`.<br>- Gợi ý sẵn tên file chuyên nghiệp theo mẫu: `[LoaiThongKe]_[MocThoiGian].csv` (ví dụ: `ThongKeDoanhThu_Thang5_2026.csv`).<br>**2. Định dạng mã hóa tệp tin**:<br>- Thêm ký tự Byte Order Mark (`\uFEFF`) ở đầu chuỗi dữ liệu giúp Microsoft Excel tự động nhận diện tệp mã hóa chuẩn UTF-8, tránh bị lỗi hiển thị phông tiếng Việt có dấu.<br>**3. Chuyển đổi dữ liệu Grid sang cấu trúc CSV**:<br>- Dòng 1: Đọc và xuất tiêu đề các cột của Grid, các giá trị ngăn cách nhau bởi dấu phẩy `,`.<br>- Các dòng tiếp theo: Duyệt từng hàng, từng cột dữ liệu. Đối với các ô chứa ký tự đặc biệt như dấu phẩy `,`, dấu ngoặc kép `"`, hoặc dấu xuống dòng, hệ thống tự động bọc chuỗi trong cặp dấu nháy kép `""` để đảm bảo định dạng CSV hợp chuẩn.<br>**4. Hoàn tất ghi file**:<br>- Lưu tệp xuống đĩa cứng và hiển thị thông báo thành công: *"Xuất báo cáo thống kê thành công!"*. |
| **Quay lại** (`btnthoat`) | **1. Kiểm tra trạng thái form chính**:<br>- Tìm kiếm màn hình hệ thống chính (`hethong`) trong danh sách các Form đang chạy ẩn của ứng dụng.<br>**2. Hiển thị Dashboard**:<br>- Gọi hiển thị lại giao diện chính (`hethong.Show()`). Nếu không tìm thấy, tạo một phiên làm việc chính mới bằng `new hethong().Show()`.<br>**3. Giải phóng bộ nhớ**:<br>- Đóng hẳn form Thống kê hiện tại bằng lệnh `this.Close()` để dọn dẹp bộ nhớ đệm và tài nguyên CPU/RAM. |
