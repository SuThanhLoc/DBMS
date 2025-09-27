using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagementSystem.Models
{
    public class SuatChieu
    {
        public int SuatChieuID { get; set; }
        public string TenPhim { get; set; }
        public string TenPhong { get; set; }
        public System.DateTime ThoiGianBatDau { get; set; }
        public System.DateTime ThoiGianKetThuc { get; set; }
        public decimal GiaVe { get; set; }
        public int SoGheConLai { get; set; }
    }
}
