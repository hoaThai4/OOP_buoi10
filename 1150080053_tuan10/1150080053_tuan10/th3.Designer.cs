namespace _1150080053_tuan10
{
    partial class th3
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.GroupBox grpEdit;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtMaXB;
        private System.Windows.Forms.TextBox txtTenXB;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Button btnChinhSuaThongTin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            this.grpEdit = new System.Windows.Forms.GroupBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtMaXB = new System.Windows.Forms.TextBox();
            this.txtTenXB = new System.Windows.Forms.TextBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.btnChinhSuaThongTin = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();

            this.tableLayoutPanel1.SuspendLayout();
            this.grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.grpEdit.SuspendLayout();
            this.SuspendLayout();

            // ===== Form =====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ClientSize = new System.Drawing.Size(880, 460);
            this.MinimumSize = new System.Drawing.Size(780, 450);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chỉnh sửa thông tin dữ liệu";
            this.Load += new System.EventHandler(this.th3_Load);

            // ===== Title =====
            this.lblTitle.Text = "Chỉnh sửa thông tin dữ liệu";
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Height = 42;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ===== TableLayoutPanel =====
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(12, 6, 12, 12);
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // ===== Group: Danh sách =====
            this.grpList.Text = "Danh sách nhà xuất bản";
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;

            // DataGridView
            this.dgvDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSach.AllowUserToAddRows = false;
            this.dgvDanhSach.AllowUserToDeleteRows = false;
            this.dgvDanhSach.ReadOnly = true;
            this.dgvDanhSach.MultiSelect = false;
            this.dgvDanhSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSach.RowHeadersVisible = false;
            this.dgvDanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSach_CellClick);

            this.grpList.Controls.Add(this.dgvDanhSach);

            // ===== Group: Chỉnh sửa thông tin =====
            this.grpEdit.Text = "Chỉnh sửa thông tin";
            this.grpEdit.Dock = System.Windows.Forms.DockStyle.Fill;

            // Label & TextBox vị trí cố định (an toàn cho Designer)
            // Mã NXB
            this.lblMa.AutoSize = true;
            this.lblMa.Text = "Mã NXB:";
            this.lblMa.Location = new System.Drawing.Point(22, 42);

            this.txtMaXB.Location = new System.Drawing.Point(120, 38);
            this.txtMaXB.Size = new System.Drawing.Size(300, 24);

            // Tên NXB
            this.lblTen.AutoSize = true;
            this.lblTen.Text = "Tên NXB:";
            this.lblTen.Location = new System.Drawing.Point(22, 78);

            this.txtTenXB.Location = new System.Drawing.Point(120, 74);
            this.txtTenXB.Size = new System.Drawing.Size(300, 24);

            // Địa chỉ
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Text = "Địa chỉ:";
            this.lblDiaChi.Location = new System.Drawing.Point(22, 114);

            this.txtDiaChi.Location = new System.Drawing.Point(120, 110);
            this.txtDiaChi.Size = new System.Drawing.Size(300, 24);

            // Button Chỉnh sửa
            this.btnChinhSuaThongTin.Text = "Chỉnh sửa thông tin";
            this.btnChinhSuaThongTin.Size = new System.Drawing.Size(160, 36);
            this.btnChinhSuaThongTin.Location = new System.Drawing.Point(120, 156);
            this.btnChinhSuaThongTin.Click += new System.EventHandler(this.btnChinhSuaThongTin_Click);

            this.grpEdit.Controls.Add(this.lblMa);
            this.grpEdit.Controls.Add(this.txtMaXB);
            this.grpEdit.Controls.Add(this.lblTen);
            this.grpEdit.Controls.Add(this.txtTenXB);
            this.grpEdit.Controls.Add(this.lblDiaChi);
            this.grpEdit.Controls.Add(this.txtDiaChi);
            this.grpEdit.Controls.Add(this.btnChinhSuaThongTin);

            // ===== Add vào TableLayout =====
            this.tableLayoutPanel1.Controls.Add(this.grpList, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpEdit, 1, 0);

            // ===== Add vào Form =====
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.lblTitle);

            this.tableLayoutPanel1.ResumeLayout(false);
            this.grpList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
