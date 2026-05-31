# 🔐 TÀI LIỆU ĐẶC TẢ LOGIC PHÂN QUYỀN HỆ THỐNG (`ApplyRolePermissions`)

Tài liệu này đặc tả chi tiết logic phân quyền, kiểm soát quyền truy cập dựa trên vai trò (Role-based Access Control - RBAC), các quy tắc bảo mật hệ thống cốt lõi và giải pháp mã hóa thông tin người dùng tối ưu trong ứng dụng QLCHCF.

---

## 🛡️ 1. TỔNG QUAN HỆ THỐNG PHÂN QUYỀN

Hệ thống quản lý cửa hàng Cafe phân định quyền hạn người dùng dựa trên giá trị của thuộc tính phân quyền **`q`** (được lấy từ thuộc tính `VT` trong bảng tài khoản `QLTK` khi đăng nhập).

Hệ thống tập trung quản lý **3 vai trò (Role)** chính:
* **Quản lý (Quản trị viên / Admin - `q = 1`)**: Sở hữu toàn quyền kiểm soát mọi chức năng trong hệ thống.
* **Nhân viên kho (Nhân viên quản lý kho - `q = 4`)**: Quản lý nhập hàng, nguyên liệu, các báo cáo tồn kho, đồng thời được phép xem danh mục mặt hàng và quản lý hóa đơn bán để đối soát dữ liệu xuất nhập tồn kho.
* **Nhân viên (Nhân viên bán hàng / Thu ngân / Pha chế tích hợp - `q = 3`)**: Phục vụ POS bán hàng, thanh toán hóa đơn, quản lý bàn, xem danh mục sản phẩm và quy chuẩn pha chế công thức.

> [!IMPORTANT]
> **Cơ chế an toàn (Safe Fallback Logic)**: 
> Trong quá trình khởi chạy giao diện, hệ thống tự động kiểm tra nếu giá trị vai trò lưu trong cơ sở dữ liệu là mã cũ `q = 0` hoặc mã vai trò pha chế cũ `q = 2`, hệ thống sẽ tự động ánh xạ an toàn (safe-map) sang quyền **Nhân viên (`q = 3`)**. Hành động này đảm bảo tính an toàn bảo mật và tương thích ngược.

---

## 📊 2. MA TRẬN PHÂN QUYỀN CHI TIẾT (PERMISSIONS MATRIX)

Bảng dưới đây ánh xạ quyền truy cập hiển thị của từng Vai trò đối với toàn bộ các tính năng/menu chức năng trên thanh trình đơn hệ thống:

| Danh mục Chức năng | Menu Điều khiển (`Name`) | Quản lý (`q=1`) | Nhân viên (`q=3`) | Nhân viên kho (`q=4`) |
| :--- | :--- | :---: | :---: | :---: |
| **Quản lý Tài Khoản** | `itemQLTK` | 🟩 Hiện | 🟥 Ẩn | 🟥 Ẩn |
| **Quản lý Nhân Sự** | `itemQLNS` | 🟩 Hiện | 🟥 Ẩn | 🟥 Ẩn |
| **Quản lý Mặt Hàng** | `itemQLMH` | 🟩 Hiện | 🟩 Hiện | 🟩 Hiện |
| **Quản lý Công Thức** | `itemQLCT` | 🟩 Hiện | 🟩 Hiện | 🟥 Ẩn |
| **Quản lý Bàn** | `quảnLýBànToolStripMenuItem` | 🟩 Hiện | 🟩 Hiện | 🟥 Ẩn |
| **Quản lý Hóa Đơn Bán** | `quảnLýHoáĐơnToolStripMenuItem` | 🟩 Hiện | 🟩 Hiện | 🟩 Hiện |
| **Quản lý Nhập Hàng** | `quảnLýNhậpHàngToolStripMenuItem` | 🟩 Hiện | 🟥 Ẩn | 🟩 Hiện |
| **Quản lý Khách Hàng** | `quảnLýKháchHàngToolStripMenuItem` | 🟩 Hiện | 🟩 Hiện | 🟥 Ẩn |
| **Quản lý Khuyến Mại** | `quảnLýKhuyếnMạiToolStripMenuItem` | 🟩 Hiện | 🟥 Ẩn | 🟥 Ẩn |
| **Thống kê Doanh số** | `itemthongke` | 🟩 Hiện | 🟥 Ẩn | 🟥 Ẩn |
| **Báo cáo Tồn Kho** | `itemBCTK` | 🟩 Hiện | 🟥 Ẩn | 🟩 Hiện |

