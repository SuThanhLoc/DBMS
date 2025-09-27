using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagementSystem.Models
{
    public class LichSuSuatChieu
    {
        public int LichSuID { get; set; }
        public int SuatChieuID { get; set; }
        public int PhimID { get; set; }
        public int PhongID { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime? ThoiGianKetThuc { get; set; }
        public decimal GiaVe { get; set; }
        public int SoGheConLai { get; set; }
        public string ThaoTac { get; set; }
        public DateTime NgayThaoTac { get; set; }
        public string NguoiThaoTac { get; set; }
    }
}
