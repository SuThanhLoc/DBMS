using CinemaManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
namespace CinemaManagementSystem.DAL
{
    public class PhongDAL
    {
        private string connectionString = @"Data Source=.;Initial Catalog=PROJECT_HQTCSDL;Persist Security Info=True;User ID=sa;Password=123456;TrustServerCertificate=True";

        // Lấy toàn bộ phòng từ view vw_ThongTinPhong
        public DataTable GetAllPhong()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM vw_ThongTinPhong", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Thêm phòng (gọi proc ThemPhong)
        public (int Result, string Message) ThemPhong(string tenPhong, int soGhe)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("ThemPhong", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TenPhong", tenPhong);
                cmd.Parameters.AddWithValue("@SoGhe", soGhe);

                try
                {
                    cmd.ExecuteNonQuery();
                    return (0, "Thêm phòng thành công!");  // Proc của bạn trả về thông báo qua SELECT, nhưng để đơn giản, giả sử thành công nếu không lỗi
                }
                catch (SqlException ex)
                {
                    return (ex.Number, ex.Message);  // Trả về lỗi từ proc (RAISERROR)
                }
            }
        }

        // Xóa phòng (gọi proc XoaPhong)
        public (int Result, string Message) XoaPhong(int phongID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("XoaPhong", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PhongID", phongID);

                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();
                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString());
            }
        }

        // Sửa phòng(gọi proc SuaPhong)
        public (int Result, string Message) SuaPhong(int phongID, string tenPhongMoi, int? soGheMoi)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SuaPhong", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PhongID", phongID);
                cmd.Parameters.AddWithValue("@TenPhongMoi", (object)tenPhongMoi ?? DBNull.Value);  // Optional
                cmd.Parameters.AddWithValue("@SoGheMoi", (object)soGheMoi ?? DBNull.Value);  // Optional

                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();
                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString());
            }
        }

        // Lấy lịch chiếu theo PhongID (NULL để lấy tất cả)
        public DataTable GetLichChieuTheoPhong(int? phongID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM fn_LayLichChieuTheoPhong(@PhongID)", conn);
                cmd.Parameters.AddWithValue("@PhongID", (object)phongID ?? DBNull.Value);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Đếm số lịch chiếu theo PhongID (chỉ hỗ trợ khi có PhongID)
        public int DemSoSuatChieuTheoPhong(int phongID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT dbo.fn_DemSoSuatChieuPhong(@PhongID)", conn);
                cmd.Parameters.AddWithValue("@PhongID", phongID);
                object result = cmd.ExecuteScalar();
                return result == null ? -1 : Convert.ToInt32(result);
            }
        }

        public List<LichSuPhong> GetLichSuPhong()
        {
            List<LichSuPhong> lichSuList = new List<LichSuPhong>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM vw_LichSuPhong";
                SqlCommand cmd = new SqlCommand(query, conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lichSuList.Add(new LichSuPhong
                        {
                            LichSuID = reader.GetInt32(0),
                            PhongID = reader.GetInt32(1),
                            TenPhong = reader.GetString(2),
                            SoGhe = reader.GetInt32(3),
                            ThaoTac = reader.GetString(4),
                            NgayThaoTac = reader.GetDateTime(5),
                            NguoiThaoTac = reader.IsDBNull(6) ? null : reader.GetString(6)
                        });
                    }
                }
            }
            return lichSuList;
        }

        public List<Phong> GetPhongTrong(DateTime thoiGianBatDau, DateTime thoiGianKetThuc)
        {
            List<Phong> phongList = new List<Phong>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM fn_LayPhongTrong(@ThoiGianBatDau, @ThoiGianKetThuc)", conn))
                    {
                        cmd.Parameters.AddWithValue("@ThoiGianBatDau", thoiGianBatDau);
                        cmd.Parameters.AddWithValue("@ThoiGianKetThuc", thoiGianKetThuc);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                phongList.Add(new Phong
                                {
                                    PhongID = reader.GetInt32(reader.GetOrdinal("PhongID")),
                                    TenPhong = reader.GetString(reader.GetOrdinal("TenPhong")),
                                    SoGhe = reader.GetInt32(reader.GetOrdinal("SoGhe"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách phòng trống: {ex.Message}");
            }
            return phongList;
        }

        public DataTable GetPhongFiltered(string searchTerm)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_GetPhongFiltered", conn);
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
