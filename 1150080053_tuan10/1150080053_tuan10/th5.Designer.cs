using System.Windows.Forms;

namespace _1150080053_tuan10
{
    partial class th5
    {
        private System.ComponentModel.IContainer components = null;

        // ROOT
        private TabControl tabMain;

        // TAB 1: SP
        private TabPage tabSP;
        private TableLayoutPanel tlpSP;
        private GroupBox grpSPList;
        private GroupBox grpSPInfo;
        private FlowLayoutPanel barSP;

        private DataGridView dgvSP;
        private Label lblMaSP, lblTenSP, lblNgaySX, lblNgayHH, lblDonVi, lblDonGia, lblGhiChu;
        public TextBox txtMaSP, txtTenSP, txtDonVi, txtDonGia, txtGhiChu, txtSearchSP;
        public DateTimePicker dtpNgaySX, dtpNgayHH;
        public Button btnThemSP, btnSuaSP, btnXoaSP, btnTimSP;

        // TAB 2: NCC
        private TabPage tabNCC;
        private TableLayoutPanel tlpNCC;
        private GroupBox grpNCCList, grpNCCInfo;
        private FlowLayoutPanel barNCC;
        private DataGridView dgvNCC;
        private Label lblMaNCC, lblTenNCC, lblDiaChi, lblMST, lblTK, lblDT;
        public TextBox txtMaNCC, txtTenNCC, txtDiaChiNCC, txtMST, txtTK, txtDT, txtSearchNCC;
        public Button btnThemNCC, btnSuaNCC, btnXoaNCC, btnTimNCC;

        // TAB 3: HN
        private TabPage tabHN;
        private TableLayoutPanel tlpHN;
        private GroupBox grpHNList, grpHNInfo;
        private FlowLayoutPanel barHN;
        private DataGridView dgvHN;
        private Label lblSP, lblNCC, lblSL, lblDG, lblSoHD, lblNgayGH;
        public ComboBox cboSP, cboNCC;
        public NumericUpDown numSL;
        public TextBox txtDGHN, txtSoHD, txtSearchHN;
        public DateTimePicker dtpNgayGH;
        public Button btnThemHN, btnSuaHN, btnXoaHN, btnTimHN;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.tabMain = new TabControl();
            this.tabSP = new TabPage("Mặt hàng");
            this.tabNCC = new TabPage("Nhà cung cấp");
            this.tabHN = new TabPage("Hàng nhập");

            // ==== Form ====
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.MinimumSize = new System.Drawing.Size(980, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý bán hàng";
            this.Load += new System.EventHandler(this.th5_Load);

            // ==== TabControl ====
            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabSP, this.tabNCC, this.tabHN });
            this.Controls.Add(this.tabMain);

            // -------------------------------------------------
            // TAB 1: SP
            // -------------------------------------------------
            this.tlpSP = new TableLayoutPanel();
            this.tlpSP.Dock = DockStyle.Fill;
            this.tlpSP.ColumnCount = 2;
            this.tlpSP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            this.tlpSP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.tlpSP.RowCount = 2;
            this.tlpSP.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpSP.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tlpSP.Padding = new Padding(10);

            this.grpSPList = new GroupBox { Text = "Danh sách mặt hàng", Dock = DockStyle.Fill };
            this.dgvSP = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.dgvSP.CellClick += new DataGridViewCellEventHandler(this.dgvSP_CellClick);
            this.grpSPList.Controls.Add(this.dgvSP);

            this.grpSPInfo = new GroupBox { Text = "Thông tin mặt hàng", Dock = DockStyle.Fill };
            var pnlSP = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            int xL = 10, xT = 140, wT = 260, h = 26, y = 10, gap = 34;
            this.lblMaSP = new Label { Text = "Mã SP:", Location = new System.Drawing.Point(xL, y + 3) };
            this.txtMaSP = new TextBox { Location = new System.Drawing.Point(xT, y), Size = new System.Drawing.Size(wT, h), MaxLength = 5 }; y += gap;

