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
    public partial class QLCongThuc : Form
    {
        string strcon = DBConnect.strcon;
        SqlConnection sqlcon = null;
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();
        bool isAdding = false;

        public QLCongThuc()
        {
            InitializeComponent();
            StyleForm();
        }

        private void QLCongThuc_Load(object sender, EventArgs e)
        {
            loaddata();
            DisableFields();
        }

        private void StyleForm()
        {
            Color beigeBg = Color.FromArgb(245, 240, 235);
            Color darkEspresso = Color.FromArgb(90, 65, 50);
            Color brownLabel = Color.FromArgb(100, 75, 60);
            Color creamyInput = Color.FromArgb(252, 250, 248);

            this.BackColor = beigeBg;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

            // Labels
            labelSearch.ForeColor = brownLabel;
            labelSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelMaCT.ForeColor = brownLabel;
            labelMaCT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTenCT.ForeColor = brownLabel;
            labelTenCT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCacBuoc.ForeColor = brownLabel;
            labelCacBuoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelMaster.ForeColor = brownLabel;
            labelMaster.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelDetails.ForeColor = brownLabel;
            labelDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelImage.ForeColor = brownLabel;
            labelImage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            // GroupBox
            groupBoxActions.BackColor = beigeBg;
            groupBoxActions.ForeColor = darkEspresso;
            groupBoxActions.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // TextBoxes
            txtMaCT.BackColor = creamyInput;
            txtMaCT.BorderStyle = BorderStyle.FixedSingle;
            txtMaCT.ForeColor = Color.FromArgb(60, 45, 35);

            txtTenCT.BackColor = creamyInput;
            txtTenCT.BorderStyle = BorderStyle.FixedSingle;
            txtTenCT.ForeColor = Color.FromArgb(60, 45, 35);

            txtCacBuoc.BackColor = creamyInput;
            txtCacBuoc.BorderStyle = BorderStyle.FixedSingle;
            txtCacBuoc.ForeColor = Color.FromArgb(60, 45, 35);

            txtSearch.BackColor = creamyInput;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.ForeColor = Color.FromArgb(60, 45, 35);

            // DataGridViews
            StyleGrid(dataGridView1);
            StyleGrid(dataGridView2);
            dataGridView2.SelectionMode = DataGridViewSelectionMode.CellSelect;

            // Buttons Styling
            StyleButton(btnSearch, Color.FromArgb(120, 90, 70));
            StyleButton(btnLamMoiSearch, Color.FromArgb(160, 150, 140));
            StyleButton(btnXemChiTiet, Color.FromArgb(90, 65, 50));
            StyleButton(btnThem, Color.FromArgb(120, 90, 70));
            StyleButton(btnSua, Color.FromArgb(185, 135, 95));
            StyleButton(btnXoa, Color.FromArgb(180, 80, 70));
            StyleButton(btnLuu, Color.FromArgb(90, 65, 50));
            StyleButton(btnLamMoi, Color.FromArgb(160, 150, 140));
            StyleButton(btnThoat, Color.FromArgb(185, 175, 165));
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

        void loaddata()
        {
            try
            {
                using (sqlcon = new SqlConnection(strcon))
                {
                    sqlcon.Open();
                    using (SqlCommand cmd = sqlcon.CreateCommand())
                    {
                        cmd.CommandText = "select MaCongThuc AS 'Mã công thức', TenCongThuc AS 'Tên công thức', CacBuocThucHien AS 'Cách làm' from CongThuc";
                        using (SqlDataAdapter adapt = new SqlDataAdapter(cmd))
                        {
                            table.Clear();
                            adapt.Fill(table);
                            dataGridView1.DataSource = table;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị danh sách công thức: " + ex.Message);
            }
        }

        private void DisableFields()
        {
            txtMaCT.Enabled = false;
            txtTenCT.Enabled = false;
            txtCacBuoc.Enabled = false;
            btnLuu.Enabled = false;

            dataGridView2.ReadOnly = true;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
        }

        private void EnableFields(bool editCode)
        {
            txtMaCT.Enabled = editCode;
            txtTenCT.Enabled = true;
            txtCacBuoc.Enabled = true;
            btnLuu.Enabled = true;

            dataGridView2.ReadOnly = false;
            dataGridView2.AllowUserToAddRows = true;
            dataGridView2.AllowUserToDeleteRows = true;
        }

        private void ClearInputs()
        {
            txtMaCT.Clear();
            txtTenCT.Clear();
            txtCacBuoc.Clear();
            picProduct.Image = null;
            dataGridView2.DataSource = null;
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            DisableFields();
            isAdding = false;

            txtMaCT.Text = dataGridView1.CurrentRow.Cells[0].Value?.ToString() ?? "";
            txtTenCT.Text = dataGridView1.CurrentRow.Cells[1].Value?.ToString() ?? "";
            txtCacBuoc.Text = dataGridView1.CurrentRow.Cells[2].Value?.ToString() ?? "";

            LoadProductImageForFormula(txtMaCT.Text);
            LoadFormulaIngredients(txtMaCT.Text);
        }

        private void LoadProductImageForFormula(string maCT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    string sql = "select HinhAnh from SanPham where MaCongThuc = @ma";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", maCT);
                        object result = cmd.ExecuteScalar();
                        string imgName = result?.ToString() ?? "";
                        DisplayProductImage(imgName);
                    }
                }
            }
            catch
            {
                picProduct.Image = null;
            }
        }

        private void DisplayProductImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
            {
                picProduct.Image = null;
                return;
            }

            string[] searchPaths = new string[]
            {
                System.IO.Path.Combine(Application.StartupPath, "Images", imageName),
                System.IO.Path.Combine(Application.StartupPath, imageName),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imageName),
                System.IO.Path.Combine(System.IO.Directory.GetParent(Application.StartupPath).Parent.FullName, "Images", imageName)
            };

            foreach (string path in searchPaths)
            {
                if (System.IO.File.Exists(path))
                {
                    try
                    {
                        using (var ms = new System.IO.MemoryStream(System.IO.File.ReadAllBytes(path)))
                        {
                            picProduct.Image = Image.FromStream(ms);
                        }
                        return;
                    }
                    catch { }
                }
            }
            picProduct.Image = null;
        }

        private void LoadFormulaIngredients(string maCT)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    string sql = "select ct.MaNguyenLieu as 'Mã NL', nl.TenNguyenLieu as 'Tên nguyên liệu', ct.DinhLuong as 'Định lượng' " +
                                 "from ChiTietCongThuc ct join NguyenLieu nl on ct.MaNguyenLieu = nl.MaNguyenLieu " +
                                 "where ct.MaCongThuc = @ma";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", maCT);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridView2.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị nguyên liệu: " + ex.Message);
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn một công thức trong bảng!");
                return;
            }
            string maCT = txtMaCT.Text;
            LoadFormulaIngredients(maCT);
            LoadProductImageForFormula(maCT);
            MessageBox.Show("Đã tải chi tiết nguyên liệu và hình ảnh sản phẩm thành công!");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ClearInputs();
            EnableFields(true);
            isAdding = true;
            txtMaCT.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn công thức cần sửa!");
                return;
            }
            EnableFields(false);
            isAdding = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn công thức cần xóa!");
                return;
            }
            string ma = txtMaCT.Text.Trim();
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa công thức " + ma + " không? Việc này sẽ xóa các chi tiết công thức liên quan.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(strcon))
                    {
                        conn.Open();
                        // 1. Delete Details
                        string sqlDetails = "delete from ChiTietCongThuc where MaCongThuc = @ma";
                        using (SqlCommand cmd = new SqlCommand(sqlDetails, conn))
                        {
                            cmd.Parameters.AddWithValue("@ma", ma);
                            cmd.ExecuteNonQuery();
                        }
                        // 2. Unlink Products
                        string sqlProducts = "update SanPham set MaCongThuc = NULL where MaCongThuc = @ma";
                        using (SqlCommand cmd = new SqlCommand(sqlProducts, conn))
                        {
                            cmd.Parameters.AddWithValue("@ma", ma);
                            cmd.ExecuteNonQuery();
                        }
                        // 3. Delete Formula
                        string sqlMaster = "delete from CongThuc where MaCongThuc = @ma";
                        using (SqlCommand cmd = new SqlCommand(sqlMaster, conn))
                        {
                            cmd.Parameters.AddWithValue("@ma", ma);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Xóa công thức thành công!");
                    loaddata();
                    ClearInputs();
                    DisableFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa công thức: " + ex.Message);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaCT.Text.Trim()) || string.IsNullOrEmpty(txtTenCT.Text.Trim()))
            {
                MessageBox.Show("Mã công thức và Tên công thức không được để trống!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            if (isAdding)
                            {
                                // Check duplicate
                                string check = "select count(*) from CongThuc where MaCongThuc = @ma";
                                using (SqlCommand cmdCheck = new SqlCommand(check, conn, trans))
                                {
                                    cmdCheck.Parameters.AddWithValue("@ma", txtMaCT.Text.Trim());
                                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                                    if (count > 0)
                                    {
                                        MessageBox.Show("Mã công thức đã tồn tại! Vui lòng chọn mã khác.");
                                        return;
                                    }
                                }

                                // Insert
                                string insert = "insert into CongThuc(MaCongThuc, TenCongThuc, CacBuocThucHien) values(@ma, @ten, @cacbuoc)";
                                using (SqlCommand cmdInsert = new SqlCommand(insert, conn, trans))
                                {
                                    cmdInsert.Parameters.AddWithValue("@ma", txtMaCT.Text.Trim());
                                    cmdInsert.Parameters.AddWithValue("@ten", txtTenCT.Text.Trim());
                                    cmdInsert.Parameters.AddWithValue("@cacbuoc", txtCacBuoc.Text.Trim());
                                    cmdInsert.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                // Update
                                string update = "update CongThuc set TenCongThuc = @ten, CacBuocThucHien = @cacbuoc where MaCongThuc = @ma";
                                using (SqlCommand cmdUpdate = new SqlCommand(update, conn, trans))
                                {
                                    cmdUpdate.Parameters.AddWithValue("@ma", txtMaCT.Text.Trim());
                                    cmdUpdate.Parameters.AddWithValue("@ten", txtTenCT.Text.Trim());
                                    cmdUpdate.Parameters.AddWithValue("@cacbuoc", txtCacBuoc.Text.Trim());
                                    cmdUpdate.ExecuteNonQuery();
                                }
                            }

                            // Save Ingredient Details from dataGridView2
                            // 1. Delete old details
                            string deleteDetails = "delete from ChiTietCongThuc where MaCongThuc = @ma";
                            using (SqlCommand cmdDel = new SqlCommand(deleteDetails, conn, trans))
                            {
                                cmdDel.Parameters.AddWithValue("@ma", txtMaCT.Text.Trim());
                                cmdDel.ExecuteNonQuery();
                            }

                            // 2. Loop through rows and insert
                            foreach (DataGridViewRow row in dataGridView2.Rows)
                            {
                                if (row.IsNewRow) continue;
                                object cellMaNL = row.Cells[0].Value;
                                object cellDinhLuong = row.Cells[2].Value;

                                if (cellMaNL == null || string.IsNullOrEmpty(cellMaNL.ToString().Trim())) continue;

                                string maNL = cellMaNL.ToString().Trim();
                                double dl = 0;
                                if (cellDinhLuong != null)
                                {
                                    double.TryParse(cellDinhLuong.ToString(), out dl);
                                }

                                // Validate if MaNguyenLieu actually exists in database to maintain referential integrity
                                string checkNL = "select count(*) from NguyenLieu where MaNguyenLieu = @maNL";
                                using (SqlCommand cmdCheckNL = new SqlCommand(checkNL, conn, trans))
                                {
                                    cmdCheckNL.Parameters.AddWithValue("@maNL", maNL);
                                    int countNL = Convert.ToInt32(cmdCheckNL.ExecuteScalar());
                                    if (countNL == 0)
                                    {
                                        throw new Exception("Mã nguyên liệu '" + maNL + "' không tồn tại trong danh mục Nguyên Liệu!");
                                    }
                                }

                                string insertDetail = "insert into ChiTietCongThuc(MaCongThuc, MaNguyenLieu, DinhLuong) values(@maCT, @maNL, @dl)";
                                using (SqlCommand cmdIns = new SqlCommand(insertDetail, conn, trans))
                                {
                                    cmdIns.Parameters.AddWithValue("@maCT", txtMaCT.Text.Trim());
                                    cmdIns.Parameters.AddWithValue("@maNL", maNL);
                                    cmdIns.Parameters.AddWithValue("@dl", dl);
                                    cmdIns.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();
                            MessageBox.Show(isAdding ? "Thêm mới công thức thành công!" : "Cập nhật thông tin công thức và chi tiết nguyên liệu thành công!");
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            throw ex;
                        }
                    }
                }
                loaddata();
                DisableFields();
                LoadFormulaIngredients(txtMaCT.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu trữ dữ liệu: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            loaddata();
            ClearInputs();
            DisableFields();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string safeTim = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(safeTim))
            {
                loaddata();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    conn.Open();
                    string sql = "select MaCongThuc AS 'Mã công thức', TenCongThuc AS 'Tên công thức', CacBuocThucHien AS 'Cách làm' " +
                                 "from CongThuc " +
                                 "where MaCongThuc = @tim or TenCongThuc like @timLike";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@tim", safeTim);
                        cmd.Parameters.AddWithValue("@timLike", "%" + safeTim + "%");
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnLamMoiSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            loaddata();
        }

        private void btnThoat_Click(object sender, EventArgs e)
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
