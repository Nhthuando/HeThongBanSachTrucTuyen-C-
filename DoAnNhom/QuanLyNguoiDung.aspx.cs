using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnNhom
{
    public partial class QuanLyNguoiDung : System.Web.UI.Page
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
                LoadDanhSachNguoiDung();
            }
        }

        private void LoadDanhSachNguoiDung()
        {
            string q = "SELECT MaND, Username, HoTen, Email, Quyen FROM NguoiDung ORDER BY MaND DESC";
            DataTable dt = db.getConnection(q);
            gvNguoiDung.DataSource = dt;
            gvNguoiDung.DataBind();
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaND.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtHoTen.Text = "";
            txtEmail.Text = "";
            ddlQuyen.SelectedIndex = 0;

            txtUsername.ReadOnly = false;
        }

        protected void gvNguoiDung_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvNguoiDung.SelectedRow;
            if (row != null)
            {
                txtMaND.Text = gvNguoiDung.DataKeys[row.RowIndex].Value.ToString();
                txtUsername.Text = row.Cells[1].Text;
                txtHoTen.Text = Server.HtmlDecode(row.Cells[2].Text);
                txtEmail.Text = row.Cells[3].Text;

                string quyen = row.Cells[4].Text;
                if (ddlQuyen.Items.FindByValue(quyen) != null)
                {
                    ddlQuyen.ClearSelection();
                    ddlQuyen.Items.FindByValue(quyen).Selected = true;
                }

                txtPassword.Text = "";
                txtPassword.Attributes.Add("placeholder", "Để trống nếu không muốn đổi mật khẩu");

                txtUsername.ReadOnly = true;
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(txtHoTen.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng nhập đầy đủ Username, Password và Họ tên!');", true);
                return;
            }

            string q = "INSERT INTO NguoiDung (Username, Password, HoTen, Email, Quyen) VALUES (@User, @Pass, @HoTen, @Email, @Quyen)";
            SqlParameter[] pr = new SqlParameter[]
            {
                new SqlParameter("@User", txtUsername.Text.Trim()),
                new SqlParameter("@Pass", txtPassword.Text),
                new SqlParameter("@HoTen", txtHoTen.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Quyen", ddlQuyen.SelectedValue)
            };

            try
            {
                int ketQua = db.ExecuteNonQuery(q, pr);
                if (ketQua > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Thêm người dùng thành công!');", true);
                    LoadDanhSachNguoiDung();
                    btnLamMoi_Click(null, null);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Tên đăng nhập này đã tồn tại, vui lòng chọn tên khác!');", true);
                else
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi: {ex.Message}');", true);
            }
        }

        protected void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaND.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng chọn người dùng cần cập nhật từ danh sách!');", true);
                return;
            }

            string q;
            List<SqlParameter> prList = new List<SqlParameter>
            {
                new SqlParameter("@HoTen", txtHoTen.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Quyen", ddlQuyen.SelectedValue),
                new SqlParameter("@MaND", txtMaND.Text)
            };

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                q = "UPDATE NguoiDung SET HoTen = @HoTen, Email = @Email, Quyen = @Quyen WHERE MaND = @MaND";
            }
            else
            {
                q = "UPDATE NguoiDung SET Password = @Pass, HoTen = @HoTen, Email = @Email, Quyen = @Quyen WHERE MaND = @MaND";
                prList.Add(new SqlParameter("@Pass", txtPassword.Text));
            }

            try
            {
                int ketQua = db.ExecuteNonQuery(q, prList.ToArray());
                if (ketQua > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Cập nhật thành công!');", true);
                    LoadDanhSachNguoiDung();
                    btnLamMoi_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi cập nhật: {ex.Message}');", true);
            }
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaND.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Vui lòng chọn người dùng cần xóa!');", true);
                return;
            }

            string maND = txtMaND.Text;
            string q = "DELETE FROM NguoiDung WHERE MaND = @MaND";
            SqlParameter[] pr = new SqlParameter[] { new SqlParameter("@MaND", maND) };

            try
            {
                int ketQua = db.ExecuteNonQuery(q, pr);
                if (ketQua > 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Xóa người dùng thành công!');", true);
                    LoadDanhSachNguoiDung();
                    btnLamMoi_Click(null, null);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('KHÔNG THỂ XÓA! Người dùng này đã thực hiện mua hàng (có đơn hàng trong hệ thống).');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Lỗi xóa: {ex.Message}');", true);
                }
            }
        }
    }
}