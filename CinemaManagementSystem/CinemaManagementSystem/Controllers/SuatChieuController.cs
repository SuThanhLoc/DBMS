using CinemaManagementSystem.DAL;
using CinemaManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace CinemaManagementSystem.Controllers
{
    public class SuatChieuController
    {
        private SuatChieuDAL dal = new SuatChieuDAL();

        // Lấy danh sách suất chiếu
        public DataTable GetAllSuatChieu()
        {
            return dal.GetAllSuatChieu();
        }

        // Lấy danh sách phim
        public DataTable GetAllPhim()
        {
            return dal.GetAllPhim();
        }

        // Lấy danh sách phòng
        public DataTable GetAllPhong()
        {
            return dal.GetAllPhong();
        }

        // Lấy ảnh phim theo TenPhim
        public byte[] GetAnhPhimByTenPhim(string tenPhim)
        {
            return dal.GetAnhPhimByTenPhim(tenPhim);
        }

        // Thêm suất chiếu
        public (int Result, string Message) AddSuatChieu(int phimID, int phongID, DateTime thoiGianBatDau, decimal giaVe)
        {
            return dal.ThemSuatChieu(phimID, phongID, thoiGianBatDau, giaVe);
        }

        // Xóa suất chiếu
        public (int Result, string Message) DeleteSuatChieu(int suatChieuID)
        {
            return dal.XoaSuatChieu(suatChieuID);
        }

        // Sửa suất chiếu
        public (int Result, string Message) UpdateSuatChieu(int suatChieuID, int? phimID = null, int? phongID = null, DateTime? thoiGianBatDau = null, decimal? giaVe = null, int? soGheConLai = null)
        {
            return dal.SuaSuatChieu(suatChieuID, phimID, phongID, thoiGianBatDau, giaVe, soGheConLai);
        }

        // Lấy danh sách suất chiếu theo khoảng thời gian
        public DataTable GetLichChieuTheoKhoangThoiGian(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            return dal.GetLichChieuTheoKhoangThoiGian(ngayBatDau, ngayKetThuc);
        }

        // Đếm số suất chiếu theo khoảng thời gian
        public int DemSoSuatChieuTheoKhoangThoiGian(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            return dal.DemSoSuatChieuTheoKhoangThoiGian(ngayBatDau, ngayKetThuc);
        }

        public List<LichSuSuatChieu> GetLichSuSuatChieu()
        {
            return dal.GetLichSuSuatChieu();
        }

        public DataTable GetSuatChieuFiltered(string searchTerm)
        {
            return dal.GetSuatChieuFiltered(searchTerm);
        }
    }
}