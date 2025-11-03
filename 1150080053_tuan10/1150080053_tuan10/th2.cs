using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace _1150080053_tuan10
{
    public partial class th2 : Form
    {
        private NpgsqlConnection sqlCon;
        private readonly string strCon =
            "Host=localhost;Port=5432;Database=QuanLiBanSach;Username=postgres;Password=12345678";

        public th2()
        {
            InitializeComponent();                 
            this.AcceptButton = this.btnThemDL;    
            if (txtMaXB != null)
            {
                txtMaXB.ReadOnly = false;
                txtMaXB.MaxLength = 10;
            }
        }

        #region Kết nối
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
        #endregion

        #region Tiện ích form
        private void XoaDuLieuForm()
        {
            txtMaXB.Text = "";
            txtTenXB.Text = "";
            txtDiaChi.Text = "";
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
                    dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvDanhSach.ReadOnly = true;
                    dgvDanhSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvDanhSach.MultiSelect = false;
                    dgvDanhSach.AllowUserToAddRows = false;
                    dgvDanhSach.RowHeadersVisible = false;
                }
            }
            finally
            {
                DongKetNoi();
            }
        }
        #endregion

        #region Events
        private void th2_Load(object sender, EventArgs e)
        {
            HienThiDuLieu();
            XoaDuLieuForm();
            txtMaXB?.Focus();
        }

        private void btnThemDL_Click(object sender, EventArgs e)
        {
            var ma = txtMaXB.Text.Trim();
            var ten = txtTenXB.Text.Trim();
            var dia = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(ma))
            {
                MessageBox.Show("Mã NXB không được trống!");
                txtMaXB.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Tên NXB không được trống!");
                txtTenXB.Focus();
                return;
            }

            try
            {
                MoKetNoi();
                using (var check = new NpgsqlCommand(
                    "SELECT 1 FROM nha_xuat_ban WHERE ma_xb = @ma LIMIT 1", sqlCon))
                {
                    check.Parameters.AddWithValue("@ma", ma);
                    var exists = check.ExecuteScalar();
                    if (exists != null)
                    {
                        MessageBox.Show("Mã NXB đã tồn tại!");
                        return;
                    }
                }
                const string insertSql = @"
                    INSERT INTO nha_xuat_ban (ma_xb, ten_xb, dia_chi)
                    VALUES (@ma, @ten, @dia)";

                using (var cmd = new NpgsqlCommand(insertSql, sqlCon))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@ten", ten);
                    if (string.IsNullOrWhiteSpace(dia))
                        cmd.Parameters.AddWithValue("@dia", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@dia", dia);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm dữ liệu thành công!");
                HienThiDuLieu();
                XoaDuLieuForm();
                txtMaXB.Focus();
            }
            catch (PostgresException pgx)
            {
                MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}", "PostgreSQL error");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                DongKetNoi();
            }
        }
        #endregion
    }
}
