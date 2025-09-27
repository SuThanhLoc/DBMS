using System;
using System.Data;
using System.Data.SqlClient;

namespace CinemaManagementSystem.DAL
{
    public class TaiKhoanDAL
    {
        private readonly string connectionString = @"Data Source=.;Initial Catalog=PROJECT_HQTCSDL;Persist Security Info=True;User ID=sa;Password=123456;TrustServerCertificate=True";

        public string LoginAndGetRole(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT dbo.fn_LoginAndGetRole(@u, @p)", conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    object role = cmd.ExecuteScalar();
                    return Convert.ToString(role);
                }
            }
        }

        public (int Result, string Message) AddTaiKhoan(string username, string password, string loaiNguoiDung)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AddTaiKhoan", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@LoaiNguoiDung", loaiNguoiDung);

                    SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    SqlParameter msgParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(resultParam);
                    cmd.Parameters.Add(msgParam);

                    cmd.ExecuteNonQuery();
                    return (Convert.ToInt32(resultParam.Value), Convert.ToString(msgParam.Value));
                }
            }
        }

        public (int Result, string Message) DeleteTaiKhoan(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_DeleteTaiKhoan", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);

                    SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    SqlParameter msgParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(resultParam);
                    cmd.Parameters.Add(msgParam);

                    cmd.ExecuteNonQuery();
                    return (Convert.ToInt32(resultParam.Value), Convert.ToString(msgParam.Value));
                }
            }
        }

        public DataTable GetAllTaiKhoan()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM vw_ThongTinTaiKhoan", conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }
}










