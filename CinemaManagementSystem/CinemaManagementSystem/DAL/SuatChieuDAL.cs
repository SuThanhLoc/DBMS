using CinemaManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CinemaManagementSystem.DAL
{
    public class SuatChieuDAL
    {
        private string connectionString = @"Data Source=.;Initial Catalog=PROJECT_HQTCSDL;Persist Security Info=True;User ID=sa;Password=123456;TrustServerCertificate=True";

        // lấy danh sách suất chiếu cho vé
        public DataTable GetSuatChieuForUcVe()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_GetSuatChieuForUcVe", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        // Lấy danh sách suất chiếu từ vw_ThongTinSuatChieu
        public DataTable GetAllSuatChieu()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM vw_ThongTinSuatChieu", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Lấy danh sách phim để đổ vào ComboBox
        public DataTable GetAllPhim()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT PhimID, TenPhim FROM Phim", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Lấy danh sách phòng để đổ vào ComboBox
        public DataTable GetAllPhong()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT PhongID, TenPhong FROM Phong", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Lấy ảnh phim theo TenPhim
        public byte[] GetAnhPhimByTenPhim(string tenPhim)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT AnhPhim FROM Phim WHERE TenPhim = @TenPhim", conn);
                cmd.Parameters.AddWithValue("@TenPhim", tenPhim);
                object result = cmd.ExecuteScalar();
                return result as byte[];
            }
        }

        // Thêm suất chiếu
        public (int Result, string Message) ThemSuatChieu(int phimID, int phongID, DateTime thoiGianBatDau, decimal giaVe)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("ThemSuatChieu", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@PhimID", SqlDbType.Int).Value = phimID;
                cmd.Parameters.Add("@PhongID", SqlDbType.Int).Value = phongID;
                cmd.Parameters.Add("@ThoiGianBatDau", SqlDbType.DateTime).Value = thoiGianBatDau;
                cmd.Parameters.Add("@GiaVe", SqlDbType.Decimal).Value = giaVe;

                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();
                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString());
            }
        }

        // Xóa suất chiếu
        public (int Result, string Message) XoaSuatChieu(int suatChieuID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("XoaSuatChieu", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SuatChieuID", SqlDbType.Int).Value = suatChieuID;

                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();
                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString());
            }
        }

        // Sửa suất chiếu
        public (int Result, string Message) SuaSuatChieu(int suatChieuID, int? phimID = null, int? phongID = null, DateTime? thoiGianBatDau = null, decimal? giaVe = null, int? soGheConLai = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SuaSuatChieu", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SuatChieuID", SqlDbType.Int).Value = suatChieuID;
                cmd.Parameters.Add("@PhimID", SqlDbType.Int).Value = (object)phimID ?? DBNull.Value;
                cmd.Parameters.Add("@PhongID", SqlDbType.Int).Value = (object)phongID ?? DBNull.Value;
                cmd.Parameters.Add("@ThoiGianBatDau", SqlDbType.DateTime).Value = (object)thoiGianBatDau ?? DBNull.Value;
                cmd.Parameters.Add("@GiaVe", SqlDbType.Decimal).Value = (object)giaVe ?? DBNull.Value;
                cmd.Parameters.Add("@SoGheConLai", SqlDbType.Int).Value = (object)soGheConLai ?? DBNull.Value;

                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();
                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString());
            }
        }

        // Lấy danh sách suất chiếu theo khoảng thời gian từ FUNCTION fn_LayLichChieuTheoKhoangThoiGian
        public DataTable GetLichChieuTheoKhoangThoiGian(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM fn_LayLichChieuTheoKhoangThoiGian(@NgayBatDau, @NgayKetThuc)", conn);
                cmd.Parameters.AddWithValue("@NgayBatDau", ngayBatDau);
                cmd.Parameters.AddWithValue("@NgayKetThuc", ngayKetThuc);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Đếm số suất chiếu theo khoảng thời gian từ FUNCTION fn_DemSoSuatChieuTheoKhoangThoiGian
        public int DemSoSuatChieuTheoKhoangThoiGian(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT dbo.fn_DemSoSuatChieuTheoKhoangThoiGian(@NgayBatDau, @NgayKetThuc)", conn);
                cmd.Parameters.AddWithValue("@NgayBatDau", ngayBatDau);
                cmd.Parameters.AddWithValue("@NgayKetThuc", ngayKetThuc);
                object result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        // Lấy lịch sử thao tác của suất chiếu
        public List<LichSuSuatChieu> GetLichSuSuatChieu()
        {
            List<LichSuSuatChieu> lichSuList = new List<LichSuSuatChieu>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM vw_LichSuSuatChieu";
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lichSuList.Add(new LichSuSuatChieu
                        {
                            LichSuID = reader.GetInt32(0),
                            SuatChieuID = reader.GetInt32(1),
                            PhimID = reader.GetInt32(2),
                            // TenPhim được lấy từ bảng Phim
                            PhongID = reader.GetInt32(4),
                            // TenPhong được lấy từ bảng Phong
                            ThoiGianBatDau = reader.GetDateTime(6),
                            ThoiGianKetThuc = reader.GetDateTime(7),
                            GiaVe = reader.GetDecimal(8),
                            SoGheConLai = reader.GetInt32(9),
                            ThaoTac = reader.GetString(10),
                            NgayThaoTac = reader.GetDateTime(11),
                            NguoiThaoTac = reader.IsDBNull(12) ? null : reader.GetString(12)
                        });
                    }
                }
            }
            return lichSuList;
        }

        public DataTable GetSuatChieuFiltered(string searchTerm)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_GetSuatChieuFiltered", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SearchTerm", string.IsNullOrEmpty(searchTerm) ? (object)DBNull.Value : searchTerm);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}