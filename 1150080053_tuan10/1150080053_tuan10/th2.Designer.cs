namespace _1150080053_tuan10
{
    partial class th2
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtMaXB;
        private System.Windows.Forms.TextBox txtTenXB;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Button btnThemDL;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtMaXB = new System.Windows.Forms.TextBox();
            this.txtTenXB = new System.Windows.Forms.TextBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.btnThemDL = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();

            // ----- Form -----
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ClientSize = new System.Drawing.Size(860, 420);
            this.MinimumSize = new System.Drawing.Size(780, 450);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nhà Xuất Bản";
            this.Load += new System.EventHandler(this.th2_Load);

            // ----- Title -----
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Text = "Thêm dữ liệu vào database";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Height = 40;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);

            // ----- TableLayoutPanel -----
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(12, 6, 12, 12);
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // ----- grpList -----
            this.grpList.Text = "Danh sách nhà xuất bản";
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;

            // DataGridView
            this.dgvDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSach.AllowUserToAddRows = false;
            this.dgvDanhSach.AllowUserToDeleteRows = false;
            this.dgvDanhSach.ReadOnly = true;
            this.dgvDanhSach.RowHeadersVisible = false;
            this.dgvDanhSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.grpList.Controls.Add(this.dgvDanhSach);

            // ----- grpInput -----
            this.grpInput.Text = "Nhập thông tin";
            this.grpInput.Dock = System.Windows.Forms.DockStyle.Fill;

            // Label & TextBox: dùng SỐ CỤ THỂ (không biến)
            // Mã NXB
            this.lblMa.AutoSize = true;
            this.lblMa.Text = "Mã NXB:";
            this.lblMa.Location = new System.Drawing.Point(20, 40);

            this.txtMaXB.Location = new System.Drawing.Point(120, 37);
            this.txtMaXB.Size = new System.Drawing.Size(280, 24);
            this.txtMaXB.ReadOnly = true;
            this.txtMaXB.TabStop = false;

            // Tên NXB
            this.lblTen.AutoSize = true;
            this.lblTen.Text = "Tên NXB:";
            this.lblTen.Location = new System.Drawing.Point(20, 75);

            this.txtTenXB.Location = new System.Drawing.Point(120, 72);
            this.txtTenXB.Size = new System.Drawing.Size(280, 24);

            // Địa chỉ
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Text = "Địa chỉ:";
            this.lblDiaChi.Location = new System.Drawing.Point(20, 110);

            this.txtDiaChi.Location = new System.Drawing.Point(120, 107);
            this.txtDiaChi.Size = new System.Drawing.Size(280, 24);

            // Button Thêm
            this.btnThemDL.Text = "Thêm dữ liệu";
            this.btnThemDL.Size = new System.Drawing.Size(140, 34);
            this.btnThemDL.Location = new System.Drawing.Point(120, 150);
            this.btnThemDL.Click += new System.EventHandler(this.btnThemDL_Click);

            // Add controls vào grpInput
            this.grpInput.Controls.Add(this.lblMa);
            this.grpInput.Controls.Add(this.txtMaXB);
            this.grpInput.Controls.Add(this.lblTen);
            this.grpInput.Controls.Add(this.txtTenXB);
            this.grpInput.Controls.Add(this.lblDiaChi);
            this.grpInput.Controls.Add(this.txtDiaChi);
            this.grpInput.Controls.Add(this.btnThemDL);

            // Add 2 group vào table
            this.tableLayoutPanel1.Controls.Add(this.grpList, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpInput, 1, 0);

            // Add vào Form
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lblTitle);
        }
    }
}
