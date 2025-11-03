using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace _1150080053_tuan10
{
    public partial class th3 : Form
    {
        private NpgsqlConnection sqlCon;
        private readonly string strCon =
            "Host=localhost;Port=5432;Database=QuanLiBanSach;Username=postgres;Password=12345678";

        private string _selectedOldKey = null;

        public th3()
        {
            InitializeComponent();
            this.AcceptButton = this.btnChinhSuaThongTin;
            txtMaXB.ReadOnly = true;  
        }
        private void MoKetNoi()
        {
            if (sqlCon == null)
                sqlCon = new NpgsqlConnection(strCon);
            if (sqlCon.State == ConnectionState.Closed)
                sqlCon.Open();
        }

        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
                sqlCon.Close();
        }
        private void XoaDuLieuForm()
        {
            txtMaXB.Text = "";
            txtTenXB.Text = "";
            txtDiaChi.Text = "";
            _selectedOldKey = null;
        }

        private void HienThiDuLieu()
        {
            try
            {
                MoKetNoi();

                const string query = @"
                    SELECT ma_xb, ten_xb, dia_chi
                    FROM nha_xuat_ban
                    ORDER BY ma_xb";

                using (var da = new NpgsqlDataAdapter(query, sqlCon))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvDanhSach.DataSource = dt;

                    if (dgvDanhSach.Columns.Contains("ma_xb"))
                        dgvDanhSach.Columns["ma_xb"].HeaderText = "Mã NXB";
                    if (dgvDanhSach.Columns.Contains("ten_xb"))
                        dgvDanhSach.Columns["ten_xb"].HeaderText = "Tên NXB";
                    if (dgvDanhSach.Columns.Contains("dia_chi"))
                        dgvDanhSach.Columns["dia_chi"].HeaderText = "Địa chỉ";

                    dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvDanhSach.ReadOnly = true;
                    dgvDanhSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvDanhSach.MultiSelect = false;
                    dgvDanhSach.AllowUserToAddRows = false;
                    dgvDanhSach.RowHeadersVisible = false;
                }
            }
            finally { DongKetNoi(); }
        }
        private void th3_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
            XoaDuLieuForm();
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDanhSach.Rows[e.RowIndex];

            var ma = row.Cells["ma_xb"]?.Value?.ToString() ?? "";
            var ten = row.Cells["ten_xb"]?.Value?.ToString() ?? "";
            var dia = row.Cells["dia_chi"]?.Value?.ToString() ?? "";

            txtMaXB.Text = ma;
            txtTenXB.Text = ten;
            txtDiaChi.Text = dia;

            _selectedOldKey = ma; 
        }

        private void btnChinhSuaThongTin_Click(object sender, EventArgs e)
        {
            if (_selectedOldKey == null)
            {
                MessageBox.Show("Bạn chưa chọn dòng nào trong danh sách.");
                return;
            }
            var key = (txtMaXB.Text ?? "").Trim();
            var ten = (txtTenXB.Text ?? "").Trim();
            var dia = (txtDiaChi.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Tên NXB không được để trống!");
                txtTenXB.Focus();
                return;
            }

            try
            {
                MoKetNoi();
                using (var chk = new NpgsqlCommand(
                    "SELECT COUNT(*) FROM nha_xuat_ban WHERE btrim(ma_xb)=@ma", sqlCon))
                {
                    chk.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 10).Value = key;
                    var cnt = (long)chk.ExecuteScalar();
                    if (cnt == 0)
                    {
                        MessageBox.Show("Không tìm thấy mã cần cập nhật (ma_xb).");
                        return;
                    }
                }
                const string sql = @"
            UPDATE nha_xuat_ban
               SET ten_xb  = @ten,
                   dia_chi = @dia
             WHERE btrim(ma_xb) = @ma"; 

                using (var cmd = new NpgsqlCommand(sql, sqlCon))
                {
                    cmd.Parameters.Add("@ten", NpgsqlTypes.NpgsqlDbType.Varchar, 200).Value = ten;
                    if (string.IsNullOrWhiteSpace(dia))
                        cmd.Parameters.Add("@dia", NpgsqlTypes.NpgsqlDbType.Varchar).Value = DBNull.Value;
                    else
                        cmd.Parameters.Add("@dia", NpgsqlTypes.NpgsqlDbType.Varchar, 500).Value = dia;

                    cmd.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 10).Value = key;

                    int n = cmd.ExecuteNonQuery();
                    if (n > 0)
                    {
                        MessageBox.Show("Cập nhật thành công!");
                        HienThiDuLieu();
                    }
                    else
                    {
                        MessageBox.Show("Không có bản ghi nào được cập nhật.");
                    }
                }
            }
            catch (PostgresException pgx)
            {
                MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}", "PostgreSQL");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally { DongKetNoi(); }
        }
    }
}
