using CinemaManagementSystem.UserControls;
using CinemaManagementSystem.Views.UserControls;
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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            UcTrangChu uc = new UcTrangChu();
            addUserControl(uc);

            // Áp dụng phân quyền cho menu chính theo role hiện tại
            // Nhân viên không được quản lý tài khoản
            if (SessionContext.IsNhanVien)
            {
                btn_QLTaiKhoan.Visible = false;
            }
            // Quản lý: giữ nguyên tất cả
        }

        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panelContainer.Controls.Clear();
            panelContainer.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btn_TrangChu_Click(object sender, EventArgs e)
        {
            UcTrangChu uc = new UcTrangChu();
            addUserControl(uc);
        }

        private void btn_QLPhong_Click(object sender, EventArgs e)
        {
            // Nhân viên vẫn có thể xem, nhưng không sửa
            UcQuanLyPhong uc = new UcQuanLyPhong();
            addUserControl(uc);
        }

        private void btn_QLPhim_Click(object sender, EventArgs e)
        {
            UcQuanLyPhim uc = new UcQuanLyPhim();
            addUserControl(uc);
        }

        private void QLSuatChieu_Click(object sender, EventArgs e)
        {
            UcQuanLySuatChieu uc = new UcQuanLySuatChieu();
            addUserControl(uc);
        }

        private void btn_QLVe_Click(object sender, EventArgs e)
        {
            UcQuanLyVe uc = new UcQuanLyVe();
            addUserControl(uc);
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_QLTaiKhoan_Click(object sender, EventArgs e)
        {
            if (!SessionContext.IsQuanLy)
            {
                MessageBox.Show("Chỉ Quản Lý mới được vào mục này.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UcQuanLyTaiKhoan uc = new UcQuanLyTaiKhoan();
            addUserControl(uc);
        }
    }
}
