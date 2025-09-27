using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemaManagementSystem.Models
{
    public class Phong
    {
        public int PhongID { get; set; }
        public string TenPhong { get; set; }
        public int SoGhe { get; set; }

        public Phong() { }

        public Phong(int id, string ten, int soghe)
        {
            PhongID = id;
            TenPhong = ten;
            SoGhe = soghe;
        }
    }
}
