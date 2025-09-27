using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using CinemaManagementSystem.DAL;

namespace CinemaManagementSystem.Views
{
    public partial class MuaVeForm : Form
    {
        private int SuatChieuID;
        private VeDAL veDAL = new VeDAL();

        public MuaVeForm(int suatChieuID)
        {
            InitializeComponent();
            SuatChieuID = suatChieuID;
            tb_SDT.KeyPress += Tb_SDT_KeyPress;
        }

        private void Tb_SDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép số và phím Backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void btn_XacNhan_Click(object sender, EventArgs e)
        {
            string tenKhachHang = tb_TenKhachHang.Text.Trim();
            string soDienThoai = tb_SDT.Text.Trim();

            // Loại bỏ mọi ký tự không phải số (tùy chọn, để đảm bảo an toàn)
            soDienThoai = Regex.Replace(soDienThoai, "[^0-9]", "");
            try
            {
                var (result, message) = veDAL.ThemVe(SuatChieuID, tenKhachHang, soDienThoai);
                if (result == 0)
                {
                    MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm vé: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}