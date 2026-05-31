using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCHCF
{
    public partial class ThongKe : Form
    {
        string strcon = DBConnect.strcon;
        SqlConnection sqlcon = null;
        public ThongKe()
        {
            InitializeComponent();
            StyleForm();
            txtnamt.Enabled = false;
            cbthang.Enabled = false;
            txtnamq.Enabled = false;
            cbquy.Enabled = false;
            txtnamn.Enabled = false;
        }

        private void StyleForm()
        {
            Color beigeBg = Color.FromArgb(245, 240, 235);
            Color darkEspresso = Color.FromArgb(90, 65, 50);
            Color brownLabel = Color.FromArgb(100, 75, 60);
            Color creamyInput = Color.FromArgb(252, 250, 248);

            this.BackColor = beigeBg;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

            // Title Label
            label1.ForeColor = darkEspresso;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);

            // Labels
            label2.ForeColor = brownLabel;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = brownLabel;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = brownLabel;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = brownLabel;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = brownLabel;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.ForeColor = brownLabel;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // GroupBox
            groupBox1.BackColor = beigeBg;
            groupBox1.ForeColor = darkEspresso;
            groupBox1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // RadioButtons
            radioButton1.ForeColor = brownLabel;
            radioButton1.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            radioButton2.ForeColor = brownLabel;
            radioButton2.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            radioButton3.ForeColor = brownLabel;
            radioButton3.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // TextBoxes
            txtnamt.BackColor = creamyInput;
            txtnamt.BorderStyle = BorderStyle.FixedSingle;
            txtnamt.ForeColor = Color.FromArgb(60, 45, 35);

            txtnamq.BackColor = creamyInput;
            txtnamq.BorderStyle = BorderStyle.FixedSingle;
            txtnamq.ForeColor = Color.FromArgb(60, 45, 35);

            txtnamn.BackColor = creamyInput;
            txtnamn.BorderStyle = BorderStyle.FixedSingle;
            txtnamn.ForeColor = Color.FromArgb(60, 45, 35);

            txttt.BackColor = creamyInput;
            txttt.BorderStyle = BorderStyle.FixedSingle;
            txttt.ForeColor = Color.FromArgb(60, 45, 35);
            txttt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // ComboBoxes
            cbtimkiem.BackColor = creamyInput;
            comboBox1.BackColor = creamyInput;
            cbthang.BackColor = creamyInput;
            cbquy.BackColor = creamyInput;

            // DataGridView Styling
            StyleGrid(dataGridView1);

            // Buttons Styling
            StyleButton(btntim, Color.FromArgb(120, 90, 70));
            StyleButton(btntk, Color.FromArgb(90, 65, 50));
            StyleButton(btnthoat, Color.FromArgb(160, 150, 140));
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 245, 242);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.GridColor = Color.FromArgb(230, 220, 210);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(120, 90, 70);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowTemplate.Height = 30;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void StyleButton(Button btn, Color backColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        void loaddata(string sql)
        {
            SqlCommand cmd;
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();
            sqlcon = new SqlConnection(strcon);
            sqlcon.Open();
            cmd = sqlcon.CreateCommand();
            cmd.CommandText = sql;
            adapter.SelectCommand = cmd;
            table.Clear();
            adapter.Fill(table);
            dataGridView1.DataSource = table;
            sqlcon.Close();
            double tt = 0;
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                tt = tt + Convert.ToDouble(dataGridView1.Rows[i].Cells[2].Value);
            }
            txttt.Text = tt.ToString();
        }
        int ktrb=0;
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked.Equals(true))
            {
                txtnamt.Enabled = true;
                cbthang.Enabled = true;
                ktrb = 1;
            }
            else
            {
                txtnamt.Enabled = false;
                cbthang.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked.Equals(true))
            {
                txtnamq.Enabled = true;
                cbquy.Enabled = true;
                ktrb = 2;
            }
            else
            {
                txtnamq.Enabled = false;
                cbquy.Enabled = false;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked.Equals(true))
            {
                txtnamn.Enabled = true;
                ktrb = 3;
            }
            else
            {
                txtnamn.Enabled = false;
            }
        }

        private void btntk_Click(object sender, EventArgs e)
        {
            string mText = cbthang.Text.Trim();
            System.Text.RegularExpressions.Match matchThang = System.Text.RegularExpressions.Regex.Match(mText, @"\d+");
            if (matchThang.Success)
            {
                mText = matchThang.Value;
            }
            string mAlt = mText;
            if (mText.Length == 1)
            {
                mAlt = "0" + mText;
            }
            else if (mText.Length == 2 && mText.StartsWith("0"))
            {
                mAlt = mText.Substring(1);
            }

            string yQ = string.IsNullOrEmpty(txtnamq.Text) ? DateTime.Now.Year.ToString() : txtnamq.Text.Trim();
            string yT = string.IsNullOrEmpty(txtnamt.Text) ? DateTime.Now.Year.ToString() : txtnamt.Text.Trim();
            string yN = string.IsNullOrEmpty(txtnamn.Text) ? DateTime.Now.Year.ToString() : txtnamn.Text.Trim();

            string qText = cbquy.Text.Trim();
            bool isQ1 = qText == "1" || qText.Contains("1") || cbquy.SelectedIndex == 0;
            bool isQ2 = qText == "2" || qText.Contains("2") || cbquy.SelectedIndex == 1;
            bool isQ3 = qText == "3" || qText.Contains("3") || cbquy.SelectedIndex == 2;
            bool isQ4 = qText == "4" || qText.Contains("4") || cbquy.SelectedIndex == 3;

            if (kt==0)
            {
                if (ktrb==1)
                {
                    loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/" + mText + "/" + yT + "%' or hdn.NgayNhap like '%/" + mAlt + "/" + yT + "%') group by ctdn.MaNguyenLieu");
                }
                else if (ktrb==2)
                {
                    if (isQ1)
                    {
                        loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/1/" + yQ + "%' or hdn.NgayNhap like '%/01/" + yQ + "%' or hdn.NgayNhap like '%/2/" + yQ + "%' or hdn.NgayNhap like '%/02/" + yQ + "%' or hdn.NgayNhap like '%/3/" + yQ + "%' or hdn.NgayNhap like '%/03/" + yQ + "%') group by ctdn.MaNguyenLieu");
                    }
                    else if (isQ2)
                    {
                        loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/4/" + yQ + "%' or hdn.NgayNhap like '%/04/" + yQ + "%' or hdn.NgayNhap like '%/5/" + yQ + "%' or hdn.NgayNhap like '%/05/" + yQ + "%' or hdn.NgayNhap like '%/6/" + yQ + "%' or hdn.NgayNhap like '%/06/" + yQ + "%') group by ctdn.MaNguyenLieu");
                    }
                    else if (isQ3)
                    {
                        loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/7/" + yQ + "%' or hdn.NgayNhap like '%/07/" + yQ + "%' or hdn.NgayNhap like '%/8/" + yQ + "%' or hdn.NgayNhap like '%/08/" + yQ + "%' or hdn.NgayNhap like '%/9/" + yQ + "%' or hdn.NgayNhap like '%/09/" + yQ + "%') group by ctdn.MaNguyenLieu");
                    }
                    else if (isQ4)
                    {
                        loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/10/" + yQ + "%' or hdn.NgayNhap like '%/11/" + yQ + "%' or hdn.NgayNhap like '%/12/" + yQ + "%') group by ctdn.MaNguyenLieu");
                    }
                    else
                    {
                        MessageBox.Show("Yêu cầu chọn quý hợp lệ (1, 2, 3, 4)!");
                    }
                }
                else if (ktrb==3)
                {
                    loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where hdn.NgayNhap like '%" + yN + "%' group by ctdn.MaNguyenLieu");
                }
                else
                {
                    MessageBox.Show("Yêu cầu chọn kiểu thống kê!");
                }
            }
            else if (kt==1)
            {
                if (ktrb == 1)
                {
                    loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/" + mText + "/" + yT + "%' or hdb.NgayLap like '%/" + mAlt + "/" + yT + "%') group by ct.MaSanPham");
                }
                else if (ktrb == 2)
                {
                    if (isQ1)
                    {
                        loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/1/" + yQ + "%' or hdb.NgayLap like '%/01/" + yQ + "%' or hdb.NgayLap like '%/2/" + yQ + "%' or hdb.NgayLap like '%/02/" + yQ + "%' or hdb.NgayLap like '%/3/" + yQ + "%' or hdb.NgayLap like '%/03/" + yQ + "%') group by ct.MaSanPham");
                    }
                    else if (isQ2)
                    {
                        loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/4/" + yQ + "%' or hdb.NgayLap like '%/04/" + yQ + "%' or hdb.NgayLap like '%/5/" + yQ + "%' or hdb.NgayLap like '%/05/" + yQ + "%' or hdb.NgayLap like '%/6/" + yQ + "%' or hdb.NgayLap like '%/06/" + yQ + "%') group by ct.MaSanPham");
                    }
                    else if (isQ3)
                    {
                        loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/7/" + yQ + "%' or hdb.NgayLap like '%/07/" + yQ + "%' or hdb.NgayLap like '%/8/" + yQ + "%' or hdb.NgayLap like '%/08/" + yQ + "%' or hdb.NgayLap like '%/9/" + yQ + "%' or hdb.NgayLap like '%/09/" + yQ + "%') group by ct.MaSanPham");
                    }
                    else if (isQ4)
                    {
                        loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/10/" + yQ + "%' or hdb.NgayLap like '%/11/" + yQ + "%' or hdb.NgayLap like '%/12/" + yQ + "%') group by ct.MaSanPham");
                    }
                    else
                    {
                        MessageBox.Show("Yêu cầu chọn quý hợp lệ (1, 2, 3, 4)!");
                    }
                }
                else if (ktrb == 3)
                {
                    loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where hdb.NgayLap like '%" + yN + "%' group by ct.MaSanPham");
                }
                else
                {
                    MessageBox.Show("Yêu cầu chọn kiểu thống kê!");
                }
            }
            else
            {
                MessageBox.Show("Yêu cầu chọn loại thống kê!");
            }
        }

        private void btntim_Click(object sender, EventArgs e)
        {
            string mText = cbthang.Text.Trim();
            System.Text.RegularExpressions.Match matchThang = System.Text.RegularExpressions.Regex.Match(mText, @"\d+");
            if (matchThang.Success)
            {
                mText = matchThang.Value;
            }
            string mAlt = mText;
            if (mText.Length == 1)
            {
                mAlt = "0" + mText;
            }
            else if (mText.Length == 2 && mText.StartsWith("0"))
            {
                mAlt = mText.Substring(1);
            }

            string yQ = string.IsNullOrEmpty(txtnamq.Text) ? DateTime.Now.Year.ToString() : txtnamq.Text.Trim();
            string yT = string.IsNullOrEmpty(txtnamt.Text) ? DateTime.Now.Year.ToString() : txtnamt.Text.Trim();
            string yN = string.IsNullOrEmpty(txtnamn.Text) ? DateTime.Now.Year.ToString() : txtnamn.Text.Trim();

            string qText = cbquy.Text.Trim();
            bool isQ1 = qText == "1" || qText.Contains("1") || cbquy.SelectedIndex == 0;
            bool isQ2 = qText == "2" || qText.Contains("2") || cbquy.SelectedIndex == 1;
            bool isQ3 = qText == "3" || qText.Contains("3") || cbquy.SelectedIndex == 2;
            bool isQ4 = qText == "4" || qText.Contains("4") || cbquy.SelectedIndex == 3;

            if (kt == 0)
            {
                if (ktrb == 1)
                {
                    loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/" + mText + "/" + yT + "%' or hdn.NgayNhap like '%/" + mAlt + "/" + yT + "%') and ctdn.MaNguyenLieu ='" + cbtimkiem.Text + "' group by ctdn.MaNguyenLieu");
                }
                else if (ktrb == 2)
                {
                    if (isQ1)
                    {
                        loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/1/" + yQ + "%' or hdn.NgayNhap like '%/01/" + yQ + "%' or hdn.NgayNhap like '%/2/" + yQ + "%' or hdn.NgayNhap like '%/02/" + yQ + "%' or hdn.NgayNhap like '%/3/" + yQ + "%' or hdn.NgayNhap like '%/03/" + yQ + "%') and ctdn.MaNguyenLieu ='" + cbtimkiem.Text + "' group by ctdn.MaNguyenLieu");
                    }
                    else if (isQ2)
                    {
                        loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/4/" + yQ + "%' or hdn.NgayNhap like '%/04/" + yQ + "%' or hdn.NgayNhap like '%/5/" + yQ + "%' or hdn.NgayNhap like '%/05/" + yQ + "%' or hdn.NgayNhap like '%/6/" + yQ + "%' or hdn.NgayNhap like '%/06/" + yQ + "%') and ctdn.MaNguyenLieu ='" + cbtimkiem.Text + "' group by ctdn.MaNguyenLieu");
                    }
                    else if (isQ3)
                    {
                        loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/7/" + yQ + "%' or hdn.NgayNhap like '%/07/" + yQ + "%' or hdn.NgayNhap like '%/8/" + yQ + "%' or hdn.NgayNhap like '%/08/" + yQ + "%' or hdn.NgayNhap like '%/9/" + yQ + "%' or hdn.NgayNhap like '%/09/" + yQ + "%') and ctdn.MaNguyenLieu ='" + cbtimkiem.Text + "' group by ctdn.MaNguyenLieu");
                    }
                    else if (isQ4)
                    {
                        loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where (hdn.NgayNhap like '%/10/" + yQ + "%' or hdn.NgayNhap like '%/11/" + yQ + "%' or hdn.NgayNhap like '%/12/" + yQ + "%') and ctdn.MaNguyenLieu ='" + cbtimkiem.Text + "' group by ctdn.MaNguyenLieu");
                    }
                    else
                    {
                        MessageBox.Show("Yêu cầu chọn quý hợp lệ (1, 2, 3, 4)!");
                    }
                }
                else if (ktrb == 3)
                {
                    loaddata("select ctdn.MaNguyenLieu as 'Mã sản phẩm', sum(ctdn.SoLuong) as 'Số lượng', sum(ctdn.ThanhTien) as 'Đơn giá' from ChiTietHoaDonNhap ctdn join NguyenLieu nl on ctdn.MaNguyenLieu = nl.MaNguyenLieu join HoaDonNhap hdn on ctdn.MaHoaDonNhap = hdn.MaHoaDonNhap where hdn.NgayNhap like '%" + yN + "%' and ctdn.MaNguyenLieu ='" + cbtimkiem.Text + "' group by ctdn.MaNguyenLieu");
                }
                else
                {
                    MessageBox.Show("Yêu cầu chọn kiểu thống kê!");
                }
            }
            else if (kt == 1)
            {
                if (ktrb == 1)
                {
                    loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/" + mText + "/" + yT + "%' or hdb.NgayLap like '%/" + mAlt + "/" + yT + "%') and ct.MaSanPham ='" + cbtimkiem.Text + "' group by ct.MaSanPham");
                }
                else if (ktrb == 2)
                {
                    if (isQ1)
                    {
                        loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/1/" + yQ + "%' or hdb.NgayLap like '%/01/" + yQ + "%' or hdb.NgayLap like '%/2/" + yQ + "%' or hdb.NgayLap like '%/02/" + yQ + "%' or hdb.NgayLap like '%/3/" + yQ + "%' or hdb.NgayLap like '%/03/" + yQ + "%') and ct.MaSanPham ='" + cbtimkiem.Text + "' group by ct.MaSanPham");
                    }
                    else if (isQ2)
                    {
                        loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/4/" + yQ + "%' or hdb.NgayLap like '%/04/" + yQ + "%' or hdb.NgayLap like '%/5/" + yQ + "%' or hdb.NgayLap like '%/05/" + yQ + "%' or hdb.NgayLap like '%/6/" + yQ + "%' or hdb.NgayLap like '%/06/" + yQ + "%') and ct.MaSanPham ='" + cbtimkiem.Text + "' group by ct.MaSanPham");
                    }
                    else if (isQ3)
                    {
                        loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/7/" + yQ + "%' or hdb.NgayLap like '%/07/" + yQ + "%' or hdb.NgayLap like '%/8/" + yQ + "%' or hdb.NgayLap like '%/08/" + yQ + "%' or hdb.NgayLap like '%/9/" + yQ + "%' or hdb.NgayLap like '%/09/" + yQ + "%') and ct.MaSanPham ='" + cbtimkiem.Text + "' group by ct.MaSanPham");
                    }
                    else if (isQ4)
                    {
                        loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where (hdb.NgayLap like '%/10/" + yQ + "%' or hdb.NgayLap like '%/11/" + yQ + "%' or hdb.NgayLap like '%/12/" + yQ + "%') and ct.MaSanPham ='" + cbtimkiem.Text + "' group by ct.MaSanPham");
                    }
                    else
                    {
                        MessageBox.Show("Yêu cầu chọn quý hợp lệ (1, 2, 3, 4)!");
                    }
                }
                else if (ktrb == 3)
                {
                    loaddata("select ct.MaSanPham as 'Mã sản phẩm', sum(ct.SoLuong) as 'Số lượng', sum(ct.ThanhTien) as 'Đơn giá' from ChiTietHoaDonBan ct join SanPham sp on ct.MaSanPham = sp.MaSanPham join HoaDonBan hdb on ct.MaHoaDonBan = hdb.MaHoaDonBan where hdb.NgayLap like '%" + yN + "%' and ct.MaSanPham ='" + cbtimkiem.Text + "' group by ct.MaSanPham");
                }
                else
                {
                    MessageBox.Show("Yêu cầu chọn kiểu thống kê!");
                }
            }
            else
            {
                MessageBox.Show("Yêu cầu chọn loại thống kê!");
            }
        }
        int kt = 2;
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex.Equals(0))
            {
                kt = 0;
            }
            else if (comboBox1.SelectedIndex.Equals(1))
            {
                kt = 1;
            }
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    // For searching, we load product IDs from SanPham
                    SqlDataAdapter da = new SqlDataAdapter("select MaSanPham from SanPham", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbtimkiem.DataSource = dt;
                    cbtimkiem.DisplayMember = "MaSanPham";
                    cbtimkiem.ValueMember = "MaSanPham";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            hethong ht = new hethong();
            ht.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
