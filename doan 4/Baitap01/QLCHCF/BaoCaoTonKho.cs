using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLCHCF
{
    public partial class BaoCaoTonKho : Form
    {
        private string strcon = DBConnect.strcon;

        public BaoCaoTonKho()
        {
            InitializeComponent();
            StyleForm();
            CreateProcedureIfNotExist();
        }

        private void BaoCaoTonKho_Load(object sender, EventArgs e)
        {
            // Set current month and year
            cbThang.Text = DateTime.Now.Month.ToString();
            txtNam.Text = DateTime.Now.Year.ToString();

            // Load initial report
            LoadReportData();

            // Disable editing inputs initially
            SetEditingEnabled(false);
        }

        private void StyleForm()
        {
            Color beigeBg = Color.FromArgb(245, 240, 235);
            Color darkEspresso = Color.FromArgb(90, 65, 50);
            Color brownLabel = Color.FromArgb(100, 75, 60);
            Color creamyInput = Color.FromArgb(252, 250, 248);

            this.BackColor = beigeBg;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

            // Titles & Labels
            labelTitle.ForeColor = darkEspresso;
            labelTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelMonth.ForeColor = brownLabel;
            labelMonth.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelYear.ForeColor = brownLabel;
            labelYear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // GroupBoxes
            groupBoxDetail.BackColor = beigeBg;
            groupBoxDetail.ForeColor = darkEspresso;
            groupBoxDetail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxActions.BackColor = beigeBg;
            groupBoxActions.ForeColor = darkEspresso;
            groupBoxActions.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // Inputs
            txtMaNL.BackColor = creamyInput;
            txtMaNL.BorderStyle = BorderStyle.FixedSingle;
            txtMaNL.ForeColor = Color.FromArgb(60, 45, 35);
            txtTenNL.BackColor = creamyInput;
            txtTenNL.BorderStyle = BorderStyle.FixedSingle;
            txtTenNL.ForeColor = Color.FromArgb(60, 45, 35);
            txtDVT.BackColor = creamyInput;
            txtDVT.BorderStyle = BorderStyle.FixedSingle;
            txtDVT.ForeColor = Color.FromArgb(60, 45, 35);
            txtConLai.BackColor = creamyInput;
            txtConLai.BorderStyle = BorderStyle.FixedSingle;
            txtConLai.ForeColor = Color.FromArgb(60, 45, 35);
            txtNam.BackColor = creamyInput;
            txtNam.BorderStyle = BorderStyle.FixedSingle;
            txtNam.ForeColor = Color.FromArgb(60, 45, 35);

            // Labels inside GroupBox
            lblMaNL.ForeColor = brownLabel;
            lblMaNL.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenNL.ForeColor = brownLabel;
            lblTenNL.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDVT.ForeColor = brownLabel;
            lblDVT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHSD.ForeColor = brownLabel;
            lblHSD.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConLai.ForeColor = brownLabel;
            lblConLai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // GridView Styling
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 245, 242);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.GridColor = Color.FromArgb(230, 220, 210);
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(120, 90, 70);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Buttons styling
            StyleButton(btnFilter, Color.FromArgb(120, 90, 70));
            StyleButton(btnSua, Color.FromArgb(185, 135, 95));
            StyleButton(btnXoa, Color.FromArgb(180, 80, 70));
            StyleButton(btnLuu, Color.FromArgb(120, 90, 70));
            StyleButton(btnLamMoi, Color.FromArgb(160, 150, 140));
            StyleButton(btnExport, Color.FromArgb(90, 65, 50));
            StyleButton(btnThoat, Color.FromArgb(160, 150, 140));

            // TabControl Styling
            tabControl1.BackColor = beigeBg;
            tabPageGrid.BackColor = Color.White;
            tabPageChart.BackColor = Color.White;

            // Chart styling
            chart1.BackColor = Color.FromArgb(252, 250, 248);
            chart1.ChartAreas[0].BackColor = Color.White;
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(235, 230, 225);
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(235, 230, 225);
            chart1.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
            chart1.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);
            chart1.ChartAreas[0].AxisX.Interval = 1; // Force display of every product label
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45; // Slant X-axis labels by 45 degrees for perfect readability
            chart1.Legends[0].Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            chart1.Legends[0].ForeColor = Color.FromArgb(90, 65, 50);
            chart1.Legends[0].BackColor = Color.Transparent;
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

        private void SetEditingEnabled(bool enabled)
        {
            txtMaNL.Enabled = false; // Always read-only
            txtTenNL.Enabled = enabled;
            txtDVT.Enabled = enabled;
            dtpHanSuDung.Enabled = enabled;
            txtConLai.Enabled = enabled;
        }

        private void CreateProcedureIfNotExist()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    // Always recreate to ensure the latest corrected stored procedure definition is applied
                    string dropSql = "IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetBaoCaoTonKho]') AND type in (N'P', N'PC')) DROP PROCEDURE sp_GetBaoCaoTonKho";
                    using (SqlCommand dropCmd = new SqlCommand(dropSql, conn))
                    {
                        dropCmd.ExecuteNonQuery();
                    }

                    string createSql = @"
CREATE PROCEDURE sp_GetBaoCaoTonKho
    @Thang VARCHAR(2),
    @Nam VARCHAR(4)
AS
BEGIN
    SELECT 
        nl.MaNguyenLieu AS [Mã nguyên liệu],
        nl.TenNguyenLieu AS [Tên nguyên liệu],
        nl.DonViTinh AS [Đơn vị tính],
        nl.HanSuDung AS [Hạn sử dụng],
        ISNULL(I.SoLuongNhap, 0) AS [Số lượng nhập],
        ISNULL(U.SoLuongDung, 0) AS [Đã sử dụng],
        (ISNULL(I.SoLuongNhap, 0) - ISNULL(U.SoLuongDung, 0)) AS [Còn lại]
    FROM NguyenLieu nl
    LEFT JOIN (
        SELECT cthdn.MaNguyenLieu, SUM(cthdn.SoLuong) AS SoLuongNhap
        FROM ChiTietHoaDonNhap cthdn
        JOIN HoaDonNhap hdn ON cthdn.MaHoaDonNhap = hdn.MaHoaDonNhap
        WHERE hdn.NgayNhap LIKE '%/' + @Thang + '/' + @Nam + '%'
           OR hdn.NgayNhap LIKE '%/0' + @Thang + '/' + @Nam + '%'
        GROUP BY cthdn.MaNguyenLieu
    ) I ON nl.MaNguyenLieu = I.MaNguyenLieu
    LEFT JOIN (
        SELECT ctct.MaNguyenLieu, SUM(cthdb.SoLuong * ctct.DinhLuong) AS SoLuongDung
        FROM ChiTietHoaDonBan cthdb
        JOIN HoaDonBan hdb ON cthdb.MaHoaDonBan = hdb.MaHoaDonBan
        JOIN SanPham sp ON cthdb.MaSanPham = sp.MaSanPham
        JOIN ChiTietCongThuc ctct ON sp.MaCongThuc = ctct.MaCongThuc
        WHERE hdb.NgayLap LIKE '%/' + @Thang + '/' + @Nam + '%'
           OR hdb.NgayLap LIKE '%/0' + @Thang + '/' + @Nam + '%'
        GROUP BY ctct.MaNguyenLieu
    ) U ON nl.MaNguyenLieu = U.MaNguyenLieu;
END;";
                    using (SqlCommand createCmd = new SqlCommand(createSql, conn))
                    {
                        createCmd.ExecuteNonQuery();
                    }

                    // Self-healing: Correct any non-unicode units of measure currently stored in the database
                    string fixDataSql = @"
UPDATE NguyenLieu SET DonViTinh = N'hộp' WHERE MaNguyenLieu IN ('NL02', 'NL09') AND DonViTinh NOT LIKE N'%hộp%';
UPDATE NguyenLieu SET DonViTinh = N'lít' WHERE MaNguyenLieu = 'NL03' AND DonViTinh NOT LIKE N'%lít%';";
                    using (SqlCommand fixCmd = new SqlCommand(fixDataSql, conn))
                    {
                        fixCmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tự động cấu hình Stored Procedure: " + ex.Message, "Cảnh báo hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadReportData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_GetBaoCaoTonKho", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Thang", cbThang.Text.Trim());
                        cmd.Parameters.AddWithValue("@Nam", txtNam.Text.Trim());

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridView1.DataSource = dt;
                            PopulateChart(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo tồn kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbThang.Text) || string.IsNullOrEmpty(txtNam.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tháng và Năm để lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadReportData();
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells[0].Value != null)
            {
                txtMaNL.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                txtTenNL.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtDVT.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();

                object dateVal = dataGridView1.CurrentRow.Cells[3].Value;
                if (dateVal != DBNull.Value && dateVal != null && DateTime.TryParse(dateVal.ToString(), out DateTime hsd))
                {
                    dtpHanSuDung.Value = hsd;
                }
                else
                {
                    dtpHanSuDung.Value = DateTime.Now;
                }

                txtConLai.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();

                // Keep inputs disabled until "Sửa" is pressed
                SetEditingEnabled(false);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNL.Text))
            {
                MessageBox.Show("Vui lòng chọn một nguyên liệu từ danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetEditingEnabled(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNL.Text))
            {
                MessageBox.Show("Chưa chọn nguyên liệu để lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtTenNL.Text) || string.IsNullOrEmpty(txtDVT.Text) || string.IsNullOrEmpty(txtConLai.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ các thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtConLai.Text, out decimal sl))
            {
                MessageBox.Show("Số lượng còn lại phải là một số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    string sql = "UPDATE NguyenLieu SET TenNguyenLieu = @Ten, DonViTinh = @DVT, HanSuDung = @HSD, SoLuongHienCo = @ConLai WHERE MaNguyenLieu = @Ma";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ten", txtTenNL.Text.Trim());
                        cmd.Parameters.AddWithValue("@DVT", txtDVT.Text.Trim());
                        cmd.Parameters.AddWithValue("@HSD", dtpHanSuDung.Value);
                        cmd.Parameters.AddWithValue("@ConLai", sl);
                        cmd.Parameters.AddWithValue("@Ma", txtMaNL.Text.Trim());

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Cập nhật thông tin nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            SetEditingEnabled(false);
                            LoadReportData();
                        }
                        else
                        {
                            MessageBox.Show("Không thể tìm thấy nguyên liệu để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật nguyên liệu: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNL.Text))
            {
                MessageBox.Show("Vui lòng chọn một nguyên liệu từ danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nguyên liệu '" + txtTenNL.Text + "' (" + txtMaNL.Text + ") khỏi hệ thống?\nHành động này có thể gây lỗi liên kết nếu nguyên liệu này đang có trong phiếu nhập hoặc công thức!",
                "Xác nhận xóa nguyên liệu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(strcon))
                    {
                        conn.Open();
                        string sql = "DELETE FROM NguyenLieu WHERE MaNguyenLieu = @Ma";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Ma", txtMaNL.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Đã xóa nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetDetailForm();
                    LoadReportData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa nguyên liệu: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cbThang.Text = DateTime.Now.Month.ToString();
            txtNam.Text = DateTime.Now.Year.ToString();
            ResetDetailForm();
            LoadReportData();
        }

        private void ResetDetailForm()
        {
            txtMaNL.Text = "";
            txtTenNL.Text = "";
            txtDVT.Text = "";
            dtpHanSuDung.Value = DateTime.Now;
            txtConLai.Text = "";
            SetEditingEnabled(false);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                sfd.Title = "Xuất báo cáo tồn kho";
                sfd.FileName = "BaoCaoTonKho_Thang" + cbThang.Text + "_" + txtNam.Text + ".csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    // Include Byte Order Mark (BOM) to support Vietnamese characters in Excel
                    sb.Append("\uFEFF");

                    // Build headers
                    for (int i = 0; i < dataGridView1.Columns.Count; i++)
                    {
                        sb.Append(dataGridView1.Columns[i].HeaderText + (i == dataGridView1.Columns.Count - 1 ? "" : ","));
                    }
                    sb.AppendLine();

                    // Build rows
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridView1.Columns.Count; j++)
                        {
                            string cellVal = dataGridView1.Rows[i].Cells[j].Value?.ToString() ?? "";
                            // Sanitize cell contents
                            if (cellVal.Contains(",") || cellVal.Contains("\"") || cellVal.Contains("\n"))
                            {
                                cellVal = "\"" + cellVal.Replace("\"", "\"\"") + "\"";
                            }
                            sb.Append(cellVal + (j == dataGridView1.Columns.Count - 1 ? "" : ","));
                        }
                        sb.AppendLine();
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Form ht = Application.OpenForms["hethong"];
            if (ht != null)
            {
                ht.Show();
            }
            else
            {
                hethong newHt = new hethong();
                newHt.Show();
            }
            this.Close();
        }

        private void PopulateChart(DataTable dt)
        {
            try
            {
                chart1.Series["Tồn kho"].Points.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    string tenNL = row["Tên nguyên liệu"]?.ToString() ?? "";
                    
                    // Cap labels if they are too long for nice layout
                    if (tenNL.Length > 15)
                    {
                        tenNL = tenNL.Substring(0, 12) + "...";
                    }

                    double ton = Convert.ToDouble(row["Còn lại"] != DBNull.Value ? row["Còn lại"] : 0);

                    chart1.Series["Tồn kho"].Points.AddXY(tenNL, ton);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi vẽ biểu đồ tồn kho: " + ex.Message, "Lỗi biểu đồ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