            this.lblTenSP = new Label { Text = "Tên SP:", Location = new System.Drawing.Point(xL, y + 3) };
            this.txtTenSP = new TextBox { Location = new System.Drawing.Point(xT, y), Size = new System.Drawing.Size(wT, h) }; y += gap;

            this.lblNgaySX = new Label { Text = "Ngày SX:", Location = new System.Drawing.Point(xL, y + 5) };
            this.dtpNgaySX = new DateTimePicker { Location = new System.Drawing.Point(xT, y), Size = new System.Drawing.Size(wT, h), Format = DateTimePickerFormat.Short, ShowCheckBox = true }; y += gap;

            this.lblNgayHH = new Label { Text = "Ngày HH:", Location = new System.Drawing.Point(xL, y + 5) };
            this.dtpNgayHH = new DateTimePicker { Location = new System.Drawing.Point(xT, y), Size = new System.Drawing.Size(wT, h), Format = DateTimePickerFormat.Short, ShowCheckBox = true }; y += gap;

            this.lblDonVi = new Label { Text = "Đơn vị:", Location = new System.Drawing.Point(xL, y + 3) };
            this.txtDonVi = new TextBox { Location = new System.Drawing.Point(xT, y), Size = new System.Drawing.Size(wT, h) }; y += gap;

            this.lblDonGia = new Label { Text = "Đơn giá:", Location = new System.Drawing.Point(xL, y + 3) };
            this.txtDonGia = new TextBox { Location = new System.Drawing.Point(xT, y), Size = new System.Drawing.Size(wT, h) }; y += gap;

            this.lblGhiChu = new Label { Text = "Ghi chú:", Location = new System.Drawing.Point(xL, y + 3) };
            this.txtGhiChu = new TextBox { Location = new System.Drawing.Point(xT, y), Size = new System.Drawing.Size(wT, 60), Multiline = true, ScrollBars = ScrollBars.Vertical };

            pnlSP.Controls.AddRange(new Control[] { lblMaSP, txtMaSP, lblTenSP, txtTenSP, lblNgaySX, dtpNgaySX, lblNgayHH, dtpNgayHH, lblDonVi, txtDonVi, lblDonGia, txtDonGia, lblGhiChu, txtGhiChu });
            this.grpSPInfo.Controls.Add(pnlSP);

