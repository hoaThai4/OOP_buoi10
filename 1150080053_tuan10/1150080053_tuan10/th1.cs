using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace _1150080053_tuan10
{
    public partial class th1 : Form
    {
        private NpgsqlConnection sqlCon;
        private readonly string strCon =
            "Host=localhost;Port=5432;Database=QuanLiBanSach;Username=postgres;Password=12345678";

        public th1()
        {
            InitializeComponent(); // bắt buộc có, do Designer sinh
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

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            try
            {
                MoKetNoi();
                string sql = "SELECT * FROM nha_xuat_ban";
                var adp = new NpgsqlDataAdapter(sql, sqlCon);
                var ds = new DataSet();
                adp.Fill(ds, "tblNhaXuatBan");
                dgvDanhSach.DataSource = ds.Tables["tblNhaXuatBan"];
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

        private void th1_Load(object sender, EventArgs e)
        {

        }
    }
}
