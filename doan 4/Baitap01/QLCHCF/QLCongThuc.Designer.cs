namespace QLCHCF
{
    partial class QLCongThuc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnLamMoiSearch = new System.Windows.Forms.Button();
            this.labelSearch = new System.Windows.Forms.Label();
            this.labelMaCT = new System.Windows.Forms.Label();
            this.labelTenCT = new System.Windows.Forms.Label();
            this.labelCacBuoc = new System.Windows.Forms.Label();
            this.txtMaCT = new System.Windows.Forms.TextBox();
            this.txtTenCT = new System.Windows.Forms.TextBox();
            this.txtCacBuoc = new System.Windows.Forms.TextBox();
            this.picProduct = new System.Windows.Forms.PictureBox();
            this.groupBoxActions = new System.Windows.Forms.GroupBox();
            this.btnXemChiTiet = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.labelMaster = new System.Windows.Forms.Label();
            this.labelDetails = new System.Windows.Forms.Label();
            this.labelImage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            this.groupBoxActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(16, 266);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(540, 310);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.Click += new System.EventHandler(this.dataGridView1_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(582, 266);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.Size = new System.Drawing.Size(540, 310);
            this.dataGridView2.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(100, 222);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(260, 22);
            this.txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(370, 220);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 28);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnLamMoiSearch
            // 
            this.btnLamMoiSearch.Location = new System.Drawing.Point(466, 220);
            this.btnLamMoiSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnLamMoiSearch.Name = "btnLamMoiSearch";
            this.btnLamMoiSearch.Size = new System.Drawing.Size(90, 28);
            this.btnLamMoiSearch.TabIndex = 4;
            this.btnLamMoiSearch.Text = "Làm mới";
            this.btnLamMoiSearch.UseVisualStyleBackColor = true;
            this.btnLamMoiSearch.Click += new System.EventHandler(this.btnLamMoiSearch_Click);
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(20, 225);
            this.labelSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(68, 16);
            this.labelSearch.TabIndex = 5;
            this.labelSearch.Text = "Bộ lọc tìm:";
            // 
            // labelMaCT
            // 
            this.labelMaCT.AutoSize = true;
            this.labelMaCT.Location = new System.Drawing.Point(20, 25);
            this.labelMaCT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMaCT.Name = "labelMaCT";
            this.labelMaCT.Size = new System.Drawing.Size(50, 16);
            this.labelMaCT.TabIndex = 6;
            this.labelMaCT.Text = "Mã CT:";
            // 
            // labelTenCT
            // 
            this.labelTenCT.AutoSize = true;
            this.labelTenCT.Location = new System.Drawing.Point(20, 68);
            this.labelTenCT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTenCT.Name = "labelTenCT";
            this.labelTenCT.Size = new System.Drawing.Size(55, 16);
            this.labelTenCT.TabIndex = 7;
            this.labelTenCT.Text = "Tên CT:";
            // 
            // labelCacBuoc
            // 
            this.labelCacBuoc.AutoSize = true;
            this.labelCacBuoc.Location = new System.Drawing.Point(20, 110);
            this.labelCacBuoc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCacBuoc.Name = "labelCacBuoc";
            this.labelCacBuoc.Size = new System.Drawing.Size(66, 16);
            this.labelCacBuoc.TabIndex = 8;
            this.labelCacBuoc.Text = "Cách làm:";
            // 
            // txtMaCT
            // 
            this.txtMaCT.Location = new System.Drawing.Point(92, 22);
            this.txtMaCT.Margin = new System.Windows.Forms.Padding(4);
            this.txtMaCT.Name = "txtMaCT";
            this.txtMaCT.Size = new System.Drawing.Size(220, 22);
            this.txtMaCT.TabIndex = 9;
            // 
            // txtTenCT
            // 
            this.txtTenCT.Location = new System.Drawing.Point(92, 65);
            this.txtTenCT.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenCT.Name = "txtTenCT";
            this.txtTenCT.Size = new System.Drawing.Size(220, 22);
            this.txtTenCT.TabIndex = 10;
            // 
            // txtCacBuoc
            // 
            this.txtCacBuoc.Location = new System.Drawing.Point(92, 107);
            this.txtCacBuoc.Margin = new System.Windows.Forms.Padding(4);
            this.txtCacBuoc.Multiline = true;
            this.txtCacBuoc.Name = "txtCacBuoc";
            this.txtCacBuoc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCacBuoc.Size = new System.Drawing.Size(220, 95);
            this.txtCacBuoc.TabIndex = 11;
            // 
            // picProduct
            // 
            this.picProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProduct.Location = new System.Drawing.Point(340, 22);
            this.picProduct.Margin = new System.Windows.Forms.Padding(4);
            this.picProduct.Name = "picProduct";
            this.picProduct.Size = new System.Drawing.Size(210, 180);
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.TabIndex = 12;
            this.picProduct.TabStop = false;
            // 
            // groupBoxActions
            // 
            this.groupBoxActions.Controls.Add(this.btnXemChiTiet);
            this.groupBoxActions.Controls.Add(this.btnThem);
            this.groupBoxActions.Controls.Add(this.btnSua);
            this.groupBoxActions.Controls.Add(this.btnXoa);
            this.groupBoxActions.Controls.Add(this.btnLuu);
            this.groupBoxActions.Controls.Add(this.btnLamMoi);
            this.groupBoxActions.Location = new System.Drawing.Point(582, 16);
            this.groupBoxActions.Margin = new System.Windows.Forms.Padding(4);
            this.groupBoxActions.Name = "groupBoxActions";
            this.groupBoxActions.Padding = new System.Windows.Forms.Padding(4);
            this.groupBoxActions.Size = new System.Drawing.Size(540, 186);
            this.groupBoxActions.TabIndex = 13;
            this.groupBoxActions.TabStop = false;
            this.groupBoxActions.Text = "Thao tác";
            // 
            // btnXemChiTiet
            // 
            this.btnXemChiTiet.Location = new System.Drawing.Point(24, 40);
            this.btnXemChiTiet.Margin = new System.Windows.Forms.Padding(4);
            this.btnXemChiTiet.Name = "btnXemChiTiet";
            this.btnXemChiTiet.Size = new System.Drawing.Size(140, 42);
            this.btnXemChiTiet.TabIndex = 0;
            this.btnXemChiTiet.Text = "Xem chi tiết";
            this.btnXemChiTiet.UseVisualStyleBackColor = true;
            this.btnXemChiTiet.Click += new System.EventHandler(this.btnXemChiTiet_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(200, 40);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(140, 42);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(376, 40);
            this.btnSua.Margin = new System.Windows.Forms.Padding(4);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(140, 42);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(24, 110);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(140, 42);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new System.Drawing.Point(200, 110);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(140, 42);
            this.btnLuu.TabIndex = 4;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(376, 110);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(4);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(140, 42);
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(1002, 594);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(120, 36);
            this.btnThoat.TabIndex = 14;
            this.btnThoat.Text = "Quay lại";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // labelMaster
            // 
            this.labelMaster.AutoSize = true;
            this.labelMaster.Location = new System.Drawing.Point(20, 246);
            this.labelMaster.Name = "labelMaster";
            this.labelMaster.Size = new System.Drawing.Size(131, 16);
            this.labelMaster.TabIndex = 15;
            this.labelMaster.Text = "Danh sách công thức";
            // 
            // labelDetails
            // 
            this.labelDetails.AutoSize = true;
            this.labelDetails.Location = new System.Drawing.Point(582, 246);
            this.labelDetails.Name = "labelDetails";
            this.labelDetails.Size = new System.Drawing.Size(117, 16);
            this.labelDetails.TabIndex = 16;
            this.labelDetails.Text = "Chi tiết nguyên liệu";
            // 
            // labelImage
            // 
            this.labelImage.AutoSize = true;
            this.labelImage.Location = new System.Drawing.Point(340, 3);
            this.labelImage.Name = "labelImage";
            this.labelImage.Size = new System.Drawing.Size(92, 16);
            this.labelImage.TabIndex = 17;
            this.labelImage.Text = "Ảnh sản phẩm";
            // 
            // QLCongThuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1142, 646);
            this.Controls.Add(this.labelImage);
            this.Controls.Add(this.labelDetails);
            this.Controls.Add(this.labelMaster);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.groupBoxActions);
            this.Controls.Add(this.picProduct);
            this.Controls.Add(this.txtCacBuoc);
            this.Controls.Add(this.txtTenCT);
            this.Controls.Add(this.txtMaCT);
            this.Controls.Add(this.labelCacBuoc);
            this.Controls.Add(this.labelTenCT);
            this.Controls.Add(this.labelMaCT);
            this.Controls.Add(this.labelSearch);
            this.Controls.Add(this.btnLamMoiSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QLCongThuc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý công thức pha chế";
            this.Load += new System.EventHandler(this.QLCongThuc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            this.groupBoxActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnLamMoiSearch;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.Label labelMaCT;
        private System.Windows.Forms.Label labelTenCT;
        private System.Windows.Forms.Label labelCacBuoc;
        private System.Windows.Forms.TextBox txtMaCT;
        private System.Windows.Forms.TextBox txtTenCT;
        private System.Windows.Forms.TextBox txtCacBuoc;
        private System.Windows.Forms.PictureBox picProduct;
        private System.Windows.Forms.GroupBox groupBoxActions;
        private System.Windows.Forms.Button btnXemChiTiet;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Label labelMaster;
        private System.Windows.Forms.Label labelDetails;
        private System.Windows.Forms.Label labelImage;
    }
}
