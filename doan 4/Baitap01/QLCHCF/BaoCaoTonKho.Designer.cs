using System;

namespace QLCHCF
{
    partial class BaoCaoTonKho
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelMonth = new System.Windows.Forms.Label();
            this.cbThang = new System.Windows.Forms.ComboBox();
            this.labelYear = new System.Windows.Forms.Label();
            this.txtNam = new System.Windows.Forms.TextBox();
            this.btnFilter = new System.Windows.Forms.Button();
            
            // Tab Controls
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageGrid = new System.Windows.Forms.TabPage();
            this.tabPageChart = new System.Windows.Forms.TabPage();
            
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            
            // Chart components
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.groupBoxDetail = new System.Windows.Forms.GroupBox();
            this.lblMaNL = new System.Windows.Forms.Label();
            this.txtMaNL = new System.Windows.Forms.TextBox();
            this.lblTenNL = new System.Windows.Forms.Label();
            this.txtTenNL = new System.Windows.Forms.TextBox();
            this.lblDVT = new System.Windows.Forms.Label();
            this.txtDVT = new System.Windows.Forms.TextBox();
            this.lblHSD = new System.Windows.Forms.Label();
            this.dtpHanSuDung = new System.Windows.Forms.DateTimePicker();
            this.lblConLai = new System.Windows.Forms.Label();
            this.txtConLai = new System.Windows.Forms.TextBox();
            this.groupBoxActions = new System.Windows.Forms.GroupBox();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();

            this.tabControl1.SuspendLayout();
            this.tabPageGrid.SuspendLayout();
            this.tabPageChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.groupBoxDetail.SuspendLayout();
            this.groupBoxActions.SuspendLayout();
            this.SuspendLayout();

            // labelTitle
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(230, 15);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(430, 41);
            this.labelTitle.Text = "QUẢN LÝ BÁO CÁO TỒN KHO";

            // labelMonth
            this.labelMonth.AutoSize = true;
            this.labelMonth.Location = new System.Drawing.Point(30, 75);
            this.labelMonth.Name = "labelMonth";
            this.labelMonth.Size = new System.Drawing.Size(53, 20);
            this.labelMonth.Text = "Tháng:";

            // cbThang
            this.cbThang.FormattingEnabled = true;
            this.cbThang.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" });
            this.cbThang.Location = new System.Drawing.Point(90, 72);
            this.cbThang.Name = "cbThang";
            this.cbThang.Size = new System.Drawing.Size(80, 28);

            // labelYear
            this.labelYear.AutoSize = true;
            this.labelYear.Location = new System.Drawing.Point(190, 75);
            this.labelYear.Name = "labelYear";
            this.labelYear.Size = new System.Drawing.Size(45, 20);
            this.labelYear.Text = "Năm:";

            // txtNam
            this.txtNam.Location = new System.Drawing.Point(240, 72);
            this.txtNam.Name = "txtNam";
            this.txtNam.Size = new System.Drawing.Size(100, 26);

