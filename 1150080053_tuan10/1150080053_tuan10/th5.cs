using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace _1150080053_tuan10
{
    public partial class th5 : Form
    {
        // Chuỗi kết nối của bạn
        private readonly string connStr =
            "Host=localhost;Port=5432;Database=QLBanHang;Username=postgres;Password=12345678";
        private NpgsqlConnection conn;

        public th5()
        {
            InitializeComponent();
        }

        // ------------- KẾT NỐI -------------
        private void Open()
        {
            if (conn == null) conn = new NpgsqlConnection(connStr);
            if (conn.State == ConnectionState.Closed) conn.Open();
        }
        private void CloseConn()
        {
            if (conn != null && conn.State == ConnectionState.Open) conn.Close();
        }

        // ------------- FORM LOAD -------------
        private void th5_Load(object sender, EventArgs e)
        {
            // Tab 1: Mặt hàng
            LoadGridSP();

            dgvSP.ReadOnly = true;
            dgvSP.MultiSelect = false;
            dgvSP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSP.RowHeadersVisible = false;
            dgvSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Tab 2: NCC
            LoadGridNCC();
            dgvNCC.ReadOnly = true;
            dgvNCC.MultiSelect = false;
            dgvNCC.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNCC.RowHeadersVisible = false;
            dgvNCC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Tab 3: Hàng nhập
            LoadComboSP_NCC();
            LoadGridHN();
            dgvHN.ReadOnly = true;
            dgvHN.MultiSelect = false;
            dgvHN.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHN.RowHeadersVisible = false;
            dgvHN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Config ngày nullable
            dtpNgaySX.ShowCheckBox = true;
            dtpNgayHH.ShowCheckBox = true;
            dtpNgayGH.Format = DateTimePickerFormat.Short;
        }

        private void LoadGridSP(string keyword = "")
        {
            try
            {
                Open();
                string sql = @"
                    SELECT ma_sp   AS ""Mã SP"",
                           ten_sp  AS ""Tên SP"",
                           ngay_sx AS ""Ngày SX"",
                           ngay_hh AS ""Ngày HH"",
                           don_vi  AS ""Đơn vị"",
                           don_gia AS ""Đơn giá"",
                           ghi_chu AS ""Ghi chú""
                    FROM mat_hang
                    WHERE (@kw = '' OR lower(unaccent(ten_sp)) LIKE lower(unaccent('%' || @kw || '%')))
                    ORDER BY ma_sp";
                using var da = new NpgsqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", keyword ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgvSP.DataSource = dt;
            }
            finally { CloseConn(); }
        }

        private void dgvSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvSP.Rows[e.RowIndex];
            txtMaSP.Text = r.Cells["Mã SP"].Value?.ToString()?.Trim();
            txtTenSP.Text = r.Cells["Tên SP"].Value?.ToString();
            txtDonVi.Text = r.Cells["Đơn vị"].Value?.ToString();
            txtDonGia.Text = r.Cells["Đơn giá"].Value?.ToString();
            txtGhiChu.Text = r.Cells["Ghi chú"].Value?.ToString();

            dtpNgaySX.Checked = DateTime.TryParse(r.Cells["Ngày SX"].Value?.ToString(), out var nsx);
            if (dtpNgaySX.Checked) dtpNgaySX.Value = nsx;
            dtpNgayHH.Checked = DateTime.TryParse(r.Cells["Ngày HH"].Value?.ToString(), out var nhh);
            if (dtpNgayHH.Checked) dtpNgayHH.Value = nhh;
        }

        private void btnTimSP_Click(object sender, EventArgs e)
        {
            LoadGridSP(txtSearchSP.Text.Trim());
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            var ma = (txtMaSP.Text ?? "").Trim();
            var ten = (txtTenSP.Text ?? "").Trim();

            if (ma.Length != 5) { MessageBox.Show("Mã SP phải đủ 5 ký tự."); return; }
            if (string.IsNullOrWhiteSpace(ten)) { MessageBox.Show("Tên SP không được trống."); return; }

            try
            {
                Open();
                using (var chk = new NpgsqlCommand("SELECT 1 FROM mat_hang WHERE btrim(ma_sp)=@ma LIMIT 1", conn))
                {
                    chk.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 5).Value = ma;
                    if (chk.ExecuteScalar() != null) { MessageBox.Show("Mã SP đã tồn tại."); return; }
                }

                const string sql = @"
                    INSERT INTO mat_hang(ma_sp, ten_sp, ngay_sx, ngay_hh, don_vi, don_gia, ghi_chu)
                    VALUES(@ma, @ten, @nsx, @nhh, @dv, @gia, @gc)";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Char, 5).Value = ma;
                cmd.Parameters.Add("@ten", NpgsqlTypes.NpgsqlDbType.Varchar, 30).Value = ten;
                cmd.Parameters.Add("@nsx", NpgsqlTypes.NpgsqlDbType.Date).Value =
                    dtpNgaySX.Checked ? dtpNgaySX.Value.Date : (object)DBNull.Value;
                cmd.Parameters.Add("@nhh", NpgsqlTypes.NpgsqlDbType.Date).Value =
                    dtpNgayHH.Checked ? dtpNgayHH.Value.Date : (object)DBNull.Value;
                cmd.Parameters.Add("@dv", NpgsqlTypes.NpgsqlDbType.Varchar, 10).Value = (txtDonVi.Text ?? "");
                if (decimal.TryParse(txtDonGia.Text.Replace(",", ""), out var gia) && gia >= 0)
                    cmd.Parameters.Add("@gia", NpgsqlTypes.NpgsqlDbType.Numeric).Value = gia;
                else
                    cmd.Parameters.Add("@gia", NpgsqlTypes.NpgsqlDbType.Numeric).Value = DBNull.Value;
                cmd.Parameters.Add("@gc", NpgsqlTypes.NpgsqlDbType.Varchar, 200).Value = (txtGhiChu.Text ?? "");
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm mặt hàng thành công!");
                LoadGridSP();
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }

        private void btnSuaSP_Click(object sender, EventArgs e)
        {
            var ma = (txtMaSP.Text ?? "").Trim();
            var ten = (txtTenSP.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ma)) { MessageBox.Show("Chưa chọn sản phẩm."); return; }
            if (string.IsNullOrWhiteSpace(ten)) { MessageBox.Show("Tên SP không được trống."); return; }

            try
            {
                Open();
                const string sql = @"
                    UPDATE mat_hang
                       SET ten_sp=@ten, ngay_sx=@nsx, ngay_hh=@nhh,
                           don_vi=@dv, don_gia=@gia, ghi_chu=@gc
                     WHERE btrim(ma_sp)=@ma";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.Add("@ten", NpgsqlTypes.NpgsqlDbType.Varchar, 30).Value = ten;
                cmd.Parameters.Add("@nsx", NpgsqlTypes.NpgsqlDbType.Date).Value =
                    dtpNgaySX.Checked ? dtpNgaySX.Value.Date : (object)DBNull.Value;
                cmd.Parameters.Add("@nhh", NpgsqlTypes.NpgsqlDbType.Date).Value =
                    dtpNgayHH.Checked ? dtpNgayHH.Value.Date : (object)DBNull.Value;
                cmd.Parameters.Add("@dv", NpgsqlTypes.NpgsqlDbType.Varchar, 10).Value = (txtDonVi.Text ?? "");
                if (decimal.TryParse(txtDonGia.Text.Replace(",", ""), out var gia) && gia >= 0)
                    cmd.Parameters.Add("@gia", NpgsqlTypes.NpgsqlDbType.Numeric).Value = gia;
                else
                    cmd.Parameters.Add("@gia", NpgsqlTypes.NpgsqlDbType.Numeric).Value = DBNull.Value;
                cmd.Parameters.Add("@gc", NpgsqlTypes.NpgsqlDbType.Varchar, 200).Value = (txtGhiChu.Text ?? "");
                cmd.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 5).Value = ma;

                int n = cmd.ExecuteNonQuery();
                MessageBox.Show(n > 0 ? "Cập nhật thành công!" : "Không có bản ghi nào được cập nhật.");
                LoadGridSP(txtSearchSP.Text.Trim());
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            var ma = (txtMaSP.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ma)) { MessageBox.Show("Chưa chọn sản phẩm."); return; }
            if (MessageBox.Show($"Xóa sản phẩm {ma}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                Open();
                using var cmd = new NpgsqlCommand("DELETE FROM mat_hang WHERE btrim(ma_sp)=@ma", conn);
                cmd.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 5).Value = ma;
                cmd.ExecuteNonQuery();
                MessageBox.Show("Đã xóa!");
                LoadGridSP(txtSearchSP.Text.Trim());
            }
            catch (PostgresException pgx) when (pgx.SqlState == "23503")
            {
                MessageBox.Show("Không thể xóa vì đã có phát sinh trong Hàng nhập (ràng buộc FK).");
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }

        private void LoadGridNCC(string keyword = "")
        {
            try
            {
                Open();
                string sql = @"
                    SELECT ma_ncc     AS ""Mã NCC"",
                           ten_ncc    AS ""Tên NCC"",
                           dia_chi    AS ""Địa chỉ"",
                           ma_so_thue AS ""Mã số thuế"",
                           tai_khoan  AS ""Tài khoản"",
                           dien_thoai AS ""Điện thoại""
                    FROM nha_cc
                    WHERE (@kw='' OR lower(unaccent(ten_ncc)) LIKE lower(unaccent('%' || @kw || '%')))
                    ORDER BY ma_ncc";
                using var da = new NpgsqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", keyword ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgvNCC.DataSource = dt;
            }
            finally { CloseConn(); }
        }

        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvNCC.Rows[e.RowIndex];
            txtMaNCC.Text = r.Cells["Mã NCC"].Value?.ToString()?.Trim();
            txtTenNCC.Text = r.Cells["Tên NCC"].Value?.ToString();
            txtDiaChiNCC.Text = r.Cells["Địa chỉ"].Value?.ToString();
            txtMST.Text = r.Cells["Mã số thuế"].Value?.ToString();
            txtTK.Text = r.Cells["Tài khoản"].Value?.ToString();
            txtDT.Text = r.Cells["Điện thoại"].Value?.ToString();
        }

        private void btnTimNCC_Click(object sender, EventArgs e) => LoadGridNCC(txtSearchNCC.Text.Trim());

        private void btnThemNCC_Click(object sender, EventArgs e)
        {
            var ma = (txtMaNCC.Text ?? "").Trim();
            var ten = (txtTenNCC.Text ?? "").Trim();
            if (ma.Length != 5) { MessageBox.Show("Mã NCC phải 5 ký tự."); return; }
            if (string.IsNullOrWhiteSpace(ten)) { MessageBox.Show("Tên NCC không được trống."); return; }

            try
            {
                Open();
                using (var chk = new NpgsqlCommand("SELECT 1 FROM nha_cc WHERE btrim(ma_ncc)=@ma LIMIT 1", conn))
                {
                    chk.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 5).Value = ma;
                    if (chk.ExecuteScalar() != null) { MessageBox.Show("Mã NCC đã tồn tại."); return; }
                }

                const string sql = @"
                    INSERT INTO nha_cc(ma_ncc, ten_ncc, dia_chi, ma_so_thue, tai_khoan, dien_thoai)
                    VALUES(@ma, @ten, @dc, @mst, @tk, @dt)";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Char, 5).Value = ma;
                cmd.Parameters.Add("@ten", NpgsqlTypes.NpgsqlDbType.Varchar, 50).Value = ten;
                cmd.Parameters.Add("@dc", NpgsqlTypes.NpgsqlDbType.Varchar, 200).Value = (txtDiaChiNCC.Text ?? "");
                cmd.Parameters.Add("@mst", NpgsqlTypes.NpgsqlDbType.Varchar, 15).Value = (txtMST.Text ?? "");
                cmd.Parameters.Add("@tk", NpgsqlTypes.NpgsqlDbType.Varchar, 15).Value = (txtTK.Text ?? "");
                cmd.Parameters.Add("@dt", NpgsqlTypes.NpgsqlDbType.Varchar, 11).Value = (txtDT.Text ?? "");
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm NCC thành công!");
                LoadGridNCC();
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }

        private void btnSuaNCC_Click(object sender, EventArgs e)
        {
            var ma = (txtMaNCC.Text ?? "").Trim();
            var ten = (txtTenNCC.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ma)) { MessageBox.Show("Chưa chọn NCC."); return; }
            if (string.IsNullOrWhiteSpace(ten)) { MessageBox.Show("Tên NCC không được trống."); return; }

            try
            {
                Open();
                const string sql = @"
                    UPDATE nha_cc
                       SET ten_ncc=@ten, dia_chi=@dc, ma_so_thue=@mst,
                           tai_khoan=@tk, dien_thoai=@dt
                     WHERE btrim(ma_ncc)=@ma";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.Add("@ten", NpgsqlTypes.NpgsqlDbType.Varchar, 50).Value = ten;
                cmd.Parameters.Add("@dc", NpgsqlTypes.NpgsqlDbType.Varchar, 200).Value = (txtDiaChiNCC.Text ?? "");
                cmd.Parameters.Add("@mst", NpgsqlTypes.NpgsqlDbType.Varchar, 15).Value = (txtMST.Text ?? "");
                cmd.Parameters.Add("@tk", NpgsqlTypes.NpgsqlDbType.Varchar, 15).Value = (txtTK.Text ?? "");
                cmd.Parameters.Add("@dt", NpgsqlTypes.NpgsqlDbType.Varchar, 11).Value = (txtDT.Text ?? "");
                cmd.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 5).Value = ma;

                int n = cmd.ExecuteNonQuery();
                MessageBox.Show(n > 0 ? "Cập nhật thành công!" : "Không có bản ghi nào cập nhật.");
                LoadGridNCC(txtSearchNCC.Text.Trim());
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }

        private void btnXoaNCC_Click(object sender, EventArgs e)
        {
            var ma = (txtMaNCC.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ma)) { MessageBox.Show("Chưa chọn NCC."); return; }
            if (MessageBox.Show($"Xóa NCC {ma}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                Open();
                using var cmd = new NpgsqlCommand("DELETE FROM nha_cc WHERE btrim(ma_ncc)=@ma", conn);
                cmd.Parameters.Add("@ma", NpgsqlTypes.NpgsqlDbType.Varchar, 5).Value = ma;
                cmd.ExecuteNonQuery();
                MessageBox.Show("Đã xóa!");
                LoadGridNCC(txtSearchNCC.Text.Trim());
            }
            catch (PostgresException pgx) when (pgx.SqlState == "23503")
            {
                MessageBox.Show("Không thể xóa vì đã có phát sinh trong Hàng nhập (ràng buộc FK).");
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }
        private void LoadComboSP_NCC()
        {
            try
            {
                Open();

                using (var daSp = new NpgsqlDataAdapter(
                    "SELECT btrim(ma_sp) AS ma, ten_sp AS ten FROM mat_hang ORDER BY ma_sp", conn))
                {
                    var dt = new DataTable();
                    daSp.Fill(dt);
                    cboSP.DataSource = dt;
                    cboSP.DisplayMember = "ten";
                    cboSP.ValueMember = "ma";
                }

                using (var daNcc = new NpgsqlDataAdapter(
                    "SELECT btrim(ma_ncc) AS ma, ten_ncc AS ten FROM nha_cc ORDER BY ma_ncc", conn))
                {
                    var dt = new DataTable();
                    daNcc.Fill(dt);
                    cboNCC.DataSource = dt;
                    cboNCC.DisplayMember = "ten";
                    cboNCC.ValueMember = "ma";
                }
            }
            finally { CloseConn(); }
        }

        private void LoadGridHN(string keyword = "")
        {
            try
            {
                Open();
                string sql = @"
                    SELECT hn.id   AS ""ID"",
                           btrim(hn.ma_sp)  AS ""Mã SP"",
                           mh.ten_sp        AS ""Tên SP"",
                           btrim(hn.ma_ncc) AS ""Mã NCC"",
                           ncc.ten_ncc      AS ""Tên NCC"",
                           hn.so_luong      AS ""Số lượng"",
                           hn.don_gia       AS ""Đơn giá"",
                           hn.so_hd         AS ""Số HĐ"",
                           hn.ngay_gh       AS ""Ngày giao""
                    FROM hang_nhap hn
                    JOIN mat_hang mh ON mh.ma_sp  = hn.ma_sp
                    JOIN nha_cc   ncc ON ncc.ma_ncc = hn.ma_ncc
                    WHERE (@kw='' OR lower(unaccent(mh.ten_sp)) LIKE lower(unaccent('%' || @kw || '%'))
                                 OR lower(unaccent(ncc.ten_ncc)) LIKE lower(unaccent('%' || @kw || '%')))
                    ORDER BY hn.id DESC";
                using var da = new NpgsqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", keyword ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgvHN.DataSource = dt;
            }
            finally { CloseConn(); }
        }

        private void dgvHN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvHN.Rows[e.RowIndex];

            // map lại UI
            cboSP.SelectedValue = r.Cells["Mã SP"].Value?.ToString()?.Trim();
            cboNCC.SelectedValue = r.Cells["Mã NCC"].Value?.ToString()?.Trim();
            if (int.TryParse(r.Cells["Số lượng"].Value?.ToString(), out var sl)) numSL.Value = sl;
            txtDGHN.Text = r.Cells["Đơn giá"].Value?.ToString();
            txtSoHD.Text = r.Cells["Số HĐ"].Value?.ToString();
            if (DateTime.TryParse(r.Cells["Ngày giao"].Value?.ToString(), out var ng))
                dtpNgayGH.Value = ng;
        }

        private long? GetSelectedHNId()
        {
            if (dgvHN.CurrentRow == null) return null;
            var v = dgvHN.CurrentRow.Cells["ID"].Value?.ToString();
            return long.TryParse(v, out var id) ? id : (long?)null;
        }

        private void btnTimHN_Click(object sender, EventArgs e) => LoadGridHN(txtSearchHN.Text.Trim());

        private void btnThemHN_Click(object sender, EventArgs e)
        {
            if (cboSP.SelectedValue == null || cboNCC.SelectedValue == null)
            {
                MessageBox.Show("Chọn Sản phẩm và Nhà CC."); return;
            }
            if (!decimal.TryParse(txtDGHN.Text.Replace(",", ""), out var gia) || gia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ."); return;
            }

            try
            {
                Open();
                const string sql = @"
                    INSERT INTO hang_nhap(ma_sp, ma_ncc, so_luong, don_gia, so_hd, ngay_gh)
                    VALUES(@sp, @ncc, @sl, @dg, @sohd, @ngay)";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.Add("@sp", NpgsqlTypes.NpgsqlDbType.Char, 5).Value = (string)cboSP.SelectedValue;
                cmd.Parameters.Add("@ncc", NpgsqlTypes.NpgsqlDbType.Char, 5).Value = (string)cboNCC.SelectedValue;
                cmd.Parameters.Add("@sl", NpgsqlTypes.NpgsqlDbType.Integer).Value = (int)numSL.Value;
                cmd.Parameters.Add("@dg", NpgsqlTypes.NpgsqlDbType.Numeric).Value = gia;
                cmd.Parameters.Add("@sohd", NpgsqlTypes.NpgsqlDbType.Varchar, 10).Value = (txtSoHD.Text ?? "");
                cmd.Parameters.Add("@ngay", NpgsqlTypes.NpgsqlDbType.Date).Value = dtpNgayGH.Value.Date;
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm phiếu nhập thành công!");
                LoadGridHN();
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }

        private void btnSuaHN_Click(object sender, EventArgs e)
        {
            var id = GetSelectedHNId();
            if (id == null) { MessageBox.Show("Chưa chọn bản ghi Hàng nhập."); return; }
            if (!decimal.TryParse(txtDGHN.Text.Replace(",", ""), out var gia) || gia < 0)
            { MessageBox.Show("Đơn giá không hợp lệ."); return; }

            try
            {
                Open();
                const string sql = @"
                    UPDATE hang_nhap
                       SET ma_sp=@sp, ma_ncc=@ncc, so_luong=@sl,
                           don_gia=@dg, so_hd=@sohd, ngay_gh=@ngay
                     WHERE id=@id";
                using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.Add("@sp", NpgsqlTypes.NpgsqlDbType.Char, 5).Value = (string)cboSP.SelectedValue;
                cmd.Parameters.Add("@ncc", NpgsqlTypes.NpgsqlDbType.Char, 5).Value = (string)cboNCC.SelectedValue;
                cmd.Parameters.Add("@sl", NpgsqlTypes.NpgsqlDbType.Integer).Value = (int)numSL.Value;
                cmd.Parameters.Add("@dg", NpgsqlTypes.NpgsqlDbType.Numeric).Value = gia;
                cmd.Parameters.Add("@sohd", NpgsqlTypes.NpgsqlDbType.Varchar, 10).Value = (txtSoHD.Text ?? "");
                cmd.Parameters.Add("@ngay", NpgsqlTypes.NpgsqlDbType.Date).Value = dtpNgayGH.Value.Date;
                cmd.Parameters.Add("@id", NpgsqlTypes.NpgsqlDbType.Bigint).Value = id.Value;

                int n = cmd.ExecuteNonQuery();
                MessageBox.Show(n > 0 ? "Cập nhật thành công!" : "Không cập nhật được.");
                LoadGridHN(txtSearchHN.Text.Trim());
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }

        private void btnXoaHN_Click(object sender, EventArgs e)
        {
            var id = GetSelectedHNId();
            if (id == null) { MessageBox.Show("Chưa chọn bản ghi Hàng nhập."); return; }
            if (MessageBox.Show($"Xóa phiếu nhập ID={id}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                Open();
                using var cmd = new NpgsqlCommand("DELETE FROM hang_nhap WHERE id=@id", conn);
                cmd.Parameters.Add("@id", NpgsqlTypes.NpgsqlDbType.Bigint).Value = id.Value;
                cmd.ExecuteNonQuery();
                MessageBox.Show("Đã xóa!");
                LoadGridHN(txtSearchHN.Text.Trim());
            }
            catch (PostgresException pgx) { MessageBox.Show($"PG[{pgx.SqlState}]: {pgx.MessageText}"); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { CloseConn(); }
        }
    }
}
