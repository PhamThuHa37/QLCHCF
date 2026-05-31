using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLCHCF
{
    public class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cbRole;
        private ComboBox cbNhanVien;
        private Button btnRegister;
        private Button btnCancel;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblRole;
        private Label lblNhanVien;

        private string strConnect = DBConnect.strcon;

        public RegisterForm()
        {
            InitializeComponent();
            ApplyAesthetic();
            LoadNhanVien();
            LoadRoles();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cbRole = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cbNhanVien = new System.Windows.Forms.ComboBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(20, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(360, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            this.lblUsername.Location = new System.Drawing.Point(40, 90);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(120, 20);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "Tên tài khoản:";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(40, 115);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(320, 22);
            this.txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(40, 155);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(120, 20);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Mật khẩu:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(40, 180);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(320, 22);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            // 
            // lblRole
            // 
            this.lblRole.Location = new System.Drawing.Point(40, 220);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(150, 20);
            this.lblRole.TabIndex = 5;
            this.lblRole.Text = "Vai trò người dùng:";
            // 
            // cbRole
            // 
            this.cbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRole.Location = new System.Drawing.Point(40, 245);
            this.cbRole.Name = "cbRole";
            this.cbRole.Size = new System.Drawing.Size(320, 24);
            this.cbRole.TabIndex = 6;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.Location = new System.Drawing.Point(40, 285);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(150, 20);
            this.lblNhanVien.TabIndex = 7;
            this.lblNhanVien.Text = "Liên kết nhân viên:";
            // 
            // cbNhanVien
            // 
            this.cbNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNhanVien.Location = new System.Drawing.Point(40, 310);
            this.cbNhanVien.Name = "cbNhanVien";
            this.cbNhanVien.Size = new System.Drawing.Size(320, 24);
            this.cbNhanVien.TabIndex = 8;
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(40, 370);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(145, 38);
            this.btnRegister.TabIndex = 9;
            this.btnRegister.Text = "Đăng Ký";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(215, 370);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(145, 38);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Quay Lại";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // RegisterForm
            // 
            this.ClientSize = new System.Drawing.Size(402, 433);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cbRole);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.cbNhanVien);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng ký tài khoản hệ thống";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void ApplyAesthetic()
        {
            // Tông màu Nâu - Be ấm áp, sang trọng
            this.BackColor = Color.FromArgb(245, 240, 235);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

            lblTitle.ForeColor = Color.FromArgb(90, 65, 50); // Nâu Espresso đậm
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));

            Color brownLabel = Color.FromArgb(100, 75, 60);
            lblUsername.ForeColor = brownLabel;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = brownLabel;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRole.ForeColor = brownLabel;
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNhanVien.ForeColor = brownLabel;
            lblNhanVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            Color txtBg = Color.FromArgb(252, 250, 248);
            Color txtBorder = Color.FromArgb(185, 160, 140);

            txtUsername.BackColor = txtBg;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.BackColor = txtBg;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;

            cbRole.BackColor = txtBg;
            cbNhanVien.BackColor = txtBg;

            // Register Button styling
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.BackColor = Color.FromArgb(120, 90, 70); // Nâu đậm ấm áp
            btnRegister.ForeColor = Color.White;
            btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegister.Cursor = Cursors.Hand;

            // Cancel Button styling
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Color.FromArgb(185, 175, 165); // Be xám đậm
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;
        }

        private void LoadNhanVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    string sql = "SELECT MaNhanVien, TenNhanVien + ' (' + MaNhanVien + ')' AS DisplayText FROM NhanVien";
                    using (SqlDataAdapter adapt = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapt.Fill(dt);
                        cbNhanVien.DataSource = dt;
                        cbNhanVien.DisplayMember = "DisplayText";
                        cbNhanVien.ValueMember = "MaNhanVien";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách nhân viên: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRoles()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Text", typeof(string));
            dt.Columns.Add("Value", typeof(int));

            dt.Rows.Add("Quản lý (Admin)", 1);
            dt.Rows.Add("Nhân viên bán hàng", 3);
            dt.Rows.Add("Nhân viên Kho", 4);

            cbRole.DataSource = dt;
            cbRole.DisplayMember = "Text";
            cbRole.ValueMember = "Value";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string tk = txtUsername.Text.Trim();
            string mk = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(tk) || string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbRole.SelectedValue == null || cbNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ vai trò và nhân viên liên kết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int vt = (int)cbRole.SelectedValue;
            string maNV = cbNhanVien.SelectedValue.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnect))
                {
                    conn.Open();
                    // Kiểm tra xem tên tài khoản đã tồn tại chưa
                    string checkSql = "SELECT COUNT(*) FROM QLTK WHERE TK = @tk";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@tk", tk);
                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            MessageBox.Show("Tên tài khoản này đã tồn tại! Vui lòng chọn tên khác.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Thêm tài khoản mới với mật khẩu băm bảo mật
                    string insertSql = "INSERT INTO QLTK (TK, MK, VT, MaNV) VALUES (@tk, @mk, @vt, @manv)";
                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@tk", tk);
                        insertCmd.Parameters.AddWithValue("@mk", PasswordHasher.HashPassword(mk));
                        insertCmd.Parameters.AddWithValue("@vt", vt);
                        insertCmd.Parameters.AddWithValue("@manv", maNV);
                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đăng ký tài khoản hệ thống thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký tài khoản: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