*Chú thích:* 
* 🟩 **Hiện**: Quyền được phép nhìn thấy và tương tác trực tiếp với Menu.
* 🟥 **Ẩn**: Menu bị ẩn hoàn toàn khỏi màn hình của người dùng (`Visible = false`).

---

## 📝 3. MÔ TẢ CHI TIẾT TỪNG VAI TRÒ (ROLE DETAILS)

### 🥇 Vai trò 1: Quản lý (Admin - `q = 1`)
* **Quyền hạn**: Kiểm soát tối cao toàn bộ hệ thống.
* **Chức năng**: Xem và chỉnh sửa tài khoản đăng nhập (`itemQLTK`), chấm công/lương nhân sự (`itemQLNS`), thiết lập danh mục mặt hàng (`itemQLMH`), xây dựng công thức pha chế (`itemQLCT`), thống kê doanh thu (`itemthongke`), và cài đặt các ưu đãi khuyến mại (`quảnLýKhuyếnMạiToolStripMenuItem`).

### 🥈 Vai trò 2: Nhân viên (`q = 3`)
* **Quyền hạn**: Order món, pha chế, phục vụ khách hàng trực tiếp, và in hóa đơn tại quầy.
* **Chức năng**: 
  * Được phép xem và quản lý danh mục **Mặt hàng** (`itemQLMH`) và **Công thức pha chế** (`itemQLCT`) để thực hiện các quy trình pha chế đồ uống.
  * Được sử dụng các menu POS bao gồm **Quản lý bàn** (`quảnLýBànToolStripMenuItem`), **Quản lý hóa đơn** (`quảnLýHoáĐơnToolStripMenuItem`) để in hóa đơn bán cho khách, và đăng ký thành viên **Quản lý khách hàng** (`quảnLýKháchHàngToolStripMenuItem`).
* **Hạn chế**: Bị ẩn hoàn toàn khỏi các phần quản trị nhạy cảm như cấu hình tài khoản, quản lý lương nhân viên, thống kê doanh số tổng, lập phiếu nhập hàng hóa và kiểm kê tồn kho.

### 🥉 Vai trò 3: Nhân viên kho (`q = 4`)
* **Quyền hạn**: Chịu trách nhiệm nhập nguyên liệu, đối soát kho bãi và hàng bán.
* **Chức năng**: 
  * Được phép xem danh mục **Mặt hàng** (`itemQLMH`) và danh sách **Hóa đơn bán** (`quảnLýHoáĐơnToolStripMenuItem`) để phục vụ đối soát, kiểm kho, kiểm đếm sản phẩm bán ra thực tế so với phiếu nhập.
  * Sử dụng menu **Quản lý nhập hàng** (`quảnLýNhậpHàngToolStripMenuItem`) để lập phiếu nhập hàng, và **Báo cáo tồn kho** (`itemBCTK`) để cập nhật số lượng tồn thực tế.
* **Hạn chế**: Bị chặn khỏi các quy trình POS bán hàng trực tiếp (Bàn order, Khách hàng), công thức pha chế chi tiết, thống kê tài chính và quản lý tài khoản/nhân sự.

---

## 🔒 4. BẢO MẬT THÔNG TIN NGƯỜI DÙNG & GIẢI PHÁP MÃ HÓA

Hiện tại, toàn bộ 100% tài khoản trong cơ sở dữ liệu đã được mã hóa bảo mật hoàn tất. Ứng dụng áp dụng kỹ thuật **Băm mật khẩu kết hợp muối ngẫu nhiên (Password Hashing with Salt)**. Mật khẩu gốc sẽ đi qua một hàm băm mật mã và lưu kết quả (Hash) vào database. Khi đăng nhập, hệ thống so sánh mã băm chứ không so sánh mật khẩu gốc.

### 📚 Thư viện đề xuất sử dụng trong C# .NET

