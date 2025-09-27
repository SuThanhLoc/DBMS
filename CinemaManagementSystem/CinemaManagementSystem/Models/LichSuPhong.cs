using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagementSystem.Models
{
    public class LichSuPhong
    {
        public int LichSuID { get; set; }
        public int PhongID { get; set; }
        public string TenPhong { get; set; }
        public int SoGhe { get; set; }
        public string ThaoTac { get; set; }
        public DateTime NgayThaoTac { get; set; }
        public string NguoiThaoTac { get; set; }
    }
}
