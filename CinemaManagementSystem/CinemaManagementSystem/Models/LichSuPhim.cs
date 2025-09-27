using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagementSystem.Models
{
    public class LichSuPhim
    {
        public int LichSuID { get; set; }
        public int PhimID { get; set; }
        public string TenPhim { get; set; }
        public string TheLoai { get; set; }
        public string DaoDien { get; set; }
        public int ThoiLuong { get; set; }
        public string MoTa { get; set; }
        public string ThaoTac { get; set; }
        public DateTime NgayThaoTac { get; set; }
        public string NguoiThaoTac { get; set; }
    }
}
