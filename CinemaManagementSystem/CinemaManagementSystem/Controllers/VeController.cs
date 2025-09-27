using CinemaManagementSystem.DAL;
using System.Data;

namespace CinemaManagementSystem.Controllers
{
    public class VeController
    {
        private readonly VeDAL dal = new VeDAL();

        public DataTable GetAllVeThongTin()
        {
            return dal.GetAllVeThongTin();
        }
    }
}












