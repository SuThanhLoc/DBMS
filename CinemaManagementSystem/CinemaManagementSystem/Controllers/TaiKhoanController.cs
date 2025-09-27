using CinemaManagementSystem.DAL;

namespace CinemaManagementSystem.Controllers
{
    public class TaiKhoanController
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();

        public string LoginAndGetRole(string username, string password)
        {
            return dal.LoginAndGetRole(username, password);
        }

        public (int Result, string Message) AddTaiKhoan(string username, string password, string loaiNguoiDung)
        {
            return dal.AddTaiKhoan(username, password, loaiNguoiDung);
        }

        public (int Result, string Message) DeleteTaiKhoan(string username)
        {
            return dal.DeleteTaiKhoan(username);
        }

        public System.Data.DataTable GetAllTaiKhoan()
        {
            return dal.GetAllTaiKhoan();
        }
    }
}










