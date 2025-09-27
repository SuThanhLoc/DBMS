using CinemaManagementSystem.Controllers;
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
    public partial class LichChieuTheoPhongForm : Form
    {
        private PhongController controller = new PhongController();
        private int? selectedPhongID; // Nhận từ UcQuanLyPhong
        public LichChieuTheoPhongForm(int? phongID = null)
        {
            InitializeComponent();
            selectedPhongID = phongID;
        }

        private void RefreshData()
        {
            // Kiểm tra nếu chưa chọn phòng
            if (!selectedPhongID.HasValue || selectedPhongID <= 0)
            {
                dgv_LichChieuTheoPhong.DataSource = null;
                lb_TongSoLichChieu.Text = "Vui lòng chọn phòng để xem lịch chiếu.";
                return;
            }

            // Load dữ liệu vào DataGridView
            var dt = controller.GetLichChieuTheoPhong(selectedPhongID);
            dgv_LichChieuTheoPhong.DataSource = dt;

            // Ẩn cột SuatChieuID
            if (dgv_LichChieuTheoPhong.Columns.Contains("SuatChieuID"))
            {
                dgv_LichChieuTheoPhong.Columns["SuatChieuID"].Visible = false;
            }

            // Định dạng cột
            if (dgv_LichChieuTheoPhong.Columns.Contains("ThoiGianBatDau"))
            {
                dgv_LichChieuTheoPhong.Columns["ThoiGianBatDau"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgv_LichChieuTheoPhong.Columns.Contains("ThoiGianKetThuc"))
            {
                dgv_LichChieuTheoPhong.Columns["ThoiGianKetThuc"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgv_LichChieuTheoPhong.Columns.Contains("GiaVe"))
            {
                dgv_LichChieuTheoPhong.Columns["GiaVe"].DefaultCellStyle.Format = "N0"; // Format tiền tệ
            }

            // Load tổng số lịch chiếu
            int tongSo = controller.DemSoSuatChieuTheoPhong(selectedPhongID);
            lb_TongSoLichChieu.Text = tongSo >= 0 ? $"Tổng số lịch chiếu: {tongSo}" : "Phòng không tồn tại";
        }

        private void LichChieuTheoPhongForm_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
