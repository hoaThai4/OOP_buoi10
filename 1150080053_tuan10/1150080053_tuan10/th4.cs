using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace _1150080053_tuan10
{
    public partial class th4 : Form
    {
        private NpgsqlConnection sqlCon;
        private readonly string strCon =
            "Host=localhost;Port=5432;Database=QuanLiBanSach;Username=postgres;Password=12345678";

        private string _selectedKey = null;

        public th4()
        {
            InitializeComponent();
        }

        private void MoKetNoi()
        {
            if (sqlCon == null) sqlCon = new NpgsqlConnection(strCon);
            if (sqlCon.State == ConnectionState.Closed) sqlCon.Open();
        }

        private void DongKetNoi()
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open) sqlCon.Close();
        }
        private void HienThiDuLieu()
        {
            try
            {
                MoKetNoi();
                const string query = @"
                    SELECT ma_xb   AS ""Mã NXB"",
                           ten_xb  AS ""Tên NXB"",
                           dia_chi AS ""Địa chỉ""
                    FROM nha_xuat_ban
                    ORDER BY ma_xb";

                using (var da = new NpgsqlDataAdapter(query, sqlCon))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvDanhSach.DataSource = dt;
                }

                dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDanhSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDanhSach.MultiSelect = false;
                dgvDanhSach.ReadOnly = true;
                dgvDanhSach.AllowUserToAddRows = false;
                dgvDanhSach.RowHeadersVisible = false;

                _selectedKey = null;
            }
            finally { DongKetNoi(); }
        }
        private void th4_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var cell = dgvDanhSach.Rows[e.RowIndex].Cells[0].Value;
            _selectedKey = cell?.ToString()?.Trim();
        }

        private void btnXoaDuLieu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedKey))
            {
                MessageBox.Show("Bạn chưa chọn dữ liệu để xóa!");
                return;
            }

            var ask = MessageBox.Show(
                $"Bạn có chắc muốn xóa Mã NXB '{_selectedKey}'?",
                "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (ask != DialogResult.Yes) return;

            try
            {
                MoKetNoi();            
                const string deleteSql = @"DELETE FROM nha_xuat_ban WHERE btrim(ma_xb)=@ma";

                using (var cmd = new NpgsqlCommand(deleteSql, sqlCon))
                {
                    cmd.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 10).Value = _selectedKey;
                    int n = cmd.ExecuteNonQuery();

                    if (n > 0)
                    {
                        MessageBox.Show("Xóa dữ liệu thành công!");
                        HienThiDuLieu();
                    }
                    else
                    {
                        MessageBox.Show("Không có bản ghi nào bị xóa.");
                    }
                }
            }
            catch (PostgresException pgx) when (pgx.SqlState == "23503")
            {
                MessageBox.Show("Không thể xóa do còn dữ liệu liên quan (ràng buộc khóa ngoại).",
                                "PostgreSQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
