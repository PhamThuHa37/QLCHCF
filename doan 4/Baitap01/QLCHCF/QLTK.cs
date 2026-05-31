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
    public partial class QLTK : Form
    {
        string strcon = DBConnect.strcon;
        SqlConnection sqlcon = null;
        SqlCommand cmd;
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();
        string originalPassword = "";
        void loaddata()
        {
            sqlcon = new SqlConnection(strcon);
            sqlcon.Open();
            cmd = sqlcon.CreateCommand();
            cmd.CommandText = "select * from QLTK";
            adapter.SelectCommand = cmd;
            table.Clear();
            adapter.Fill(table);
            dataGridView1.DataSource = table;
            sqlcon.Close();

            // Đặt lại tên tiêu đề cột thân thiện
            if (dataGridView1.Columns.Count >= 4)
            {
                dataGridView1.Columns[0].HeaderText = "Tài khoản";
                dataGridView1.Columns[1].HeaderText = "Mật khẩu";
                dataGridView1.Columns[2].HeaderText = "Vai trò";
                dataGridView1.Columns[3].HeaderText = "Mã nhân viên";
            }
        }
        public QLTK()
        {
            InitializeComponent();
            loaddata();
            ApplyBeigeTheme();
            dataGridView1.CellFormatting += new DataGridViewCellFormattingEventHandler(dataGridView1_CellFormatting);
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Cột chỉ số 2 là cột 'Vai trò' (VT)
            if (e.ColumnIndex == 2 && e.Value != null)
            {
                string val = e.Value.ToString();
                if (val == "1")
                {
                    e.Value = "Quản lý";
                    e.FormattingApplied = true;
                }
                else if (val == "3" || val == "0" || val == "2")
                {
                    e.Value = "Nhân viên";
                    e.FormattingApplied = true;
                }
                else if (val == "4")
                {
                    e.Value = "Nhân viên kho";
                    e.FormattingApplied = true;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            hethong ht = new hethong();
            ht.Show();
            this.Close();
        }
        
        int q;
        Boolean checktk(string tk)
        {
            sqlcon = new SqlConnection(strcon);
            sqlcon.Open();
            string qr = "select TK from QLTK where TK='" + tk + "'";
            SqlCommand command = new SqlCommand(qr, sqlcon);
            SqlDataReader dr = command.ExecuteReader();
            if (dr.HasRows)
            {
                sqlcon.Close();
                return true;
            }
            else
            {
                sqlcon.Close();
                return false;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (txttk.Text == "" || txtmk.Text == "" || cbmanv.Text == "")
                MessageBox.Show("Thông tin không được để trống!");
            else if(QAdmin.Checked == false&&QNV.Checked == false)
                MessageBox.Show("Chưa phân quyền cho tài khoản!");
            else if(txtmk.Text.Length<=6)
                MessageBox.Show("Mật khẩu phải lớn hơn 6 kí tự!");
            else
            {
                bool c = checktk(txttk.Text);
                if(c==true)
                    MessageBox.Show("Tài khoản đã tồn tại!");
                else
                {
                    if (QAdmin.Checked == true)
                        q = 1;
                    else if (QNV.Checked == true)
                        q = 0;
                    bool res = DBConnect.updateData("insert into QLTK values('" + txttk.Text + "','" + PasswordHasher.HashPassword(txtmk.Text) + "','" + q + "','" + cbmanv.Text + "')");
                    if (res)
                    {
                        MessageBox.Show("Thêm mới tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        reset();
                    }
                    loaddata();
                }
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (txttk.Enabled)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản từ danh sách dưới đây để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtmk.Enabled = true;
            cbmanv.Enabled = true;
            QAdmin.Enabled = true;
            QNV.Enabled = true;

            MessageBox.Show("Đã mở khóa chỉnh sửa cho tài khoản '" + txttk.Text + "'. Bạn hãy nhập thông tin mới và nhấn 'Lưu' để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txttk.Enabled)
            {
                button1_Click(sender, e);
            }
            else
            {
                if (!txtmk.Enabled)
                {
                    MessageBox.Show("Vui lòng nhấn nút 'Sửa' để mở khóa các trường trước khi Lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtmk.Text == "" || cbmanv.Text == "")
                    MessageBox.Show("Thông tin không được để trống!");
                else if (txtmk.Text.Length <= 6)
                    MessageBox.Show("Mật khẩu phải lớn hơn 6 kí tự!");
                else
                {
                    if (QAdmin.Checked == true)
                        q = 1;
                    else if (QNV.Checked == true)
                        q = 0;
                    string pwdToSave = txtmk.Text;
                    if (pwdToSave != originalPassword)
                    {
                        pwdToSave = PasswordHasher.HashPassword(pwdToSave);
                    }
                    bool res = DBConnect.updateData("update QLTK set MK='" + pwdToSave + "',VT='" + q + "',MaNV='" + cbmanv.Text + "' where TK='" + txttk.Text + "'");
                    if (res)
                    {
                        MessageBox.Show("Cập nhật thông tin tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        reset();
                    }
                    loaddata();
                }
            }
        }
        int index;
        string kt;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            index = dataGridView1.CurrentRow.Index;
            txttk.Text = dataGridView1.Rows[index].Cells[0].Value.ToString();
            txttk.Enabled = false;
            txtmk.Text = dataGridView1.Rows[index].Cells[1].Value.ToString();
            originalPassword = txtmk.Text;
            kt = dataGridView1.Rows[index].Cells[2].Value.ToString();
            if (kt == "1")
                QAdmin.Checked = true;
            else
                QNV.Checked = true;
            cbmanv.Text = dataGridView1.Rows[index].Cells[3].Value.ToString();

            // Disable fields until user clicks "Sửa"
            txtmk.Enabled = false;
            cbmanv.Enabled = false;
            QAdmin.Enabled = false;
            QNV.Enabled = false;
        }

        private void btnrs_Click(object sender, EventArgs e)
        {
            reset();
            loaddata();
        }
        private void reset()
        {
            txttk.Enabled = true;
            txttk.Text = "";
            txtmk.Enabled = true;
            txtmk.Text = "";
            cbmanv.Enabled = true;
            cbmanv.Text = "";
            QAdmin.Enabled = true;
            QAdmin.Checked = false;
            QNV.Enabled = true;
            QNV.Checked = false;
        }
        private void btnxoa_Click(object sender, EventArgs e)
        {
            DBConnect.updateData("delete from QLTK where TK='" + txttk.Text + "'");
            loaddata();
            reset();
        }

        private void btntim_Click(object sender, EventArgs e)
        {
            sqlcon = new SqlConnection(strcon);
            sqlcon.Open();
            cmd = sqlcon.CreateCommand();
            cmd.CommandText = "select * from QLTK where MaNV='"+txttim.Text+"' or TK like '%"+txttim.Text+"%'";
            adapter.SelectCommand = cmd;
            table.Clear();
            adapter.Fill(table);
            dataGridView1.DataSource = table;
            sqlcon.Close();
        }

        private void QLTK_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strcon))
                {
                    SqlDataAdapter da = new SqlDataAdapter("select MaNhanVien, TenNhanVien from NhanVien", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbmanv.DataSource = dt;
                    cbmanv.DisplayMember = "MaNhanVien";
                    cbmanv.ValueMember = "MaNhanVien";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ApplyBeigeTheme()
        {
            // Palette Colors
            Color bgForm = Color.FromArgb(247, 245, 240);       // Soft Cream/Beige
            Color bgGroup = Color.FromArgb(238, 233, 223);      // Latte Beige
            Color fgDark = Color.FromArgb(62, 39, 35);          // Espresso Brown (Text)
            Color btnBack = Color.FromArgb(141, 110, 99);       // Warm Milk Chocolate Brown
            Color btnFore = Color.FromArgb(255, 255, 255);      // Pure White text for contrast
            Color accentGold = Color.FromArgb(109, 76, 65);     // Dark Cocoa for primary button (Lưu)
            
            // 1. Form styling
            this.BackColor = bgForm;
            this.ForeColor = fgDark;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.Text = "Hệ thống - Quản lý tài khoản người dùng";

            // 2. GroupBox
            groupBox1.BackColor = bgGroup;
            groupBox1.ForeColor = fgDark;
            groupBox1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBox1.Text = "Thông tin & Thao tác";

            // 3. Labels
            label1.ForeColor = fgDark;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.ForeColor = fgDark;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label3.ForeColor = fgDark;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label4.ForeColor = fgDark;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // 4. RadioButtons & ComboBox & TextBoxes
            QAdmin.ForeColor = fgDark;
            QAdmin.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            QNV.ForeColor = fgDark;
            QNV.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            
            txttk.BackColor = Color.White;
            txttk.ForeColor = fgDark;
            txttk.BorderStyle = BorderStyle.FixedSingle;
            
            txtmk.BackColor = Color.White;
            txtmk.ForeColor = fgDark;
            txtmk.BorderStyle = BorderStyle.FixedSingle;
            
            txttim.BackColor = Color.White;
            txttim.ForeColor = fgDark;
            txttim.BorderStyle = BorderStyle.FixedSingle;

            cbmanv.BackColor = Color.White;
            cbmanv.ForeColor = fgDark;

            // 5. Buttons Styling
            var buttons = new List<Button> { btntao, btnsua, btnxoa, btnrs, btnthoat, btntim };
            foreach (var btn in buttons)
            {
                btn.BackColor = btnBack;
                btn.ForeColor = btnFore;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
            }

            // Style Save button extra prominent
            btnLuu.BackColor = accentGold;
            btnLuu.ForeColor = btnFore;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuu.Cursor = Cursors.Hand;

            // 6. DataGridView Styling
            dataGridView1.BackgroundColor = bgGroup;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 252, 248);
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.FromArgb(247, 245, 240);
            dataGridView1.RowsDefaultCellStyle.ForeColor = fgDark;
            dataGridView1.RowsDefaultCellStyle.SelectionBackColor = btnBack;
            dataGridView1.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = accentGold;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(224, 215, 200);
        }
    }
}
