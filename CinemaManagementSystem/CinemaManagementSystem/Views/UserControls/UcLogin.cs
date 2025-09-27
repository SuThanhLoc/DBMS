using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using CinemaManagementSystem.Controllers;
using CinemaManagementSystem.Views;

namespace CinemaManagementSystem.UserControls
{
    public partial class UcLogin : UserControl
    {
        private readonly TaiKhoanController controller = new TaiKhoanController();

        public UcLogin()
        {
            InitializeComponent();
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string username = txt_Username.Text.Trim();
            string password = txt_Password.Text.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string role = controller.LoginAndGetRole(username, password);
                if (role == null) role = string.Empty;
                if (role == "Đăng nhập thất bại")
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SessionContext.CurrentUsername = username;
                SessionContext.CurrentRole = role;
                MessageBox.Show($"Đăng nhập thành công. Quyền: {role}", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MainForm mf = new MainForm();
                mf.ShowDialog();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Lỗi SQL: {ex.Message}", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}












