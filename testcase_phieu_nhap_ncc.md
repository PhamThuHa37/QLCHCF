# 🧪 Kịch Bản Kiểm Thử Phiếu Nhập & Nhà Cung Cấp (concise & comprehensive)

Tài liệu này đặc tả ngắn gọn, đầy đủ các kịch bản kiểm thử (Test Cases) trọng tâm để nghiệm thu hai phân hệ: **Quản lý Phiếu nhập (`QLPhieuNhap.cs`)** và **Quản lý Nhà cung cấp (`QLNCC.cs`)**.

---

## 📦 Phân Hệ 1: Quản Lý Phiếu Nhập (`QLPhieuNhap.cs`)

Chức năng: Lập hóa đơn nhập hàng, nhập thông tin ngày, tổng tiền, nhân viên, và nhà cung cấp.

| Mã TC | Tên Kiểm Thử | Các Bước Thực Hiện | Dữ Liệu Đầu Vào | Kết Quả Kỳ Vọng (Pass) |
| :--- | :--- | :--- | :--- | :--- |
| **TC_PN_01** | Trực quan & Tải dữ liệu | 1. Mở màn hình Quản lý phiếu nhập.<br>2. Kiểm tra Grid và các ComboBox. | Không có | - Grid hiển thị danh sách phiếu nhập hiện tại.<br>- ComboBox Nhân viên và Nhà cung cấp nạp dữ liệu đầy đủ từ database. |
| **TC_PN_02** | Thêm Phiếu nhập mới (Tích cực) | 1. Nhập Mã PN mới, chọn Ngày, Nhân viên, Nhà cung cấp.<br>2. Nhấp nút "Thêm". | - Mã PN: `HDN11`<br>- Ngày: Ngày hiện tại<br>- Chọn NCC & NV bất kỳ | - Thông báo thêm thành công.<br>- Phiếu nhập xuất hiện trên Grid.<br>- Dữ liệu được lưu đúng vào bảng `HoaDonNhap`. |
| **TC_PN_03** | Thêm trùng Mã phiếu nhập (Biên) | 1. Nhập Mã phiếu nhập đã tồn tại.<br>2. Nhấp nút "Thêm". | - Mã PN: `HDN01` (trùng) | - Hệ thống hiển thị cảnh báo lỗi trùng khóa chính.<br>- Không cho phép thêm dữ liệu lỗi vào CSDL. |
| **TC_PN_04** | Nhập trống Mã phiếu nhập (Tiêu cực) | 1. Để trống ô Mã PN.<br>2. Điền các ô khác và nhấp "Thêm". | - Mã PN: `""` (trống) | - Hệ thống hiển thị cảnh báo yêu cầu nhập đầy đủ mã phiếu nhập.<br>- Không thực thi câu lệnh SQL. |
| **TC_PN_05** | Xóa Phiếu nhập | 1. Chọn phiếu nhập trên Grid.<br>2. Nhấp nút "Xóa" và xác nhận Yes. | Chọn phiếu nhập vừa thêm | - Phiếu nhập biến mất khỏi Grid.<br>- Cơ sở dữ liệu tự động xóa phiếu nhập này. |

---

## 🤝 Phân Hệ 2: Quản Lý Nhà Cung Cấp (`QLNCC.cs`)

Chức năng: Lưu trữ và cập nhật thông tin đối tác cung cấp nguyên liệu.

| Mã TC | Tên Kiểm Thử | Các Bước Thực Hiện | Dữ Liệu Đầu Vào | Kết Quả Kỳ Vọng (Pass) |
| :--- | :--- | :--- | :--- | :--- |
| **TC_NCC_01** | Tải danh sách nhà cung cấp | 1. Mở màn hình Quản lý nhà cung cấp.<br>2. Xem danh sách trên Grid. | Không có | - Lưới dữ liệu hiển thị toàn bộ danh sách nhà cung cấp từ bảng `NhaCungCap`. |
| **TC_NCC_02** | Thêm mới Nhà cung cấp (Tích cực) | 1. Điền Mã NCC và Tên NCC mới.<br>2. Nhấp nút "Thêm". | - Mã NCC: `NCC05`<br>- Tên NCC: `Nhiệt đới coffee` | - Thông báo thêm nhà cung cấp thành công.<br>- Tên nhà cung cấp hiển thị chuẩn tiếng Việt (không lỗi phông).<br>- Grid tự động cập nhật bản ghi mới. |
| **TC_NCC_03** | Sửa thông tin Nhà cung cấp | 1. Chọn dòng nhà cung cấp trên Grid.<br>2. Thay đổi Tên nhà cung cấp.<br>3. Nhấp nút "Sửa". | Đổi tên `NCC05` thành `Cà phê nhiệt đới Việt Nam` | - Hệ thống cập nhật thông tin thành công.<br>- Tên mới được ghi nhận trên Grid và Database. |
| **TC_NCC_04** | Xóa Nhà cung cấp đang liên kết (Ràng buộc ngoại khóa) | 1. Chọn một nhà cung cấp đang có hóa đơn nhập liên kết.<br>2. Nhấp nút "Xóa". | Chọn `NCC01` (đã có phiếu nhập `HDN01`) | - Hệ thống báo lỗi ràng buộc dữ liệu hoặc cảnh báo không được xóa do đang có hóa đơn nhập hàng liên kết.<br>- Đảm bảo toàn vẹn dữ liệu hệ thống. |
| **TC_NCC_05** | Tìm kiếm Nhà cung cấp | 1. Nhập từ khóa tìm kiếm vào ô tra cứu.<br>2. Nhấp nút "Tìm kiếm". | Nhập: `Lộc Phát` | - Lưới chỉ lọc và hiển thị nhà cung cấp chứa cụm từ *Lộc Phát* (ví dụ: *Trà Lộc Phát*). |

---

> [!TIP]
> **Checklist Nhanh Khi Test**:
> - Luôn kiểm tra tính **Toàn vẹn khóa ngoại (Foreign Key Integrity)**: Xóa Nhà cung cấp không được phép làm hỏng dữ liệu các Phiếu nhập lịch sử.
> - Kiểm tra **Định dạng Ngày nhập** trên Phiếu nhập: Định dạng ngày hiển thị và lưu xuống database phải khớp chuẩn cấu hình hệ thống (`dd/MM/yyyy` hoặc `yyyy-MM-dd`).
