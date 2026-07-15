using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnNhom
{
    public partial class QuanLySanPham : System.Web.UI.Page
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
                LoadLoaiSach();
                LoadDanhSachSanPham();
            }
        }

        private void LoadLoaiSach()
        {
            string q = "SELECT MaLoai, TenLoai FROM LoaiSach";
            DataTable dt = db.getConnection(q);
            if (dt != null && dt.Rows.Count > 0)
            {
                ddlLoaiSach.DataSource = dt;
                ddlLoaiSach.DataTextField = "TenLoai";
                ddlLoaiSach.DataValueField = "MaLoai";
                ddlLoaiSach.DataBind();
            }
        }

        private void LoadDanhSachSanPham()
        {
            string q = "SELECT MaSach, TenSach, TacGia, GiaTien, HinhAnh, MoTa, MaLoai FROM Sach ORDER BY MaSach DESC";
            DataTable dt = db.getConnection(q);
            gvSanPham.DataSource = dt;
            gvSanPham.DataBind();
        }

        private string UploadHinhAnh()
        {
            if (fuHinhAnh.HasFile)
            {
                string fileName = Path.GetFileName(fuHinhAnh.FileName);
                string filePath = Server.MapPath("~/images/") + fileName;
                fuHinhAnh.SaveAs(filePath);
                return fileName;
            }
            return ""; 
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSach.Text = "";
            txtTenSach.Text = "";
            txtTacGia.Text = "";
            txtGiaTien.Text = "";
            txtMoTa.Text = "";
            hfHinhAnhCu.Value = "";
            if (ddlLoaiSach.Items.Count > 0) ddlLoaiSach.SelectedIndex = 0;
        }

        protected void gvSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvSanPham.SelectedRow;
            if (row != null)
            {
                txtMaSach.Text = gvSanPham.DataKeys[row.RowIndex].Values["MaSach"].ToString();
                txtTenSach.Text = Server.HtmlDecode(row.Cells[1].Text);
                txtTacGia.Text = Server.HtmlDecode(row.Cells[2].Text);

                txtGiaTien.Text = row.Cells[3].Text.Replace(",", "");

                hfHinhAnhCu.Value = gvSanPham.DataKeys[row.RowIndex].Values["HinhAnh"].ToString();
                string maLoai = gvSanPham.DataKeys[row.RowIndex].Values["MaLoai"].ToString();

                if (ddlLoaiSach.Items.FindByValue(maLoai) != null)
                {
                    ddlLoaiSach.ClearSelection();
                    ddlLoaiSach.Items.FindByValue(maLoai).Selected = true;
                }

                string q = "SELECT MoTa FROM Sach WHERE MaSach = @MaSach";
                SqlParameter[] pr = new SqlParameter[] { new SqlParameter("@MaSach", txtMaSach.Text) };
                DataTable dt = db.getConnection(q, pr);
                if (dt != null && dt.Rows.Count > 0)
                {
                    txtMoTa.Text = dt.Rows[0]["MoTa"].ToString();
                }
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenSach.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng nhập tên sách!');", true);
                return;
            }

            string hinhAnh = UploadHinhAnh();

            string q = "INSERT INTO Sach (TenSach, TacGia, GiaTien, HinhAnh, MoTa, MaLoai) VALUES (@TenSach, @TacGia, @GiaTien, @HinhAnh, @MoTa, @MaLoai)";
            SqlParameter[] pr = new SqlParameter[]
            {
                new SqlParameter("@TenSach", txtTenSach.Text.Trim()),
                new SqlParameter("@TacGia", txtTacGia.Text.Trim()),
                new SqlParameter("@GiaTien", string.IsNullOrEmpty(txtGiaTien.Text) ? 0 : Convert.ToInt32(txtGiaTien.Text)),
                new SqlParameter("@HinhAnh", hinhAnh),
                new SqlParameter("@MoTa", txtMoTa.Text.Trim()),
                new SqlParameter("@MaLoai", ddlLoaiSach.SelectedValue)
            };

            try
            {
                int ketQua = db.ExecuteNonQuery(q, pr);
                if (ketQua > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Thêm sách mới thành công!');", true);
                    LoadDanhSachSanPham();
                    btnLamMoi_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi DB: {ex.Message}');", true);
            }
        }

        protected void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng chọn sách cần cập nhật!');", true);
                return;
            }

            string hinhAnh = UploadHinhAnh();
            if (string.IsNullOrEmpty(hinhAnh))
            {
                hinhAnh = hfHinhAnhCu.Value;
            }

            string q = "UPDATE Sach SET TenSach=@TenSach, TacGia=@TacGia, GiaTien=@GiaTien, HinhAnh=@HinhAnh, MoTa=@MoTa, MaLoai=@MaLoai WHERE MaSach=@MaSach";
            SqlParameter[] pr = new SqlParameter[]
            {
                new SqlParameter("@TenSach", txtTenSach.Text.Trim()),
                new SqlParameter("@TacGia", txtTacGia.Text.Trim()),
                new SqlParameter("@GiaTien", string.IsNullOrEmpty(txtGiaTien.Text) ? 0 : Convert.ToInt32(txtGiaTien.Text)),
                new SqlParameter("@HinhAnh", hinhAnh),
                new SqlParameter("@MoTa", txtMoTa.Text.Trim()),
                new SqlParameter("@MaLoai", ddlLoaiSach.SelectedValue),
                new SqlParameter("@MaSach", txtMaSach.Text)
            };

            try
            {
                int ketQua = db.ExecuteNonQuery(q, pr);
                if (ketQua > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Cập nhật sách thành công!');", true);
                    LoadDanhSachSanPham();
                    btnLamMoi_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi: {ex.Message}');", true);
            }
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng chọn sách cần xóa!');", true);
                return;
            }

            string maSach = txtMaSach.Text;

            try
            {
                string qXoaChiTiet = "DELETE FROM ChiTietDonHang WHERE MaSach = @MaSach";
                db.ExecuteNonQuery(qXoaChiTiet, new SqlParameter[] { new SqlParameter("@MaSach", maSach) });

                string qXoaSach = "DELETE FROM Sach WHERE MaSach = @MaSach";
                int ketQua = db.ExecuteNonQuery(qXoaSach, new SqlParameter[] { new SqlParameter("@MaSach", maSach) });

                if (ketQua > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Đã xóa sách thành công!');", true);
                    LoadDanhSachSanPham();
                    btnLamMoi_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi xóa: {ex.Message}');", true);
            }
        }
    }
}