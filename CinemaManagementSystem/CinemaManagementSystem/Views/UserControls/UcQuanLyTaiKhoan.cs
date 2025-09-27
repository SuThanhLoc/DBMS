using System;
using System.Windows.Forms;
using CinemaManagementSystem.Controllers;

namespace CinemaManagementSystem.UserControls
{
    public partial class UcQuanLyTaiKhoan : UserControl
    {
        private readonly TaiKhoanController controller = new TaiKhoanController();

        public UcQuanLyTaiKhoan()
        {
            InitializeComponent();
            // Phân quyền: chỉ QuanLy mới được quản lý tài khoản
            if (!SessionContext.IsQuanLy)
            {
                //this.Enabled = false;
                MessageBox.Show("Bạn không có quyền truy cập mục Quản Lý Tài Khoản.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                LoadTaiKhoanData();
            }
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            string username = txt_Username.Text.Trim();
            string password = txt_Password.Text.Trim();
            string role = (cb_Role.SelectedItem?.ToString() ?? "").Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (result, message) = controller.AddTaiKhoan(username, password, role);
            if (result == 0)
            {
                MessageBox.Show(message, "Tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTaiKhoanData(); // Làm mới dữ liệu sau khi thêm
                ClearInputs();
            }
            else
                MessageBox.Show(message, "Tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có hàng nào được chọn trong DataGridView không
            if (dgv_TaiKhoan.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản từ danh sách để xóa.", "Tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy tên người dùng từ hàng được chọn
            string username = dgv_TaiKhoan.SelectedRows[0].Cells["Username"].Value?.ToString()?.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Không thể lấy thông tin tài khoản từ danh sách.", "Tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show($"Xóa tài khoản '{username}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var (result, message) = controller.DeleteTaiKhoan(username);
            if (result == 0)
            {
                MessageBox.Show(message, "Tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTaiKhoanData(); // Làm mới dữ liệu sau khi xóa
                ClearInputs();
            }
            else
                MessageBox.Show(message, "Tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            LoadTaiKhoanData();
        }

        private void LoadTaiKhoanData()
        {
            try
            {
                var data = controller.GetAllTaiKhoan();
                dgv_TaiKhoan.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txt_Username.Text = "";
            txt_Password.Text = "";
            cb_Role.SelectedIndex = -1;
        }
    }
}








