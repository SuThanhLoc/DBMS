using CinemaManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace CinemaManagementSystem.DAL
{
    public class PhimDAL
    {
        private string connectionString = @"Data Source=.;Initial Catalog=PROJECT_HQTCSDL;Persist Security Info=True;User ID=sa;Password=123456;TrustServerCertificate=True";


        // Lấy toàn bộ phim từ vw_ThongTinPhim
        public DataTable GetAllPhim()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM vw_ThongTinPhim", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Thêm phim (gọi proc ThemPhim)
        public (int Result, string Message, byte[] AnhPhim) ThemPhim(string tenPhim, string theLoai, string daoDien, int thoiLuong, string moTa, byte[] anhPhim)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("ThemPhim", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TenPhim", tenPhim);
                cmd.Parameters.AddWithValue("@TheLoai", theLoai);
                cmd.Parameters.AddWithValue("@DaoDien", daoDien);
                cmd.Parameters.AddWithValue("@ThoiLuong", thoiLuong);
                cmd.Parameters.AddWithValue("@MoTa", (object)moTa ?? DBNull.Value);

                var anhPhimParam = new SqlParameter("@AnhPhim", SqlDbType.VarBinary, -1); // -1 cho VARBINARY(MAX)
                anhPhimParam.Value = (object)anhPhim ?? DBNull.Value;
                cmd.Parameters.Add(anhPhimParam);

                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();
                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString(), anhPhim);
            }
        }

        // Xóa phim (gọi proc XoaPhim)
        public (int Result, string Message) XoaPhim(int phimID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("XoaPhim", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PhimID", phimID);

                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();
                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString());
            }
        }

        // Sửa phim (gọi proc SuaPhim)
        public (int Result, string Message) SuaPhim(int phimID, string tenPhimMoi, string theLoaiMoi, string daoDienMoi, int? thoiLuongMoi, string moTaMoi, byte[] anhPhimMoi)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SuaPhim", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PhimID", phimID);
                cmd.Parameters.AddWithValue("@TenPhimMoi", (object)tenPhimMoi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TheLoaiMoi", (object)theLoaiMoi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DaoDienMoi", (object)daoDienMoi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ThoiLuongMoi", (object)thoiLuongMoi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MoTaMoi", (object)moTaMoi ?? DBNull.Value);

                var anhPhimParam = new SqlParameter("@AnhPhimMoi", SqlDbType.VarBinary, -1);
                anhPhimParam.Value = (object)anhPhimMoi ?? DBNull.Value;
                cmd.Parameters.Add(anhPhimParam);

                SqlParameter resultParam = new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter messageParam = new SqlParameter("@Message", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(resultParam);
                cmd.Parameters.Add(messageParam);

                cmd.ExecuteNonQuery();
                return (Convert.ToInt32(resultParam.Value), messageParam.Value.ToString());
            }
        }

        // Lấy ảnh phim dưới dạng byte[] từ PhimID (để hiển thị trong PictureBox)
        public byte[] GetAnhPhim(int phimID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT AnhPhim FROM Phim WHERE PhimID = @PhimID", conn);
                cmd.Parameters.AddWithValue("@PhimID", phimID);
                object result = cmd.ExecuteScalar();
                return result as byte[];
            }
        }

        // Lấy lịch chiếu theo PhimID (NULL để lấy tất cả)
        public DataTable GetLichChieuTheoPhim(int? phimID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM fn_LayLichChieuTheoPhim(@PhimID)", conn);
                cmd.Parameters.AddWithValue("@PhimID", (object)phimID ?? DBNull.Value);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Đếm số lịch chiếu theo PhimID (chỉ hỗ trợ khi có PhimID)
        public int DemSoSuatChieuTheoPhim(int phimID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT dbo.fn_DemSoSuatChieuPhim(@PhimID)", conn);
                cmd.Parameters.AddWithValue("@PhimID", phimID);
                object result = cmd.ExecuteScalar();
                return result == null ? -1 : Convert.ToInt32(result);
            }
        }

        // Lấy lịch sử phim
        public List<LichSuPhim> GetLichSuPhim()
        {
            List<LichSuPhim> lichSuList = new List<LichSuPhim>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM vw_LichSuPhim";
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lichSuList.Add(new LichSuPhim
                        {
                            LichSuID = reader.GetInt32(0),
                            PhimID = reader.GetInt32(1),
                            TenPhim = reader.GetString(2),
                            TheLoai = reader.GetString(3),
                            DaoDien = reader.GetString(4),
                            ThoiLuong = reader.GetInt32(5),
                            MoTa = reader.IsDBNull(6) ? null : reader.GetString(6),
                            ThaoTac = reader.GetString(7),
                            NgayThaoTac = reader.GetDateTime(8),
                            NguoiThaoTac = reader.IsDBNull(9) ? null : reader.GetString(9)
                        });
                    }
                }
            }
            return lichSuList;
        }

        public DataTable GetPhimFiltered(string searchTerm)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_GetPhimFiltered", conn);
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