using CinemaManagementSystem.DAL;
using CinemaManagementSystem.Models;
using CinemaManagementSystem.UserControls;
using System;
using System.Collections.Generic;
using System.Data;
namespace CinemaManagementSystem.Controllers
{
    public class PhongController
    {
        private PhongDAL dal = new PhongDAL();

        // Lấy toàn bộ phòng
        public DataTable GetAllPhong()
        {
            return dal.GetAllPhong();
        }

        // Thêm phòng
        public (int Result, string Message) AddPhong(string tenPhong, int soGhe)
        {
            return dal.ThemPhong(tenPhong, soGhe);
        }

        // Xóa phòng
        public (int Result, string Message) DeletePhong(int phongID)
        {
            return dal.XoaPhong(phongID);
        }

        // Sửa phòng
        public (int Result, string Message) UpdatePhong(int phongID, string tenPhongMoi, int? soGheMoi)
        {
            return dal.SuaPhong(phongID, tenPhongMoi, soGheMoi);
        }

        // Lấy lịch chiếu theo PhongID (NULL để lấy tất cả)
        public DataTable GetLichChieuTheoPhong(int? phongID)
        {
            return dal.GetLichChieuTheoPhong(phongID);
        }

        // Đếm số lịch chiếu theo PhongID (trả về -1 nếu không hợp lệ)
        public int DemSoSuatChieuTheoPhong(int? phongID)
        {
            if (!phongID.HasValue || phongID <= 0)
            {
                return -1; // Không hợp lệ, cần chọn phòng
            }
            return dal.DemSoSuatChieuTheoPhong(phongID.Value);
        }

        public List<LichSuPhong> GetLichSuPhong()
        {
            return dal.GetLichSuPhong();
        }

        public List<Phong> GetPhongTrong(DateTime thoiGianBatDau, DateTime thoiGianKetThuc)
        {
            try
            {
                return dal.GetPhongTrong(thoiGianBatDau, thoiGianKetThuc);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách phòng trống: {ex.Message}");
            }
        }
    }
}