#### **Lựa chọn 1: Thư viện BCrypt.Net-Next (Khuyên dùng)**
* **Mô tả**: Đây là thư viện mã nguồn mở phổ biến và an toàn nhất hiện nay cho việc băm mật khẩu trên nền tảng .NET. BCrypt có cơ chế sinh muối ngẫu nhiên (salt) tự động và có tham số "Work Factor" để tăng độ khó, chống lại các cuộc tấn công Brute-force hoặc Dictionary hiệu quả.
* **Cách cài đặt**: Cài đặt thông qua NuGet Package Manager:
  ```bash
  Install-Package BCrypt.Net-Next
  ```
* **Mã code triển khai mẫu**:
  ```csharp
  using BCrypt.Net;

  // 1. Khi Đăng ký / Đổi mật khẩu: Băm mật khẩu để lưu vào database
  string plainPassword = txtmk.Text;
  string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);
  // Lưu chuỗi 'hashedPassword' vào cột MK trong bảng QLTK

  // 2. Khi Đăng nhập: Kiểm tra mật khẩu nhập vào với chuỗi băm trong CSDL
  string inputPassword = txtmk.Text;
  string storedHash = ...; // Lấy chuỗi băm từ DB
  bool isValid = BCrypt.Net.BCrypt.Verify(inputPassword, storedHash);

  if (isValid) {
      // Đăng nhập thành công
  } else {
      // Sai mật khẩu
  }
  ```

#### **Lựa chọn 2: Sử dụng thư viện gốc System.Security.Cryptography (PBKDF2)**
* **Mô tả**: Sử dụng thuật toán băm chuẩn công nghiệp PBKDF2 (Password-Based Key Derivation Function 2) kết hợp với thuật toán SHA-256. Giải pháp này sử dụng thư viện hệ thống có sẵn của .NET Framework, **không cần cài thêm thư viện bên ngoài**, giúp dự án nhẹ và dễ dàng phân phối.
* **Mã code triển khai mẫu**:
  ```csharp
  using System.Security.Cryptography;
  using System.Text;

  public class PasswordHasher
  {
      // Tạo muối ngẫu nhiên 16 byte
      private static byte[] GenerateSalt()
      {
          byte[] salt = new byte[16];
          using (var rng = new RNGCryptoServiceProvider())
          {
              rng.GetBytes(salt);
          }
          return salt;
      }

      // Băm mật khẩu bằng PBKDF2 (SHA256)
      public static string HashPassword(string password)
      {
          byte[] salt = GenerateSalt();
          var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
          byte[] hash = pbkdf2.GetBytes(20);

          byte[] hashBytes = new byte[36];
          Array.Copy(salt, 0, hashBytes, 0, 16);
          Array.Copy(hash, 0, hashBytes, 16, 20);

          return Convert.ToBase64String(hashBytes);
      }

      // Xác thực mật khẩu nhập vào
      public static bool VerifyPassword(string password, string storedHash)
      {
          byte[] hashBytes = Convert.Base64String(storedHash);
          byte[] salt = new byte[16];
          Array.Copy(hashBytes, 0, salt, 0, 16);

          var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
          byte[] hash = pbkdf2.GetBytes(20);

          for (int i = 0; i < 20; i++)
          {
              if (hashBytes[i + 16] != hash[i])
                  return false;
          }
          return true;
      }
  }
  ```

---

## 📜 5. CÁC QUY TẮC BẢO MẬT HỆ THỐNG CỐT LÕI (SECURITY PRINCIPLES)

Để đảm bảo vận hành hệ thống phần mềm Cửa hàng Cafe an toàn, tránh thất thoát dữ liệu và rò rỉ doanh thu, tất cả nhân sự phải tuân thủ nghiêm ngặt **5 Quy tắc bảo mật cốt lõi** dưới đây:

### 1️⃣ Quy tắc 1: Chính sách Mật khẩu Mạnh (Strong Password Policy)
* Mật khẩu của tài khoản nhân viên và đặc biệt là tài khoản Quản trị viên phải có độ dài **tối thiểu 8 ký tự**.
* Mật khẩu bắt buộc phải bao gồm tổ hợp: Chữ hoa, Chữ thường, Chữ số và ký tự đặc biệt (ví dụ: `@`, `#`, `!`, `*`).
* **Tuyệt đối cấm** đặt mật khẩu dễ đoán hoặc liên quan đến thông tin cá nhân như: ngày sinh, số điện thoại, tên của mình, `123456`, `admin123`, `cafe123`...

