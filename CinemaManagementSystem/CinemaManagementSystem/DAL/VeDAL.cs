using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagementSystem.DAL
{
    public class VeDAL
    {
        private string connectionString = @"Data Source=.;Initial Catalog=PROJECT_HQTCSDL;Persist Security Info=True;User ID=sa;Password=123456;TrustServerCertificate=True";

        public (int Result, string Message) ThemVe(int suatChieuID, string tenKhachHang, string soDienThoai)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("ThemVe", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Thêm tham số cho stored procedure
                cmd.Parameters.AddWithValue("@SuatChieuID", suatChieuID);
                cmd.Parameters.AddWithValue("@TenKhachHang", tenKhachHang);
                cmd.Parameters.AddWithValue("@SoDienThoai", soDienThoai);

                // Thêm tham số output
                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();

                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString());
            }
        }

        // Lấy toàn bộ vé từ VIEW vw_ThongTinVe
        public DataTable GetAllVeThongTin()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM vw_ThongTinVe", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Lấy lịch sử vé
        public DataTable GetLichSuVe()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM vw_LichSuVe", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
