namespace _1150080053_tuan10
{
    partial class th4
    {
        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvDanhSach;
        private System.Windows.Forms.FlowLayoutPanel bottomBar;
        private System.Windows.Forms.Button btnXoaDuLieu;

        private void InitializeComponent()
        {
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            this.bottomBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnXoaDuLieu = new System.Windows.Forms.Button();

            this.root.SuspendLayout();
            this.grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.SuspendLayout();

            // ==== Form (vừa phải, không maximize) ====
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(980, 560);      // kích thước vừa
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Xóa dữ liệu trong database";
            this.Load += new System.EventHandler(this.th4_Load);
            // KHÔNG set WindowState = Maximized

            // ==== Root layout: Title (Auto) / List (Fill) / Bottom (Auto) ====
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.RowCount = 3;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));   // Title mỏng
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F)); // Lưới chiếm hết
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));   // Thanh nút mỏng
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Padding = new System.Windows.Forms.Padding(8);   // padding nhỏ để lưới to

            // ==== Title (mỏng) ====
            this.lblTitle.Text = "Xóa dữ liệu trong database";
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);  // khoảng cách nhỏ

            // ==== Group: Danh sách chiếm tối đa ====
            this.grpList.Text = "Danh sách nhà xuất bản";
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpList.Padding = new System.Windows.Forms.Padding(6); // viền mỏng
            this.grpList.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);

            // DataGridView: fill tối đa vùng trung tâm
            this.dgvDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSach.AllowUserToAddRows = false;
            this.dgvDanhSach.AllowUserToDeleteRows = false;
            this.dgvDanhSach.ReadOnly = true;
            this.dgvDanhSach.RowHeadersVisible = false;
            this.dgvDanhSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSach.MultiSelect = false;
            this.dgvDanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhSach.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgvDanhSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSach_CellClick);
            this.grpList.Controls.Add(this.dgvDanhSach);

            // ==== Thanh nút dưới (mỏng gọn, trái) ====
            this.bottomBar.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.bottomBar.WrapContents = false;
            this.bottomBar.AutoSize = true;
            this.bottomBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.bottomBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bottomBar.Margin = new System.Windows.Forms.Padding(0);

            this.btnXoaDuLieu.Text = "Xóa dữ liệu";
            this.btnXoaDuLieu.AutoSize = true;
            this.btnXoaDuLieu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnXoaDuLieu.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6); // nút gọn
            this.btnXoaDuLieu.Margin = new System.Windows.Forms.Padding(0);
            this.btnXoaDuLieu.Click += new System.EventHandler(this.btnXoaDuLieu_Click);

            this.bottomBar.Controls.Add(this.btnXoaDuLieu);

            // ==== Add vào root ====
            this.root.Controls.Add(this.lblTitle, 0, 0);
            this.root.Controls.Add(this.grpList, 0, 1);
            this.root.Controls.Add(this.bottomBar, 0, 2);

            // ==== Add vào Form ====
            this.Controls.Add(this.root);

            this.root.ResumeLayout(false);
            this.root.PerformLayout();
            this.grpList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