### 2️⃣ Quy tắc 2: Nguyên tắc Quyền hạn Tối thiểu (Principle of Least Privilege)
* Mỗi tài khoản được cấp ra chỉ được phép sở hữu các quyền hạn **vừa đủ** để thực hiện công việc được giao.
* Không cấp quyền Quản lý (`Admin`) cho nhân viên thông thường dưới mọi hình thức.
* Bất kỳ sự thay đổi vai trò hoặc thuyên chuyển nhân sự giữa quầy bán lẻ, kho hàng và ban quản lý phải được cập nhật ngay lập tức trên hệ thống quản lý tài khoản để tước bỏ quyền cũ và cấp quyền mới.

### 3️⃣ Quy tắc 3: Quy tắc Phiên làm việc & Thiết bị đầu cuối (Terminal Session Safety)
* **Không chia sẻ tài khoản**: Mỗi nhân viên phải sử dụng một tài khoản cá nhân riêng biệt, tuyệt đối không dùng chung tài khoản order/thu ngân. Điều này giúp xác định chính xác trách nhiệm khi xảy ra sai sót tài chính.
* **Tự khóa màn hình khi rời quầy**: Khi rời khỏi khu vực quầy thu ngân hoặc thiết bị máy POS order, nhân viên bắt buộc phải bấm nút **Đăng xuất** hoặc **Quay lại** màn hình khóa đăng nhập để tránh việc người khác lạm dụng tài khoản order khống hoặc rút két tiền mặt.

### 4️⃣ Quy tắc 4: An toàn Dữ liệu & Kết nối Cơ sở dữ liệu (Database Security)
* Chuỗi kết nối CSDL (`Connection String`) cấu hình trong `App.config` tuyệt đối không được ghi tài khoản sa (`username=sa;password=...`) dưới dạng thô. Khuyên dùng cơ chế xác thực Windows Integrated (`Integrated Security=True`) để bảo vệ dữ liệu.
* Chỉ cho phép SQL Server lắng nghe các kết nối từ các máy tính nội bộ trong cửa hàng (Intranet), cấu hình tường lửa (Firewall) chặn tất cả các kết nối trực tiếp từ Internet vào cổng SQL Server (`port 1433`) ngoại trừ kết nối VPN bảo mật.

### 5️⃣ Quy tắc 5: Quy trình Sao lưu Định kỳ (Database Backup Policy)
* Quản trị viên hệ thống phải thiết lập lịch trình sao lưu tự động cơ sở dữ liệu `QuanLyQuanCaFe` **hằng ngày** vào cuối ca làm việc.
* File sao lưu phải được nén, đặt mật khẩu bảo vệ và lưu trữ ở một thiết bị lưu trữ vật lý độc lập (như USB, ổ cứng di động bên ngoài) hoặc đẩy lên dịch vụ đám mây (Cloud Storage) bảo mật để phòng ngừa rủi ro hỏng ổ cứng hoặc mã độc tống tiền (Ransomware).

---

## 💻 6. ĐOẠN MÃ THỰC THI PHÂN QUYỀN TRONG CƠ SỞ CODE (`hethong.cs`)

Dưới đây là đoạn mã nguồn thực thi logic phân quyền hiện hành:

```csharp
private void ApplyRolePermissions()
{
    // q: 1=Quản lý, 3=Nhân viên, 4=Nhân viên kho
    // Safe fallback: Chuyển đổi mã quyền cũ '0' hoặc '2' sang '3' (Nhân viên) để bảo mật
    if (q == 0 || q == 2)
    {
        q = 3;
    }

    if (q == 3) // Nhân viên
    {
        itemQLTK.Visible = false;
        itemQLNS.Visible = false;
        quảnLýNhậpHàngToolStripMenuItem.Visible = false;
        itemthongke.Visible = false;
        quảnLýKhuyếnMạiToolStripMenuItem.Visible = false;
        itemBCTK.Visible = false;
    }
    else if (q == 4) // Nhân viên kho
    {
        itemQLTK.Visible = false;
        itemQLNS.Visible = false;
        itemQLCT.Visible = false;
        itemthongke.Visible = false;
        quảnLýBànToolStripMenuItem.Visible = false;
        quảnLýKhuyếnMạiToolStripMenuItem.Visible = false;
        quảnLýKháchHàngToolStripMenuItem.Visible = false;
    }
}
```
