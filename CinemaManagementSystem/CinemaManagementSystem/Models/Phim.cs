using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagementSystem.Models
{
    public class Phim
    {
        public int PhimID { get; set; }
        public string TenPhim { get; set; }
        public string TheLoai { get; set; }
        public string DaoDien { get; set; }
        public int ThoiLuong { get; set; }
        public string MoTa { get; set; }
        public byte[] AnhPhim { get; set; }
    }
}
