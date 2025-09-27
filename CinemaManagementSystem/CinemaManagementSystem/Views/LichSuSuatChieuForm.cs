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
    public partial class LichSuSuatChieuForm : Form
    {
        private SuatChieuController controller = new SuatChieuController();
        public LichSuSuatChieuForm()
        {
            InitializeComponent();
            dgv_LichSuSuatChieu.AllowUserToAddRows = false;
            // Load dữ liệu lịch sử
            LoadLichSuSuatChieu();
        }

        private void LoadLichSuSuatChieu()
        {
            try
            {
                var lichSuList = controller.GetLichSuSuatChieu();
                DataTable dt = new DataTable();
                dt.Columns.Add("LichSuID", typeof(int));
                dt.Columns.Add("SuatChieuID", typeof(int));
                dt.Columns.Add("PhimID", typeof(int));
                dt.Columns.Add("PhongID", typeof(int));
                dt.Columns.Add("ThoiGianBatDau", typeof(DateTime));
                dt.Columns.Add("ThoiGianKetThuc", typeof(DateTime));
                dt.Columns.Add("GiaVe", typeof(decimal));
                dt.Columns.Add("SoGheConLai", typeof(int));
                dt.Columns.Add("ThaoTac", typeof(string));
                dt.Columns.Add("NgayThaoTac", typeof(DateTime));
                dt.Columns.Add("NguoiThaoTac", typeof(string));

                foreach (var item in lichSuList)
                {
                    dt.Rows.Add(
                        item.LichSuID,
                        item.SuatChieuID,
                        item.PhimID,
                        item.PhongID,
                        item.ThoiGianBatDau,
                        item.ThoiGianKetThuc,
                        item.GiaVe,
                        item.SoGheConLai,
                        item.ThaoTac,
                        item.NgayThaoTac,
                        item.NguoiThaoTac
                    );
                }

                dgv_LichSuSuatChieu.DataSource = dt;

                // Ẩn các cột không cần thiết
                if (dgv_LichSuSuatChieu.Columns.Contains("LichSuID"))
                    dgv_LichSuSuatChieu.Columns["LichSuID"].Visible = false;
                if (dgv_LichSuSuatChieu.Columns.Contains("SuatChieuID"))
                    dgv_LichSuSuatChieu.Columns["SuatChieuID"].Visible = false;
                if (dgv_LichSuSuatChieu.Columns.Contains("PhimID"))
                    dgv_LichSuSuatChieu.Columns["PhimID"].Visible = false;
                if (dgv_LichSuSuatChieu.Columns.Contains("PhongID"))
                    dgv_LichSuSuatChieu.Columns["PhongID"].Visible = false;

                // Đặt tiêu đề cột thân thiện
                if (dgv_LichSuSuatChieu.Columns.Contains("ThoiGianBatDau"))
                    dgv_LichSuSuatChieu.Columns["ThoiGianBatDau"].HeaderText = "Thời Gian Bắt Đầu";
                if (dgv_LichSuSuatChieu.Columns.Contains("ThoiGianKetThuc"))
                    dgv_LichSuSuatChieu.Columns["ThoiGianKetThuc"].HeaderText = "Thời Gian Kết Thúc";
                if (dgv_LichSuSuatChieu.Columns.Contains("GiaVe"))
                    dgv_LichSuSuatChieu.Columns["GiaVe"].HeaderText = "Giá Vé";
                if (dgv_LichSuSuatChieu.Columns.Contains("SoGheConLai"))
                    dgv_LichSuSuatChieu.Columns["SoGheConLai"].HeaderText = "Số Ghế Còn Lại";
                if (dgv_LichSuSuatChieu.Columns.Contains("ThaoTac"))
                    dgv_LichSuSuatChieu.Columns["ThaoTac"].HeaderText = "Thao Tác";
                if (dgv_LichSuSuatChieu.Columns.Contains("NgayThaoTac"))
                    dgv_LichSuSuatChieu.Columns["NgayThaoTac"].HeaderText = "Ngày Thao Tác";
                if (dgv_LichSuSuatChieu.Columns.Contains("NguoiThaoTac"))
                    dgv_LichSuSuatChieu.Columns["NguoiThaoTac"].HeaderText = "Người Thao Tác";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải lịch sử suất chiếu: {ex.Message}", "Lỗi");
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
