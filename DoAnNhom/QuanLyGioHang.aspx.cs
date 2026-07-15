using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnNhom
{
    public partial class QuanLyGioHang : System.Web.UI.Page
    {
        LopKetNoi db = new LopKetNoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Quyen"] == null || Session["Quyen"].ToString() != "Admin")
            {
                Response.Redirect("DangNhap.aspx");
            }

            if (!IsPostBack)
            {
                LoadDanhSachDonHang();
            }
        }

        private void LoadDanhSachDonHang()
        {
            string q = @"SELECT d.MaDon, d.MaND, n.Username AS TenKH, d.NgayDat, d.TongTien, d.TrangThai,
                         CASE d.TrangThai 
                             WHEN 0 THEN N'Chờ xử lý'
                             WHEN 1 THEN N'Đang giao hàng'
                             WHEN 2 THEN N'Đã giao thành công'
                             WHEN 3 THEN N'Đã hủy'
                         END AS TrangThaiText
                         FROM DonHang d 
                         INNER JOIN NguoiDung n ON d.MaND = n.MaND 
                         ORDER BY d.NgayDat DESC";

            DataTable dt = db.getConnection(q);
            gvDonHang.DataSource = dt;
            gvDonHang.DataBind();
        }

        protected void gvDonHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvDonHang.SelectedRow;
            if (row != null)
            {
                txtMaDon.Text = gvDonHang.DataKeys[row.RowIndex].Values["MaDon"].ToString();

                txtKhachHang.Text = gvDonHang.DataKeys[row.RowIndex].Values["MaND"].ToString();

                txtNgayDat.Text = row.Cells[2].Text;
                txtTongTien.Text = row.Cells[3].Text.Replace(",", "");

                string trangThaiChu = Server.HtmlDecode(row.Cells[4].Text).Trim();

                if (ddlTrangThai.Items.FindByText(trangThaiChu) != null)
                {
                    ddlTrangThai.ClearSelection();
                    ddlTrangThai.Items.FindByText(trangThaiChu).Selected = true;
                }
            }
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDon.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng chọn đơn hàng cần cập nhật!');", true);
                return;
            }

            string maDon = txtMaDon.Text;

            string trangThaiMoi = ddlTrangThai.SelectedValue;

            string q = "UPDATE DonHang SET TrangThai = @TrangThai WHERE MaDon = @MaDon";
            SqlParameter[] pr = new SqlParameter[]
            {
                new SqlParameter("@TrangThai", trangThaiMoi),
                new SqlParameter("@MaDon", maDon)
            };

            int ketQua = db.ExecuteNonQuery(q, pr);
            if (ketQua > 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Cập nhật trạng thái thành công!');", true);
                LoadDanhSachDonHang();
                XoaForm();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Cập nhật thất bại!');", true);
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKhachHang.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng nhập Mã Khách Hàng (MaND)!');", true);
                return;
            }

            string maND = txtKhachHang.Text;
            string ngayDat = txtNgayDat.Text;
            string tongTien = txtTongTien.Text;

            string trangThai = ddlTrangThai.SelectedValue;

            string q = "INSERT INTO DonHang (MaND, NgayDat, TongTien, TrangThai) VALUES (@MaND, @NgayDat, @TongTien, @TrangThai)";

            SqlParameter[] pr = new SqlParameter[]
            {
                new SqlParameter("@MaND", maND),
                new SqlParameter("@NgayDat", string.IsNullOrEmpty(ngayDat) ? (object)DBNull.Value : Convert.ToDateTime(ngayDat)),
                new SqlParameter("@TongTien", string.IsNullOrEmpty(tongTien) ? 0 : Convert.ToInt32(tongTien)),
                new SqlParameter("@TrangThai", trangThai)
            };

            try
            {
                int ketQua = db.ExecuteNonQuery(q, pr);
                if (ketQua > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Thêm đơn hàng mới thành công!');", true);
                    LoadDanhSachDonHang();
                    XoaForm();
                }
            }
            catch (SqlException ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi DB: {ex.Message}');", true);
            }
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDon.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng chọn đơn hàng cần xóa!');", true);
                return;
            }

            string maDon = txtMaDon.Text;

            string qXoaChiTiet = "DELETE FROM ChiTietDonHang WHERE MaDon = @MaDon";
            SqlParameter[] prChiTiet = new SqlParameter[] { new SqlParameter("@MaDon", maDon) };
            db.ExecuteNonQuery(qXoaChiTiet, prChiTiet);

            string qXoaDon = "DELETE FROM DonHang WHERE MaDon = @MaDon";
            SqlParameter[] prDon = new SqlParameter[] { new SqlParameter("@MaDon", maDon) };
            int ketQua = db.ExecuteNonQuery(qXoaDon, prDon);

            if (ketQua > 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Đã xóa đơn hàng thành công!');", true);
                LoadDanhSachDonHang();
                XoaForm();
            }
        }

        private void XoaForm()
        {
            txtMaDon.Text = "";
            txtKhachHang.Text = "";
            txtNgayDat.Text = "";
            txtTongTien.Text = "";
            ddlTrangThai.SelectedIndex = 0;
        }
    }
}