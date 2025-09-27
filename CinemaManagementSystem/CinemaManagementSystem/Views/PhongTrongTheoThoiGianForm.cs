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
    public partial class PhongTrongTheoThoiGianForm : Form
    {
        private readonly PhongController phongController;

        public PhongTrongTheoThoiGianForm()
        {
            InitializeComponent();
            phongController = new PhongController();
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtp_KetThuc.Value <= dtp_BatDau.Value)
                {
                    MessageBox.Show("Thời gian kết thúc phải lớn hơn thời gian bắt đầu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var phongList = phongController.GetPhongTrong(dtp_BatDau.Value, dtp_KetThuc.Value);
                dgv_PhongTrong.DataSource = phongList;

                // Định dạng cột
                dgv_PhongTrong.Columns["PhongID"].HeaderText = "Mã Phòng";
                dgv_PhongTrong.Columns["TenPhong"].HeaderText = "Tên Phòng";
                dgv_PhongTrong.Columns["SoGhe"].HeaderText = "Số Ghế";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm phòng trống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
