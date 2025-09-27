using CinemaManagementSystem.Controllers;
using Guna.UI2.AnimatorNS;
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
    public partial class LichChieuTheoThoiGianForm : Form
    {
        private SuatChieuController controller = new SuatChieuController();
        public LichChieuTheoThoiGianForm()
        {
            InitializeComponent();
            // Cấu hình DateTimePicker
            dtp_BatDau.Format = DateTimePickerFormat.Custom;
            dtp_BatDau.CustomFormat = "dd/MM/yyyy HH:mm";
            dtp_BatDau.ShowUpDown = true;
            dtp_BatDau.Value = DateTime.Now;

            dtp_KetThuc.Format = DateTimePickerFormat.Custom;
            dtp_KetThuc.CustomFormat = "dd/MM/yyyy HH:mm";
            dtp_KetThuc.ShowUpDown = true;
            dtp_KetThuc.Value = DateTime.Now.AddDays(1);
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            // Kiểm tra thời gian hợp lệ
            if (dtp_BatDau.Value > dtp_KetThuc.Value)
            {
                MessageBox.Show("Thời gian bắt đầu phải nhỏ hơn hoặc bằng thời gian kết thúc!", "Cảnh báo");
                return;
            }

            try
            {
                // Lấy danh sách suất chiếu
                DataTable dt = controller.GetLichChieuTheoKhoangThoiGian(dtp_BatDau.Value, dtp_KetThuc.Value);
                dgv_SuatChieuTheoThoiGian.DataSource = dt;

                // Ẩn cột SuatChieuID nếu có
                if (dgv_SuatChieuTheoThoiGian.Columns.Contains("SuatChieuID"))
                {
                    dgv_SuatChieuTheoThoiGian.Columns["SuatChieuID"].Visible = false;
                }

                // Đếm số suất chiếu
                int soSuatChieu = controller.DemSoSuatChieuTheoKhoangThoiGian(dtp_BatDau.Value, dtp_KetThuc.Value);
                if (soSuatChieu == -1)
                {
                    MessageBox.Show("Thời gian không hợp lệ!", "Lỗi");
                    lb_TongSoSuatChieu.Text = "Tổng số suất chiếu: 0";
                }
                else
                {
                    lb_TongSoSuatChieu.Text = $"Tổng số suất chiếu: {soSuatChieu}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm lịch chiếu: {ex.Message}", "Lỗi");
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
