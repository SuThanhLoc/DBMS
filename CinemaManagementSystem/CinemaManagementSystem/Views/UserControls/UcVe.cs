using CinemaManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagementSystem.Views.UserControls
{
    public partial class UcVe : UserControl
    {
        public int SuatChieuID { get; set; } // Lưu SuatChieuID để sử dụng khi mua vé
        public UcVe()
        {
            InitializeComponent();
            // Thêm hiệu ứng hover cho ảnh
            pb_Anh.MouseEnter += Pb_Anh_MouseEnter;
            pb_Anh.MouseLeave += Pb_Anh_MouseLeave;
        }
        public void LoadSuatChieu(int suatChieuID, string tenPhim, string theLoai, DateTime thoiGianBatDau, decimal giaVe, byte[] anhPhim)
        {
            SuatChieuID = suatChieuID;
            lb_TenPhim.Text = tenPhim;
            lb_TheLoai.Text = theLoai;
            lb_ThoiGianBatDau.Text = thoiGianBatDau.ToString("dd/MM/yyyy HH:mm");
            btn_MuaVe.Text = giaVe.ToString("C", new System.Globalization.CultureInfo("vi-VN")); // Hiển thị giá vé dạng tiền tệ VN

            // Load ảnh phim
            if (anhPhim != null && anhPhim.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(anhPhim))
                {
                    pb_Anh.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pb_Anh.Image = null; // Hoặc ảnh mặc định
            }
        }
        private void btn_MuaVe_Click(object sender, EventArgs e)
        {
            MuaVeForm muaVeForm = new MuaVeForm(SuatChieuID);
            muaVeForm.ShowDialog();
        }

        private void Pb_Anh_MouseEnter(object sender, EventArgs e)
        {
            // Hiệu ứng nẩy lên khi hover
            pb_Anh.Size = new Size(pb_Anh.Width + 10, pb_Anh.Height + 10);
            pb_Anh.Location = new Point(pb_Anh.Location.X - 5, pb_Anh.Location.Y - 5);
            
            // Thêm shadow effect
            pb_Anh.ShadowDecoration.Enabled = true;
            pb_Anh.ShadowDecoration.Color = Color.FromArgb(100, 0, 0, 0);
        }

        private void Pb_Anh_MouseLeave(object sender, EventArgs e)
        {
            // Trở về kích thước ban đầu
            pb_Anh.Size = new Size(pb_Anh.Width - 10, pb_Anh.Height - 10);
            pb_Anh.Location = new Point(pb_Anh.Location.X + 5, pb_Anh.Location.Y + 5);
            
            // Tắt shadow effect
            pb_Anh.ShadowDecoration.Enabled = false;
        }
    }
}