            this.barSP = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
            this.txtSearchSP = new TextBox { Width = 260 };
            this.btnTimSP = new Button { Text = "Tìm", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnThemSP = new Button { Text = "Thêm", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnSuaSP = new Button { Text = "Sửa", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnXoaSP = new Button { Text = "Xóa", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnTimSP.Click += new System.EventHandler(this.btnTimSP_Click);
            this.btnThemSP.Click += new System.EventHandler(this.btnThemSP_Click);
            this.btnSuaSP.Click += new System.EventHandler(this.btnSuaSP_Click);
            this.btnXoaSP.Click += new System.EventHandler(this.btnXoaSP_Click);
            this.barSP.Controls.AddRange(new Control[] { txtSearchSP, btnTimSP, btnThemSP, btnSuaSP, btnXoaSP });

            this.tlpSP.Controls.Add(this.grpSPList, 0, 0);
            this.tlpSP.Controls.Add(this.grpSPInfo, 1, 0);
            this.tlpSP.Controls.Add(this.barSP, 0, 1);
            this.tlpSP.SetColumnSpan(this.barSP, 2);
            this.tabSP.Controls.Add(this.tlpSP);

            // -------------------------------------------------
            // TAB 2: NCC
            // -------------------------------------------------
            this.tlpNCC = new TableLayoutPanel();
            this.tlpNCC.Dock = DockStyle.Fill;
            this.tlpNCC.ColumnCount = 2;
            this.tlpNCC.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            this.tlpNCC.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.tlpNCC.RowCount = 2;
            this.tlpNCC.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpNCC.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tlpNCC.Padding = new Padding(10);

            this.grpNCCList = new GroupBox { Text = "Danh sách nhà cung cấp", Dock = DockStyle.Fill };
            this.dgvNCC = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.dgvNCC.CellClick += new DataGridViewCellEventHandler(this.dgvNCC_CellClick);
            this.grpNCCList.Controls.Add(this.dgvNCC);

            this.grpNCCInfo = new GroupBox { Text = "Thông tin NCC", Dock = DockStyle.Fill };
            var pnlNCC = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            int y2 = 10;
            this.lblMaNCC = new Label { Text = "Mã NCC:", Location = new System.Drawing.Point(10, y2 + 3) };
            this.txtMaNCC = new TextBox { Location = new System.Drawing.Point(150, y2), Size = new System.Drawing.Size(260, 26), MaxLength = 5 }; y2 += 34;
            this.lblTenNCC = new Label { Text = "Tên NCC:", Location = new System.Drawing.Point(10, y2 + 3) };
            this.txtTenNCC = new TextBox { Location = new System.Drawing.Point(150, y2), Size = new System.Drawing.Size(260, 26) }; y2 += 34;
            this.lblDiaChi = new Label { Text = "Địa chỉ:", Location = new System.Drawing.Point(10, y2 + 3) };
            this.txtDiaChiNCC = new TextBox { Location = new System.Drawing.Point(150, y2), Size = new System.Drawing.Size(260, 26) }; y2 += 34;
            this.lblMST = new Label { Text = "Mã số thuế:", Location = new System.Drawing.Point(10, y2 + 3) };
            this.txtMST = new TextBox { Location = new System.Drawing.Point(150, y2), Size = new System.Drawing.Size(260, 26) }; y2 += 34;
            this.lblTK = new Label { Text = "Tài khoản:", Location = new System.Drawing.Point(10, y2 + 3) };
            this.txtTK = new TextBox { Location = new System.Drawing.Point(150, y2), Size = new System.Drawing.Size(260, 26) }; y2 += 34;
            this.lblDT = new Label { Text = "Điện thoại:", Location = new System.Drawing.Point(10, y2 + 3) };
            this.txtDT = new TextBox { Location = new System.Drawing.Point(150, y2), Size = new System.Drawing.Size(260, 26) };
            pnlNCC.Controls.AddRange(new Control[] { lblMaNCC, txtMaNCC, lblTenNCC, txtTenNCC, lblDiaChi, txtDiaChiNCC, lblMST, txtMST, lblTK, txtTK, lblDT, txtDT });
            this.grpNCCInfo.Controls.Add(pnlNCC);

            this.barNCC = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
            this.txtSearchNCC = new TextBox { Width = 260 };
            this.btnTimNCC = new Button { Text = "Tìm", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnThemNCC = new Button { Text = "Thêm", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnSuaNCC = new Button { Text = "Sửa", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnXoaNCC = new Button { Text = "Xóa", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnTimNCC.Click += new System.EventHandler(this.btnTimNCC_Click);
            this.btnThemNCC.Click += new System.EventHandler(this.btnThemNCC_Click);
            this.btnSuaNCC.Click += new System.EventHandler(this.btnSuaNCC_Click);
            this.btnXoaNCC.Click += new System.EventHandler(this.btnXoaNCC_Click);
            this.barNCC.Controls.AddRange(new Control[] { txtSearchNCC, btnTimNCC, btnThemNCC, btnSuaNCC, btnXoaNCC });

            this.tlpNCC.Controls.Add(this.grpNCCList, 0, 0);
            this.tlpNCC.Controls.Add(this.grpNCCInfo, 1, 0);
            this.tlpNCC.Controls.Add(this.barNCC, 0, 1);
            this.tlpNCC.SetColumnSpan(this.barNCC, 2);
            this.tabNCC.Controls.Add(this.tlpNCC);

            // -------------------------------------------------
            // TAB 3: HÀNG NHẬP
            // -------------------------------------------------
            this.tlpHN = new TableLayoutPanel();
            this.tlpHN.Dock = DockStyle.Fill;
            this.tlpHN.ColumnCount = 2;
            this.tlpHN.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            this.tlpHN.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.tlpHN.RowCount = 2;
            this.tlpHN.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpHN.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.tlpHN.Padding = new Padding(10);

            this.grpHNList = new GroupBox { Text = "Danh sách hàng nhập", Dock = DockStyle.Fill };
            this.dgvHN = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.dgvHN.CellClick += new DataGridViewCellEventHandler(this.dgvHN_CellClick);
            this.grpHNList.Controls.Add(this.dgvHN);

            this.grpHNInfo = new GroupBox { Text = "Phiếu nhập", Dock = DockStyle.Fill };
            var pnlHN = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            int y3 = 10;
            this.lblSP = new Label { Text = "Sản phẩm:", Location = new System.Drawing.Point(10, y3 + 3) };
            this.cboSP = new ComboBox { Location = new System.Drawing.Point(150, y3), Size = new System.Drawing.Size(260, 26), DropDownStyle = ComboBoxStyle.DropDownList }; y3 += 34;
            this.lblNCC = new Label { Text = "Nhà CC:", Location = new System.Drawing.Point(10, y3 + 3) };
            this.cboNCC = new ComboBox { Location = new System.Drawing.Point(150, y3), Size = new System.Drawing.Size(260, 26), DropDownStyle = ComboBoxStyle.DropDownList }; y3 += 34;
            this.lblSL = new Label { Text = "Số lượng:", Location = new System.Drawing.Point(10, y3 + 3) };
            this.numSL = new NumericUpDown { Location = new System.Drawing.Point(150, y3), Size = new System.Drawing.Size(120, 26), Minimum = 1, Maximum = 1000000, Value = 1 }; y3 += 34;
            this.lblDG = new Label { Text = "Đơn giá:", Location = new System.Drawing.Point(10, y3 + 3) };
            this.txtDGHN = new TextBox { Location = new System.Drawing.Point(150, y3), Size = new System.Drawing.Size(260, 26) }; y3 += 34;
            this.lblSoHD = new Label { Text = "Số HĐ:", Location = new System.Drawing.Point(10, y3 + 3) };
            this.txtSoHD = new TextBox { Location = new System.Drawing.Point(150, y3), Size = new System.Drawing.Size(260, 26) }; y3 += 34;
            this.lblNgayGH = new Label { Text = "Ngày giao:", Location = new System.Drawing.Point(10, y3 + 5) };
            this.dtpNgayGH = new DateTimePicker { Location = new System.Drawing.Point(150, y3), Size = new System.Drawing.Size(260, 26), Format = DateTimePickerFormat.Short };

            pnlHN.Controls.AddRange(new Control[] { lblSP, cboSP, lblNCC, cboNCC, lblSL, numSL, lblDG, txtDGHN, lblSoHD, txtSoHD, lblNgayGH, dtpNgayGH });
            this.grpHNInfo.Controls.Add(pnlHN);

            this.barHN = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
            this.txtSearchHN = new TextBox { Width = 260 };
            this.btnTimHN = new Button { Text = "Tìm", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnThemHN = new Button { Text = "Thêm", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnSuaHN = new Button { Text = "Sửa", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnXoaHN = new Button { Text = "Xóa", AutoSize = true, Padding = new Padding(12, 6, 12, 6) };
            this.btnTimHN.Click += new System.EventHandler(this.btnTimHN_Click);
            this.btnThemHN.Click += new System.EventHandler(this.btnThemHN_Click);
            this.btnSuaHN.Click += new System.EventHandler(this.btnSuaHN_Click);
            this.btnXoaHN.Click += new System.EventHandler(this.btnXoaHN_Click);
            this.barHN.Controls.AddRange(new Control[] { txtSearchHN, btnTimHN, btnThemHN, btnSuaHN, btnXoaHN });

            this.tlpHN.Controls.Add(this.grpHNList, 0, 0);
            this.tlpHN.Controls.Add(this.grpHNInfo, 1, 0);
            this.tlpHN.Controls.Add(this.barHN, 0, 1);
            this.tlpHN.SetColumnSpan(this.barHN, 2);
            this.tabHN.Controls.Add(this.tlpHN);

            // Add all layout to tab pages
            this.tabSP.Controls.Add(this.tlpSP);
            this.tabNCC.Controls.Add(this.tlpNCC);
            this.tabHN.Controls.Add(this.tlpHN);
        }
    }
}
