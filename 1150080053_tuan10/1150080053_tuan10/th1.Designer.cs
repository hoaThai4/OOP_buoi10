namespace _1150080053_tuan10
{
    partial class th1   // đúng chính tả, đúng chữ thường/hoa
    {
        private System.Windows.Forms.Button btnHienThi;
        private System.Windows.Forms.DataGridView dgvDanhSach;

        private void InitializeComponent()
        {
            this.btnHienThi = new System.Windows.Forms.Button();
            this.dgvDanhSach = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            this.SuspendLayout();
            // 
            // btnHienThi
            // 
            this.btnHienThi.Location = new System.Drawing.Point(67, 12);
            this.btnHienThi.Name = "btnHienThi";
            this.btnHienThi.Size = new System.Drawing.Size(612, 51);
            this.btnHienThi.TabIndex = 0;
            this.btnHienThi.Text = "Hiển thị danh sách";
            this.btnHienThi.Click += new System.EventHandler(this.btnHienThi_Click);
            // 
            // dgvDanhSach
            // 
            this.dgvDanhSach.ColumnHeadersHeight = 29;
            this.dgvDanhSach.Location = new System.Drawing.Point(13, 69);
            this.dgvDanhSach.Name = "dgvDanhSach";
            this.dgvDanhSach.RowHeadersWidth = 51;
            this.dgvDanhSach.Size = new System.Drawing.Size(720, 150);
            this.dgvDanhSach.TabIndex = 1;
            // 
            // th1
            // 
            this.ClientSize = new System.Drawing.Size(745, 253);
            this.Controls.Add(this.btnHienThi);
            this.Controls.Add(this.dgvDanhSach);
            this.Name = "th1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.th1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            this.ResumeLayout(false);

        }

    }
}
