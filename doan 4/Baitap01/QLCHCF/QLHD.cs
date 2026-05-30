using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLCHCF
{
    public partial class QLHD : Form
    {
        string strcon = DBConnect.strcon;
        SqlConnection sqlcon = null;
        SqlCommand cmd;
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();

        public QLHD()
        {
            InitializeComponent();
            StyleForm(); // Áp dụng giao diện Nâu - Be và bộ điều khiển trạng thái
            LoadData();
        }

        private void StyleForm()
        {
            // Màu sắc thương hiệu Nâu - Be
            this.BackColor = Color.FromArgb(245, 240, 235);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

            label1.ForeColor = Color.FromArgb(90, 65, 50);
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            label1.Text = "QUẢN LÝ HÓA ĐƠN";
            label1.Location = new Point(16, 10);
            label1.Size = new Size(960, 40);
            label1.TextAlign = ContentAlignment.MiddleCenter;

            // Thiết lập phong cách thiết kế chuyên nghiệp cho toàn bộ controls
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    if (btn == btnquaylai)
                        btn.BackColor = Color.FromArgb(180, 75, 75);
                    else if (btn == btnLuu)
                        btn.BackColor = Color.FromArgb(90, 135, 100); // Sage Green
                    else if (btn == btnSua)
                        btn.BackColor = Color.FromArgb(185, 135, 95); // Amber Wood
                    else
                        btn.BackColor = Color.FromArgb(120, 90, 70); // Rich Espresso
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.FromArgb(248, 246, 244);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.ForeColor = Color.FromArgb(60, 45, 35);
                }
                else if (ctrl is ComboBox cbo)
                {
                    cbo.BackColor = Color.FromArgb(248, 246, 244);
                    cbo.ForeColor = Color.FromArgb(60, 45, 35);
                    cbo.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is Label lbl && lbl != label1)
                {
                    lbl.ForeColor = Color.FromArgb(100, 75, 60);
                    lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }

            // Thiết lập Grid
            dataGridView2.BackgroundColor = Color.White;
            dataGridView2.BorderStyle = BorderStyle.None;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.GridColor = Color.FromArgb(235, 230, 225);
            dataGridView2.RowTemplate.Height = 32;

            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(120, 90, 70);
            dataGridView2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            dataGridView2.DefaultCellStyle.BackColor = Color.White;
            dataGridView2.DefaultCellStyle.ForeColor = Color.FromArgb(60, 45, 35);
            dataGridView2.DefaultCellStyle.SelectionBackColor = Color.FromArgb(185, 160, 140);
            dataGridView2.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 246, 244);

            // Style cho grpStatus và các con của nó
            grpStatus.BackColor = Color.White;
            grpStatus.ForeColor = Color.FromArgb(90, 65, 50);

            lblSelected.ForeColor = Color.FromArgb(90, 65, 50);
            lblStatus.ForeColor = Color.FromArgb(120, 90, 70);

            StyleStatusButton(btnBrewing, Color.FromArgb(140, 110, 90));
            StyleStatusButton(btnComplete, Color.FromArgb(90, 120, 90));
            StyleStatusButton(btnCancel, Color.FromArgb(180, 100, 100));
            StyleStatusButton(btnRefund, Color.FromArgb(160, 120, 80));

            btnBrewing.Click += (s, e) => UpdateStatus("Đang pha chế");
            btnComplete.Click += (s, e) => UpdateStatus("Đã hoàn thành");
            btnCancel.Click += (s, e) => UpdateStatus("Đã hủy");
            btnRefund.Click += (s, e) => {
                if (string.IsNullOrEmpty(laymahd))
                {
                    MessageBox.Show("Vui lòng chọn một đơn hàng!");
                    return;
                }
                if (MessageBox.Show("Bạn có muốn thực hiện hoàn trả món/hoàn tiền cho đơn " + laymahd + " không?", "Hoàn trả món", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    UpdateStatus("Đã hủy");
                    MessageBox.Show("Đã hoàn tất thủ tục hoàn trả món và hoàn tiền cho khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            // Phân quyền trong QLHD
            if (Login.pq == 2) // Pha chế chỉ cần pha chế, hoàn thành, hủy
            {
                btnRefund.Visible = false;
                btnlhd.Visible = false; 
                btnSua.Visible = false;
                btnLuu.Visible = false;
            }
            else if (Login.pq == 4) // Kho không dùng
            {
                grpStatus.Enabled = false;
            }
        }

        private void StyleStatusButton(Button btn, Color bg)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
        }

        private void UpdateStatus(string trangThai)
        {
            if (string.IsNullOrEmpty(laymahd))
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để cập nhật trạng thái!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    string sql = "UPDATE HoaDonBan SET TrangThai = @tt WHERE MaHoaDonBan = @mahd";
                    using (SqlCommand command = new SqlCommand(sql, conn))
                    {
                        command.Parameters.AddWithValue("@tt", trangThai);
                        command.Parameters.AddWithValue("@mahd", laymahd);
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Cập nhật trạng thái đơn hàng thành công!");
                LoadData();
                lblStatus.Text = "Trạng thái: " + trangThai;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật trạng thái: " + ex.Message);
            }
        }

        private void DisableFields()
        {
            txtMaHD.Enabled = false;
            txtNgayLap.Enabled = false;
            cboNhanVien.Enabled = false;
            cboKhachHang.Enabled = false;
            cboBan.Enabled = false;
            txtTongTien.Enabled = false;
        }

        private void EnableFields()
        {
            txtNgayLap.Enabled = true;
            cboNhanVien.Enabled = true;
            cboKhachHang.Enabled = true;
            cboBan.Enabled = true;
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string sql = "select MaHoaDonBan as MaHD, MaKhachHang as MaKH, NgayLap, TongTienBan as ThanhTien, TrangThai, MaNhanVien, MaBan from HoaDonBan";
                    using (SqlDataAdapter adapt = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapt.Fill(dt);
                        dataGridView2.DataSource = dt;
                    }
                }

                // Hide internal FK columns from grid to look clean
                if (dataGridView2.Columns.Contains("MaNhanVien")) dataGridView2.Columns["MaNhanVien"].Visible = false;
                if (dataGridView2.Columns.Contains("MaBan")) dataGridView2.Columns["MaBan"].Visible = false;

                if (dataGridView2.Columns.Contains("MaHD")) dataGridView2.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
                if (dataGridView2.Columns.Contains("MaKH")) dataGridView2.Columns["MaKH"].HeaderText = "Mã Khách Hàng";
                if (dataGridView2.Columns.Contains("NgayLap")) dataGridView2.Columns["NgayLap"].HeaderText = "Ngày Lập";
                if (dataGridView2.Columns.Contains("ThanhTien")) dataGridView2.Columns["ThanhTien"].HeaderText = "Tổng Tiền";
                if (dataGridView2.Columns.Contains("TrangThai")) dataGridView2.Columns["TrangThai"].HeaderText = "Trạng Thái";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh sách hóa đơn: " + ex.Message);
            }
        }

        int taomahd()
        {
            int ma = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    string sql = "select count(*) from HoaDonBan";
                    using (SqlCommand command = new SqlCommand(sql, conn))
                    {
                        ma = (int)command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã: " + ex.Message);
            }
            return ma + 1;
        }

        private void btnlhd_Click(object sender, EventArgs e)
        {
            laymahd = "HD" + taomahd();
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    string qr = "insert into HoaDonBan(MaHoaDonBan, TrangThai, TongTienBan, MaNhanVien, MaKhachHang, MaKhuyenMai, MaBan, NgayLap) " +
                                 "values (@mahd, N'Chờ xử lý', 0, @manv, 'KH01', 'KM00', 'B01', @ngay)";
                    using (SqlCommand command = new SqlCommand(qr, conn))
                    {
                        command.Parameters.AddWithValue("@mahd", laymahd);
                        command.Parameters.AddWithValue("@manv", Login.nv ?? "NV01");
                        command.Parameters.AddWithValue("@ngay", DateTime.Now.ToString("dd/MM/yyyy"));
                        command.ExecuteNonQuery();
                    }
                }
                LoadData();
                LapHD lhd = new LapHD();
                lhd.ShowDialog();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo hóa đơn mới: " + ex.Message);
            }
        }

        private void btnquaylai_Click(object sender, EventArgs e)
        {
            hethong ht = new hethong();
            ht.Show();
            this.Close();
        }

        private void btnLM_Click(object sender, EventArgs e)
        {
            txttim.Text = "";
            LoadData();
        }

        private void btnxemchitiet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(laymahd))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xem!");
                return;
            }
            CTHD ct = new CTHD();
            ct.Show();
        }

        public static string laymahd;

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                laymahd = dataGridView2.CurrentRow.Cells["MaHD"].Value?.ToString() ?? "";
                lblSelected.Text = "Đơn chọn: " + laymahd;
                
                string trangThai = dataGridView2.CurrentRow.Cells["TrangThai"].Value?.ToString() ?? "N/A";
                lblStatus.Text = "Trạng thái: " + trangThai;

                // Điền dữ liệu vào các ô nhập ở trên
                txtMaHD.Text = laymahd;
                txtNgayLap.Text = dataGridView2.CurrentRow.Cells["NgayLap"].Value?.ToString() ?? "";
                txtTongTien.Text = dataGridView2.CurrentRow.Cells["ThanhTien"].Value?.ToString() ?? "";
                
                string maKH = dataGridView2.CurrentRow.Cells["MaKH"].Value?.ToString() ?? "";
                string maNV = dataGridView2.CurrentRow.Cells["MaNhanVien"].Value?.ToString() ?? "";
                string maBan = dataGridView2.CurrentRow.Cells["MaBan"].Value?.ToString() ?? "";

                cboKhachHang.SelectedValue = maKH;
                cboNhanVien.SelectedValue = maNV;
                cboBan.SelectedValue = maBan;

                DisableFields();
            }
        }

        private void btntim_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    string sql = "select MaHoaDonBan as MaHD, MaKhachHang as MaKH, NgayLap, TongTienBan as ThanhTien, TrangThai, MaNhanVien, MaBan from HoaDonBan where MaHoaDonBan=@tim or MaKhachHang=@tim";
                    using (SqlCommand command = new SqlCommand(sql, conn))
                    {
                        command.Parameters.AddWithValue("@tim", txttim.Text.Trim());
                        using (SqlDataAdapter adapt = new SqlDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            adapt.Fill(dt);
                            dataGridView2.DataSource = dt;
                        }
                    }
                }

                if (dataGridView2.Columns.Contains("MaNhanVien")) dataGridView2.Columns["MaNhanVien"].Visible = false;
                if (dataGridView2.Columns.Contains("MaBan")) dataGridView2.Columns["MaBan"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm hóa đơn: " + ex.Message);
            }
        }

        private void QLHD_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    // Load NhanVien
                    SqlDataAdapter daNV = new SqlDataAdapter("select MaNhanVien, TenNhanVien from NhanVien", conn);
                    DataTable dtNV = new DataTable();
                    daNV.Fill(dtNV);
                    cboNhanVien.DataSource = dtNV;
                    cboNhanVien.DisplayMember = "TenNhanVien";
                    cboNhanVien.ValueMember = "MaNhanVien";

                    // Load KhachHang
                    SqlDataAdapter daKH = new SqlDataAdapter("select MaKhachHang, TenKhachHang from KhachHang", conn);
                    DataTable dtKH = new DataTable();
                    daKH.Fill(dtKH);
                    cboKhachHang.DataSource = dtKH;
                    cboKhachHang.DisplayMember = "TenKhachHang";
                    cboKhachHang.ValueMember = "MaKhachHang";

                    // Load Ban
                    SqlDataAdapter daBan = new SqlDataAdapter("select MaBan from Ban", conn);
                    DataTable dtBan = new DataTable();
                    daBan.Fill(dtBan);
                    cboBan.DataSource = dtBan;
                    cboBan.DisplayMember = "MaBan";
                    cboBan.ValueMember = "MaBan";
                }
                DisableFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn từ danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            EnableFields();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn cần lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    string sql = "UPDATE HoaDonBan SET NgayLap = @ngay, MaNhanVien = @manv, MaKhachHang = @makh, MaBan = @maban WHERE MaHoaDonBan = @mahd";
                    using (SqlCommand command = new SqlCommand(sql, conn))
                    {
                        command.Parameters.AddWithValue("@ngay", txtNgayLap.Text.Trim());
                        command.Parameters.AddWithValue("@manv", cboNhanVien.SelectedValue?.ToString() ?? "NV01");
                        command.Parameters.AddWithValue("@makh", cboKhachHang.SelectedValue?.ToString() ?? "KH01");
                        command.Parameters.AddWithValue("@maban", cboBan.SelectedValue?.ToString() ?? "B01");
                        command.Parameters.AddWithValue("@mahd", txtMaHD.Text.Trim());
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Lưu thông tin hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DisableFields();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu hóa đơn: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
