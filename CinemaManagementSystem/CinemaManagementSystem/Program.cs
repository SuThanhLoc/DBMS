using CinemaManagementSystem.UserControls;
using CinemaManagementSystem.Views;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string connString = "Data Source=.;Initial Catalog=PROJECT_HQTCSDL;UserId=sa;Password=123456";
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    Console.WriteLine("Kết nối thành công!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi kết nối: " + ex.Message);
            }
            Form formContainer = new Form();
            formContainer.Text = "Ứng dụng Đăng nhập"; // Đặt tiêu đề cho Form
            formContainer.Size = new System.Drawing.Size(500, 320); // Đặt kích thước
            formContainer.StartPosition = FormStartPosition.CenterScreen;

            // 2. Tạo một thể hiện (instance) của UserControl
            UcLogin loginControl = new UcLogin();

            // 3. Đặt UserControl vào Form
            loginControl.Dock = DockStyle.Fill; // Để nó lấp đầy Form
            formContainer.Controls.Add(loginControl);
            Application.Run(formContainer);
        }
    }
}
