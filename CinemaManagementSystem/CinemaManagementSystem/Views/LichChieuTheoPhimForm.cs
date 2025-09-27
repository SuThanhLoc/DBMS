using CinemaManagementSystem.Controllers;
using CinemaManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagementSystem.Views
{
    public partial class LichChieuTheoPhimForm : Form
    {
        private PhimController controller = new PhimController();
        private int? selectedPhimID; // Nhận từ UcQuanLyPhim
        public LichChieuTheoPhimForm(int? phimID = null)
        {
            InitializeComponent();
            selectedPhimID = phimID;
        }
        private void RefreshData()
        {

            // Load dữ liệu vào DataGridView
            var dt = controller.GetLichChieuTheoPhim(selectedPhimID);
            dgv_LichChieuTheoPhim.DataSource = dt;



            // Load tổng số lịch chiếu
            int tongSo = controller.DemSoSuatChieuTheoPhim(selectedPhimID.Value);
            if (tongSo > 0)
            {
                lb_TongSoLichChieu.Text = $"Tổng số lịch chiếu: {tongSo}";
            }
            else
            {
                lb_TongSoLichChieu.Text = $"Phim chưa có suất chiếu.";
            }
        }
        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LichChieuTheoPhimForm_Load(object sender, EventArgs e)
        {
            RefreshData();

        }
    }
}
