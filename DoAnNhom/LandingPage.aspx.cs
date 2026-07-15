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
    public partial class LandingPage : System.Web.UI.Page
    {
        LopKetNoi db = new LopKetNoi();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDanhMucTheLoai();
                LoadDanhSachSanPham();
            }
            LoadGioHang();
        }
        private void LoadDanhMucTheLoai()
        {
            string q = "SELECT MaLoai, TenLoai FROM LoaiSach";
            DataTable dt = db.getConnection(q);

            if (dt != null && dt.Rows.Count > 0)
            {
                rptCategories.DataSource = dt;
                rptCategories.DataBind(); 
            }
        }
        private void LoadGioHang()
        {
            if (Session["GioHang"] != null)
            {
                DataTable dtGioHang = (DataTable)Session["GioHang"];

                if (!dtGioHang.Columns.Contains("ThanhTien"))
                {
                    dtGioHang.Columns.Add("ThanhTien", typeof(decimal), "GiaTien * SoLuong");
                }

                rptCart.DataSource = dtGioHang;
                rptCart.DataBind();

                decimal tongTien = 0;
                foreach (DataRow row in dtGioHang.Rows)
                {
                    tongTien += Convert.ToDecimal(row["ThanhTien"]);
                }
                lblTotal.Text = tongTien.ToString("N0"); 
            }
            else
            {
                rptCart.DataSource = null;
                rptCart.DataBind();
                lblTotal.Text = "0";
            }
        }
        private void LoadDanhSachSanPham()
        {
            string q = "";
            DataTable dt = new DataTable();

            string idLoai = Request.QueryString["idLoai"];

            if (!string.IsNullOrEmpty(idLoai))
            {
                q = "SELECT * FROM Sach WHERE MaLoai = @MaLoai";
                SqlParameter[] pr = new SqlParameter[]
                {
                    new SqlParameter("@MaLoai", idLoai)
                };
                dt = db.getConnection(q, pr);
            }
            else
            {
                q = "SELECT * FROM Sach";
                dt = db.getConnection(q);
            }

            if (dt != null && dt.Rows.Count > 0)
            {
                rptBooks.DataSource = dt;
                rptBooks.DataBind();
                lblNoData.Visible = false;
            }
            else
            {
                rptBooks.DataSource = null;
                rptBooks.DataBind();
                lblNoData.Visible = true; 
            }
        }

        protected void rptBooks_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ThemGio")
            {
                string maSach = e.CommandArgument.ToString();

                string q = "SELECT MaSach, TenSach, GiaTien FROM Sach WHERE MaSach = @MaSach";
                SqlParameter[] pr = new SqlParameter[] { new SqlParameter("@MaSach", maSach) };
                DataTable dtSach = db.getConnection(q, pr);

                if (dtSach != null && dtSach.Rows.Count > 0)
                {
                    DataTable dtGioHang;
                    if (Session["GioHang"] == null)
                    {
                        dtGioHang = new DataTable();
                        dtGioHang.Columns.Add("MaSach");
                        dtGioHang.Columns.Add("TenSach");
                        dtGioHang.Columns.Add("GiaTien", typeof(decimal)); 
                        dtGioHang.Columns.Add("SoLuong", typeof(int));
                    }
                    else
                    {
                        dtGioHang = (DataTable)Session["GioHang"];
                    }

                    bool isExist = false;
                    foreach (DataRow row in dtGioHang.Rows)
                    {
                        if (row["MaSach"].ToString() == maSach)
                        {
                            row["SoLuong"] = Convert.ToInt32(row["SoLuong"]) + 1;
                            isExist = true;
                            break;
                        }
                    }

                    if (!isExist)
                    {
                        DataRow newRow = dtGioHang.NewRow();
                        newRow["MaSach"] = dtSach.Rows[0]["MaSach"];
                        newRow["TenSach"] = dtSach.Rows[0]["TenSach"];
                        newRow["GiaTien"] = dtSach.Rows[0]["GiaTien"];
                        newRow["SoLuong"] = 1;
                        dtGioHang.Rows.Add(newRow);
                    }

                    Session["GioHang"] = dtGioHang;
                    LoadGioHang();

                    string tenSach = dtSach.Rows[0]["TenSach"].ToString();
                    ScriptManager.RegisterStartupScript(this, GetType(), "alertMsg", $"alert('Đã thêm cuốn \"{tenSach}\" vào giỏ hàng!');", true);
                }
            }
        }
        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            if (Session["GioHang"] != null)
            {
                Session.Remove("GioHang");
                ScriptManager.RegisterStartupScript(this, GetType(), "checkoutMsg", "alert('Thanh toán thành công! Giỏ hàng đã được làm trống.');", true);
                LoadGioHang();
            }
        }
    }
}