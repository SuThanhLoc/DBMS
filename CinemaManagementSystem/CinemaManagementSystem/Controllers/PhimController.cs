using CinemaManagementSystem.DAL;
using CinemaManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace CinemaManagementSystem.Controllers
{
    public class PhimController
    {
        private PhimDAL dal = new PhimDAL();

        // Lấy toàn bộ phim
        public DataTable GetAllPhim()
        {
            return dal.GetAllPhim();
        }

        // Thêm phim
        public (int Result, string Message, byte[] AnhPhim) AddPhim(string tenPhim, string theLoai, string daoDien, int thoiLuong, string moTa, byte[] anhPhim)
        {
            return dal.ThemPhim(tenPhim, theLoai, daoDien, thoiLuong, moTa, anhPhim);
        }

        // Xóa phim
        public (int Result, string Message) DeletePhim(int phimID)
        {
            return dal.XoaPhim(phimID);
        }

        // Sửa phim
        public (int Result, string Message) UpdatePhim(int phimID, string tenPhimMoi, string theLoaiMoi, string daoDienMoi, int? thoiLuongMoi, string moTaMoi, byte[] anhPhimMoi)
        {
            return dal.SuaPhim(phimID, tenPhimMoi, theLoaiMoi, daoDienMoi, thoiLuongMoi, moTaMoi, anhPhimMoi);
        }

        // Lấy ảnh phim
        public byte[] GetAnhPhim(int phimID)
        {
            return dal.GetAnhPhim(phimID);
        }

        // Lấy danh sách suất chiếu theo PhimID
        public DataTable GetLichChieuTheoPhim(int? phimID)
        {
            return dal.GetLichChieuTheoPhim(phimID);
        }

        // Đếm số suất chiếu theo PhimID
        public int DemSoSuatChieuTheoPhim(int phimID)
        {
            return dal.DemSoSuatChieuTheoPhim(phimID);
        }

        // Lấy lịch sử phim
        public List<LichSuPhim> GetLichSuPhim()
        {
            return dal.GetLichSuPhim();
        }
        public DataTable GetPhimFiltered(string searchTerm)
        {
            return dal.GetPhimFiltered(searchTerm);
        }
    }
}