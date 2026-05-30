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
    public partial class QLPhieuNhap : Form
    {
        string strcon = DBConnect.strcon;
        SqlConnection sqlcon = null;
        SqlCommand cmd;
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();

        public void loaddata()
        {
            sqlcon = new SqlConnection(strcon);
            sqlcon.Open();
            cmd = sqlcon.CreateCommand();
            cmd.CommandText = "select hdn.MaHoaDonNhap as MaPN, hdn.NgayNhap, nv.TenNhanVien as TenNV, ncc.TenNhaCungCap as TenNCC, hdn.TongTienNhap as TongTien, hdn.MaNhanVien as MaNV, hdn.MaNhaCungCap as MaNCC from HoaDonNhap hdn left join NhanVien nv on hdn.MaNhanVien = nv.MaNhanVien left join NhaCungCap ncc on hdn.MaNhaCungCap = ncc.MaNhaCungCap";
            adapter.SelectCommand = cmd;
            table.Clear();
            adapter.Fill(table);
            dataGridView1.DataSource = table;

            if (dataGridView1.Columns.Contains("MaNV"))
                dataGridView1.Columns["MaNV"].Visible = false;
            if (dataGridView1.Columns.Contains("MaNCC"))
                dataGridView1.Columns["MaNCC"].Visible = false;

            if (dataGridView1.Columns.Contains("MaPN"))
                dataGridView1.Columns["MaPN"].HeaderText = "Mã Phiếu Nhập";
            if (dataGridView1.Columns.Contains("NgayNhap"))
                dataGridView1.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
            if (dataGridView1.Columns.Contains("TenNV"))
                dataGridView1.Columns["TenNV"].HeaderText = "Nhân Viên";
            if (dataGridView1.Columns.Contains("TenNCC"))
                dataGridView1.Columns["TenNCC"].HeaderText = "Nhà Cung Cấp";
            if (dataGridView1.Columns.Contains("TongTien"))
                dataGridView1.Columns["TongTien"].HeaderText = "Tổng Tiền";

            sqlcon.Close();
        }

        public QLPhieuNhap()
        {
            InitializeComponent();
            loaddata();
            ngay();
            DisableFields();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        void DisableFields()
        {
            mpn.Enabled = false;
            nn.Enabled = false;
            mnv.Enabled = false;
            mncc.Enabled = false;
            tt.Enabled = false;
        }

        void EnableFields()
        {
            nn.Enabled = true;
            mnv.Enabled = true;
            mncc.Enabled = true;
            tt.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(mpn.Text))
                {
                    MessageBox.Show("Vui lòng nhập Mã Phiếu Nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string query = "insert into HoaDonNhap (MaHoaDonNhap, NgayNhap, TongTienNhap, MaNhanVien, MaNhaCungCap) values('" + mpn.Text + "', '" + nn.Text + "', " + (string.IsNullOrEmpty(tt.Text) ? "0" : tt.Text) + ", '" + mnv.SelectedValue.ToString() + "', '" + mncc.SelectedValue.ToString() + "')";
                DBConnect.updateData(query);
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                loaddata();
                DisableFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void ngay()
        {
            DateTime dt = DateTime.Now;
            nn.Text = dt.Day + "/" + dt.Month + "/" + dt.Year;
            nn.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (mnv.Enabled == false)
            {
                EnableFields();
                MessageBox.Show("Đã cho phép chỉnh sửa. Vui lòng thay đổi thông tin và nhấn 'Sửa' lần nữa để lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                try
                {
                    if (string.IsNullOrEmpty(mpn.Text))
                    {
                        MessageBox.Show("Vui lòng chọn phiếu nhập cần sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    string query = "update HoaDonNhap set MaNhanVien='" + mnv.SelectedValue.ToString() + "', MaNhaCungCap='" + mncc.SelectedValue.ToString() + "', NgayNhap='" + nn.Text + "', TongTienNhap=" + (string.IsNullOrEmpty(tt.Text) ? "0" : tt.Text) + " where MaHoaDonNhap='" + mpn.Text + "'";
                    DBConnect.updateData(query);
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();
                    DisableFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(mpn.Text))
                {
                    MessageBox.Show("Vui lòng chọn phiếu nhập cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var res = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu nhập này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                {
                    DBConnect.updateData("delete from HoaDonNhap where MaHoaDonNhap='" + mpn.Text + "'");
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();
                    DisableFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            sqlcon = new SqlConnection(strcon);
            sqlcon.Open();
            cmd = sqlcon.CreateCommand();
            cmd.CommandText = "select hdn.MaHoaDonNhap as MaPN, hdn.NgayNhap, nv.TenNhanVien as TenNV, ncc.TenNhaCungCap as TenNCC, hdn.TongTienNhap as TongTien, hdn.MaNhanVien as MaNV, hdn.MaNhaCungCap as MaNCC from HoaDonNhap hdn left join NhanVien nv on hdn.MaNhanVien = nv.MaNhanVien left join NhaCungCap ncc on hdn.MaNhaCungCap = ncc.MaNhaCungCap where hdn.MaHoaDonNhap ='" + timkiem.Text + "'";
            adapter.SelectCommand = cmd;
            table.Clear();
            adapter.Fill(table);
            dataGridView1.DataSource = table;
            sqlcon.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            mpn.ResetText();
            mpn.Enabled = true;
            ngay();
            mnv.SelectedIndex = -1;
            mncc.SelectedIndex = -1;
            tt.ResetText();
            
            EnableFields();
            mpn.Enabled = true;

            sqlcon = new SqlConnection(strcon);
            sqlcon.Open();
            cmd = sqlcon.CreateCommand();
            cmd.CommandText = "select hdn.MaHoaDonNhap as MaPN, hdn.NgayNhap, nv.TenNhanVien as TenNV, ncc.TenNhaCungCap as TenNCC, hdn.TongTienNhap as TongTien, hdn.MaNhanVien as MaNV, hdn.MaNhaCungCap as MaNCC from HoaDonNhap hdn left join NhanVien nv on hdn.MaNhanVien = nv.MaNhanVien left join NhaCungCap ncc on hdn.MaNhaCungCap = ncc.MaNhaCungCap";
            adapter.SelectCommand = cmd;
            table.Clear();
            adapter.Fill(table);
            dataGridView1.DataSource = table;
            sqlcon.Close();
        }

        public static string mapn;
        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            mpn.Text = dataGridView1.CurrentRow.Cells["MaPN"].Value.ToString();
            mapn = mpn.Text;
            mpn.Enabled = false;
            nn.Text = dataGridView1.CurrentRow.Cells["NgayNhap"].Value.ToString();
            
            if (dataGridView1.CurrentRow.Cells["MaNV"].Value != null)
                mnv.SelectedValue = dataGridView1.CurrentRow.Cells["MaNV"].Value.ToString();
            if (dataGridView1.CurrentRow.Cells["MaNCC"].Value != null)
                mncc.SelectedValue = dataGridView1.CurrentRow.Cells["MaNCC"].Value.ToString();

            tt.Text = dataGridView1.CurrentRow.Cells["TongTien"].Value.ToString();
            DisableFields();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            hethong ht = new hethong();
            ht.Show();
            this.Close();
        }

        private void btnchitiet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(mapn))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập từ danh sách trước khi xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ChiTietPN ct = new ChiTietPN(this);
            ct.ShowDialog();
            loaddata();
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            btnchitiet_Click(sender, e);
        }

        private void QLPhieuNhap_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    SqlDataAdapter da = new SqlDataAdapter("select MaNhanVien, TenNhanVien from NhanVien", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    mnv.DataSource = dt;
                    mnv.DisplayMember = "TenNhanVien";
                    mnv.ValueMember = "MaNhanVien";

                    SqlDataAdapter da2 = new SqlDataAdapter("select MaNhaCungCap, TenNhaCungCap from NhaCungCap", conn);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);
                    mncc.DataSource = dt2;
                    mncc.DisplayMember = "TenNhaCungCap";
                    mncc.ValueMember = "MaNhaCungCap";
                }
                DisableFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
