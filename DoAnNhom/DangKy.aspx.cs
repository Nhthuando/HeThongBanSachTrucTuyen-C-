using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoAnNhom
{
    public partial class DangKy : System.Web.UI.Page
    {
        LopKetNoi db = new LopKetNoi();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string userName = txtUsername.Text, password = txtPassword.Text, email = txtEmail.Text;
            string q = "INSERT INTO NguoiDung (Username, Password, HoTen, Email, Quyen) VALUES (@user, @pass, 'null', @mail, 'User')";
            SqlParameter[] pr = new SqlParameter[]
            {
                new SqlParameter("@user", userName),
                new SqlParameter("@pass", password),
                new SqlParameter("@mail", email)
            };
            int ketQua = db.ExecuteNonQuery(q, pr);

            if (ketQua > 0)
            {
                Server.Transfer("DangNhap.aspx");
            }
            else
            {
                Label1.Text = "Không thể đăng ký, tài khoản có thể đã tồn tại!";
            }
        }
    }
}