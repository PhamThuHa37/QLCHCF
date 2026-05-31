using System;
using System.Security.Cryptography;
namespace QLCHCF
{
    public static class PasswordHasher
    {
        // Băm mật khẩu sử dụng PBKDF2 (SHA-256) kết hợp muối (Salt) ngẫu nhiên.
        // Cấu hình: 12 bytes Salt + 20 bytes Hash = 32 bytes tổng cộng.
        // Độ dài chuỗi Base64 trả về là 44 ký tự, tuyệt đối an toàn dưới giới hạn VARCHAR(50) của CSDL.
        public static string HashPassword(string password)
        {
            byte[] salt = new byte[12];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(20);

                byte[] hashBytes = new byte[32];
                Array.Copy(salt, 0, hashBytes, 0, 12);
                Array.Copy(hash, 0, hashBytes, 12, 20);

                return Convert.ToBase64String(hashBytes);
            }
        }

        // Xác thực mật khẩu nhập vào có trùng khớp với chuỗi băm lưu trong CSDL hay không.
        public static bool VerifyPassword(string password, string storedHash)
        {
            try
            {
                byte[] hashBytes = Convert.FromBase64String(storedHash);
                if (hashBytes.Length != 32) return false;

                byte[] salt = new byte[12];
                Array.Copy(hashBytes, 0, salt, 0, 12);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
                {
                    byte[] hash = pbkdf2.GetBytes(20);

                    for (int i = 0; i < 20; i++)
                    {
                        if (hashBytes[i + 12] != hash[i])
                            return false;
                    }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
