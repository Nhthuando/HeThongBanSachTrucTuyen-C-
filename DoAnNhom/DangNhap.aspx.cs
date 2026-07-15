using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnNhom
{
    public partial class DangNhap : System.Web.UI.Page
    {
        LopKetNoi db = new LopKetNoi();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string q = "SELECT * FROM NguoiDung WHERE Username = @user AND Password = @pass";
            SqlParameter[] pr = new SqlParameter[]
            {
                new SqlParameter("@user", username),
                new SqlParameter("@pass", password)
            };

            DataTable dt = db.getConnection(q, pr);
            if (dt != null && dt.Rows.Count > 0)
            {
                Session["Username"] = dt.Rows[0]["Username"].ToString();
                Session["Quyen"] = dt.Rows[0]["Quyen"].ToString();
                if (Session["Quyen"].ToString() == "Admin")
                {
                    Response.Redirect("QuanLyGioHang.aspx"); 
                }
                else
                {
                    Response.Redirect("LandingPage.aspx"); 
                }
            }
            else
            {
                Label1.Text = "Tên đăng nhập hoặc mật khẩu không chính xác!";
            }
        }
    }
}