            // btnFilter
            this.btnFilter.Location = new System.Drawing.Point(360, 68);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(120, 35);
            this.btnFilter.Text = "Xem báo cáo";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);

            // tabControl1
            this.tabControl1.Controls.Add(this.tabPageGrid);
            this.tabControl1.Controls.Add(this.tabPageChart);
            this.tabControl1.Location = new System.Drawing.Point(30, 115);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(840, 235);
            this.tabControl1.TabIndex = 0;

            // tabPageGrid
            this.tabPageGrid.Controls.Add(this.dataGridView1);
            this.tabPageGrid.Location = new System.Drawing.Point(4, 25);
            this.tabPageGrid.Name = "tabPageGrid";
            this.tabPageGrid.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGrid.Size = new System.Drawing.Size(832, 206);
            this.tabPageGrid.Text = "Bảng dữ liệu";
            this.tabPageGrid.UseVisualStyleBackColor = true;

            // dataGridView1
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(820, 194);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.Click += new System.EventHandler(this.dataGridView1_Click);

            // tabPageChart
            this.tabPageChart.Controls.Add(this.chart1);
            this.tabPageChart.Location = new System.Drawing.Point(4, 25);
            this.tabPageChart.Name = "tabPageChart";
            this.tabPageChart.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageChart.Size = new System.Drawing.Size(832, 206);
            this.tabPageChart.Text = "Biểu đồ trực quan";
            this.tabPageChart.UseVisualStyleBackColor = true;

            // chart1
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(6, 6);
            this.chart1.Name = "chart1";
            
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Tồn kho";
            series1.Color = System.Drawing.Color.FromArgb(90, 135, 100); // Sage Green
            
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(820, 194);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";

            // groupBoxDetail
            this.groupBoxDetail.Controls.Add(this.lblMaNL);
            this.groupBoxDetail.Controls.Add(this.txtMaNL);
            this.groupBoxDetail.Controls.Add(this.lblTenNL);
            this.groupBoxDetail.Controls.Add(this.txtTenNL);
            this.groupBoxDetail.Controls.Add(this.lblDVT);
            this.groupBoxDetail.Controls.Add(this.txtDVT);
            this.groupBoxDetail.Controls.Add(this.lblHSD);
            this.groupBoxDetail.Controls.Add(this.dtpHanSuDung);
            this.groupBoxDetail.Controls.Add(this.lblConLai);
            this.groupBoxDetail.Controls.Add(this.txtConLai);
            this.groupBoxDetail.Location = new System.Drawing.Point(30, 360);
            this.groupBoxDetail.Name = "groupBoxDetail";
            this.groupBoxDetail.Size = new System.Drawing.Size(560, 190);
            this.groupBoxDetail.TabIndex = 1;
            this.groupBoxDetail.TabStop = false;
            this.groupBoxDetail.Text = "Chi Tiết Nguyên Liệu";

            // lblMaNL
            this.lblMaNL.AutoSize = true;
            this.lblMaNL.Location = new System.Drawing.Point(20, 35);
            this.lblMaNL.Name = "lblMaNL";
            this.lblMaNL.Size = new System.Drawing.Size(60, 20);
            this.lblMaNL.Text = "Mã NL:";

            // txtMaNL
            this.txtMaNL.Location = new System.Drawing.Point(100, 32);
            this.txtMaNL.Name = "txtMaNL";
            this.txtMaNL.Size = new System.Drawing.Size(150, 26);

            // lblTenNL
            this.lblTenNL.AutoSize = true;
            this.lblTenNL.Location = new System.Drawing.Point(20, 85);
            this.lblTenNL.Name = "lblTenNL";
            this.lblTenNL.Size = new System.Drawing.Size(62, 20);
            this.lblTenNL.Text = "Tên NL:";

            // txtTenNL
            this.txtTenNL.Location = new System.Drawing.Point(100, 82);
            this.txtTenNL.Name = "txtTenNL";
            this.txtTenNL.Size = new System.Drawing.Size(150, 26);

            // lblDVT
            this.lblDVT.AutoSize = true;
            this.lblDVT.Location = new System.Drawing.Point(20, 135);
            this.lblDVT.Name = "lblDVT";
            this.lblDVT.Size = new System.Drawing.Size(43, 20);
            this.lblDVT.Text = "ĐVT:";

            // txtDVT
            this.txtDVT.Location = new System.Drawing.Point(100, 132);
            this.txtDVT.Name = "txtDVT";
            this.txtDVT.Size = new System.Drawing.Size(150, 26);

            // lblHSD
            this.lblHSD.AutoSize = true;
            this.lblHSD.Location = new System.Drawing.Point(280, 35);
            this.lblHSD.Name = "lblHSD";
            this.lblHSD.Size = new System.Drawing.Size(107, 20);
            this.lblHSD.Text = "Hạn Sử Dụng:";

            // dtpHanSuDung
            this.dtpHanSuDung.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHanSuDung.Location = new System.Drawing.Point(390, 32);
            this.dtpHanSuDung.Name = "dtpHanSuDung";
            this.dtpHanSuDung.Size = new System.Drawing.Size(150, 26);

            // lblConLai
            this.lblConLai.AutoSize = true;
            this.lblConLai.Location = new System.Drawing.Point(280, 85);
            this.lblConLai.Name = "lblConLai";
            this.lblConLai.Size = new System.Drawing.Size(65, 20);
            this.lblConLai.Text = "Còn Lại:";

            // txtConLai
            this.txtConLai.Location = new System.Drawing.Point(390, 82);
            this.txtConLai.Name = "txtConLai";
            this.txtConLai.Size = new System.Drawing.Size(150, 26);

            // groupBoxActions
            this.groupBoxActions.Controls.Add(this.btnSua);
            this.groupBoxActions.Controls.Add(this.btnXoa);
            this.groupBoxActions.Controls.Add(this.btnLuu);
            this.groupBoxActions.Controls.Add(this.btnLamMoi);
            this.groupBoxActions.Controls.Add(this.btnExport);
            this.groupBoxActions.Location = new System.Drawing.Point(610, 360);
            this.groupBoxActions.Name = "groupBoxActions";
            this.groupBoxActions.Size = new System.Drawing.Size(260, 190);
            this.groupBoxActions.TabIndex = 2;
            this.groupBoxActions.TabStop = false;
            this.groupBoxActions.Text = "Thao Tác";

            // btnSua
            this.btnSua.Location = new System.Drawing.Point(20, 25);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 35);
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            // btnXoa
            this.btnXoa.Location = new System.Drawing.Point(140, 25);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 35);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // btnLuu
            this.btnLuu.Location = new System.Drawing.Point(20, 75);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 35);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            // btnLamMoi
            this.btnLamMoi.Location = new System.Drawing.Point(140, 75);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(100, 35);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // btnExport
            this.btnExport.Location = new System.Drawing.Point(20, 125);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(220, 45);
            this.btnExport.Text = "Xuất/In báo cáo";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // btnThoat
            this.btnThoat.Location = new System.Drawing.Point(750, 565);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(120, 35);
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);

            // BaoCaoTonKho Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 615);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.labelMonth);
            this.Controls.Add(this.cbThang);
            this.Controls.Add(this.labelYear);
            this.Controls.Add(this.txtNam);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.groupBoxDetail);
            this.Controls.Add(this.groupBoxActions);
            this.Controls.Add(this.btnThoat);
            this.Name = "BaoCaoTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo tồn kho";
            this.Load += new System.EventHandler(this.BaoCaoTonKho_Load);

            this.tabControl1.ResumeLayout(false);
            this.tabPageGrid.ResumeLayout(false);
            this.tabPageChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.groupBoxDetail.ResumeLayout(false);
            this.groupBoxDetail.PerformLayout();
            this.groupBoxActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelMonth;
        private System.Windows.Forms.ComboBox cbThang;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.TextBox txtNam;
        private System.Windows.Forms.Button btnFilter;
        
        // Tab Controls
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageGrid;
        private System.Windows.Forms.TabPage tabPageChart;
        
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        
        private System.Windows.Forms.GroupBox groupBoxDetail;
        private System.Windows.Forms.Label lblMaNL;
        private System.Windows.Forms.TextBox txtMaNL;
        private System.Windows.Forms.Label lblTenNL;
        private System.Windows.Forms.TextBox txtTenNL;
        private System.Windows.Forms.Label lblDVT;
        private System.Windows.Forms.TextBox txtDVT;
        private System.Windows.Forms.Label lblHSD;
        private System.Windows.Forms.DateTimePicker dtpHanSuDung;
        private System.Windows.Forms.Label lblConLai;
        private System.Windows.Forms.TextBox txtConLai;
        private System.Windows.Forms.GroupBox groupBoxActions;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnThoat;
    }
}
