using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace DoAnNhom
{
    public class LopKetNoi
    {
        SqlConnection cnt;
        public void openConnection()
        {
            string cntPath = HttpContext.Current.Server.MapPath("~/App_Data/DBSach.mdf");
            string cntString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={cntPath};Integrated Security=True";
            cnt = new SqlConnection(cntString);
            cnt.Open();
        }
        public void closeConnection()
        {
            if (cnt != null && cnt.State == ConnectionState.Open) cnt.Close();
        }
        public DataTable getConnection(string q)
        {
            DataTable dt = new DataTable();
            try
            {
                openConnection();
                SqlDataAdapter da = new SqlDataAdapter(q, cnt);
                da.Fill(dt);
            }
            catch
            {
                dt = null;
            }
            finally
            {
                closeConnection();
            }
            return dt;
        }
        public int ExecuteNonQuery(string q, SqlParameter[] pr = null)
        {
            int rowsAffected = 0;
            try
            {
                openConnection();
                SqlCommand cmd = new SqlCommand(q, cnt);
                if (pr != null)
                {
                    cmd.Parameters.AddRange(pr);
                }

                rowsAffected = cmd.ExecuteNonQuery(); 
            }
            catch (Exception ex)
            {
                rowsAffected = 0;
            }
            finally
            {
                closeConnection();
            }
            return rowsAffected; 
        }
        public DataTable getConnection(string q, SqlParameter[] pr = null)
        {
            DataTable dt = new DataTable();
            try
            {
                openConnection();
                SqlCommand cmd = new SqlCommand(q, cnt);

                if (pr != null)
                {
                    cmd.Parameters.AddRange(pr);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch
            {
                dt = null;
            }
            finally
            {
                closeConnection();
            }
            return dt;
        }
    }
}