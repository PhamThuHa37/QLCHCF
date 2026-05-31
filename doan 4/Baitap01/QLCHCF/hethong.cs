using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCHCF
{
    public partial class hethong : Form
    {
        public hethong()
        {
            InitializeComponent();
            ApplyRolePermissions();
        }
        int q = Login.pq;
        string nv = Login.nv;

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
        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void quảnLýHoáĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QLHD hd = new QLHD();
            hd.Show();
            this.Hide();
        }

        private void itemCC_Click(object sender, EventArgs e)
        {
            ChamCong cc = new ChamCong();
            cc.Show();
            this.Hide();
        }

        private void itemQLTK_Click(object sender, EventArgs e)
        {
            QLTK tk = new QLTK();
            tk.Show();
            this.Hide();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DoiMK dmk = new DoiMK();
            dmk.Show();
        }

        private void itemSP_Click(object sender, EventArgs e)
        {
            QLSP sp = new QLSP();
            sp.Show();
            this.Hide();
        }

        private void itemLSP_Click(object sender, EventArgs e)
        {
            QLLSP lsp = new QLLSP();
            lsp.Show();
            this.Hide();
        }

        private void itemKH_Click(object sender, EventArgs e)
        {
            QuanLyKH kh = new QuanLyKH();
            kh.Show();
            this.Hide();
        }

        private void itemNV_Click(object sender, EventArgs e)
        {
            QLNhanVien nv = new QLNhanVien();
            nv.Show();
            this.Hide();
        }

        private void itemCV_Click(object sender, EventArgs e)
        {
            ChucVu cv = new ChucVu();
            cv.Show();
            this.Hide();
        }

        private void itemNCC_Click(object sender, EventArgs e)
        {
            QLNCC ncc = new QLNCC();
            ncc.Show();
            this.Hide();
        }

        private void itemPN_Click(object sender, EventArgs e)
        {
            QLPhieuNhap pn = new QLPhieuNhap();
            pn.Show();
            this.Hide();
        }

        private void itemthongke_Click(object sender, EventArgs e)
        {
            ThongKe tk = new ThongKe();
            tk.Show();
            this.Hide();
        }

        private void quảnLýBànToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyBan qlb = new QuanLyBan();
            qlb.Show();
            this.Hide();
        }

        private void quảnLýKhuyếnMạiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyKhuyenMai qlkm = new QuanLyKhuyenMai();
            qlkm.Show();
            this.Hide();
        }

        private void itemQLCT_Click(object sender, EventArgs e)
        {
            QLCongThuc ct = new QLCongThuc();
            ct.Show();
            this.Hide();
        }

        private void itemBCTK_Click(object sender, EventArgs e)
        {
            BaoCaoTonKho bctk = new BaoCaoTonKho();
            bctk.Show();
            this.Hide();
        }
    }
}
