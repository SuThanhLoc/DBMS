using CinemaManagementSystem.Controllers;
using CinemaManagementSystem.Views;
using CinemaManagementSystem.Views.UserControls;
using System;
using System.Data;
using System.Windows.Forms;
using CinemaManagementSystem.DAL;

namespace CinemaManagementSystem.UserControls
{
    public partial class UcQuanLyPhong : UserControl
    {
        private PhongController controller = new PhongController();
        private readonly PhongDAL phongDAL;
        private int selectedPhongID = -1;  // Lưu ID phòng được chọn
        private string mode = "";  // "add", "edit", "delete"
        public UcQuanLyPhong()
        {
            InitializeComponent();
            phongDAL = new PhongDAL();
            LoadPhongChieu();  // Load mặc định
            tb_TimKiem.TextChanged += tb_TimKiem_TextChanged;
        }

        private void UcQuanLyPhong_Load(object sender, EventArgs e)
        {
            // Disable textbox và btn_Luu
            tb_TenPhong.ReadOnly = true;
            tb_SoGhe.ReadOnly = true;
            btn_Luu.Visible = false;
            RefreshDgv();

            // Phân quyền: Nhân viên không được thêm/xóa/sửa phòng
            if (SessionContext.IsNhanVien)
            {
                btn_ThemPhong.Enabled = false;
                btn_XoaPhong.Enabled = false;
                btn_SuaPhong.Enabled = false;
                btn_Luu.Enabled = false;
            }
        }
        private void RefreshDgv()
        {
            dgv_Phong.DataSource = controller.GetAllPhong();
        }
        private void dgv_Phong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the clicked row is valid (not header, not empty, not the new row placeholder)
            if (e.RowIndex >= 0 && e.RowIndex < dgv_Phong.Rows.Count && !dgv_Phong.Rows[e.RowIndex].IsNewRow)
            {
                btn_Luu.Visible = false;
                // Ensure the cell value is not null before converting
                if (dgv_Phong.Rows[e.RowIndex].Cells["PhongID"].Value != null)
                {
                    selectedPhongID = Convert.ToInt32(dgv_Phong.Rows[e.RowIndex].Cells["PhongID"].Value);
                    tb_TenPhong.Text = dgv_Phong.Rows[e.RowIndex].Cells["TenPhong"].Value?.ToString() ?? "";
                    tb_SoGhe.Text = dgv_Phong.Rows[e.RowIndex].Cells["SoGhe"].Value?.ToString() ?? "";
                }
                else
                {
                    // Reset fields if the cell value is null
                    selectedPhongID = -1;
                    tb_TenPhong.Text = "";
                    tb_SoGhe.Text = "";
                }
            }
            else
            {
                // Reset fields if an invalid row is clicked
                selectedPhongID = -1;
                tb_TenPhong.Text = "";
                tb_SoGhe.Text = "";
            }
        }

        private void btn_ThemPhong_Click(object sender, EventArgs e)
        {
            btn_Luu.Visible = true;
            mode = "add";
            tb_TenPhong.Text = "";
            tb_SoGhe.Text = "";
            tb_TenPhong.ReadOnly = false; // Cho phép chỉnh sửa
            tb_SoGhe.ReadOnly = false;   // Cho phép chỉnh sửa
            btn_Luu.Enabled = true;
            selectedPhongID = -1;  // Reset ID
        }

        private void btn_XoaPhong_Click(object sender, EventArgs e)
        {
            if (selectedPhongID == -1)
            {
                MessageBox.Show("Vui lòng chọn một phòng từ danh sách!");
                return;
            }
            btn_Luu.Visible = true;
            mode = "delete";
            tb_TenPhong.ReadOnly = true; // Giữ chỉ đọc
            tb_SoGhe.ReadOnly = true;   // Giữ chỉ đọc
            btn_Luu.Enabled = true;
        }

        private void btn_SuaPhong_Click(object sender, EventArgs e)
        {
            if (selectedPhongID == -1)
            {
                MessageBox.Show("Vui lòng chọn một phòng từ danh sách!");
                return;
            }
            btn_Luu.Visible = true;
            mode = "edit";
            tb_TenPhong.ReadOnly = false; // Cho phép chỉnh sửa
            tb_SoGhe.ReadOnly = false;   // Cho phép chỉnh sửa
            btn_Luu.Enabled = true;
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            int result;
            string message;

            if (mode == "add")
            {
                if (string.IsNullOrWhiteSpace(tb_TenPhong.Text) || !int.TryParse(tb_SoGhe.Text, out int soGhe))
                {
                    MessageBox.Show("Dữ liệu không hợp lệ!");
                    return;
                }
                (result, message) = controller.AddPhong(tb_TenPhong.Text, soGhe);
            }
            else if (mode == "delete")
            {
                (result, message) = controller.DeletePhong(selectedPhongID);
            }
            else if (mode == "edit")
            {
                int? soGheMoi = int.TryParse(tb_SoGhe.Text, out int sg) ? sg : (int?)null;
                string tenPhongMoi = string.IsNullOrWhiteSpace(tb_TenPhong.Text) ? null : tb_TenPhong.Text;
                (result, message) = controller.UpdatePhong(selectedPhongID, tenPhongMoi, soGheMoi);
            }
            else
            {
                return;
            }

            if (result == 0)
            {
                MessageBox.Show(message, "Thành công");
                RefreshDgv();
                tb_TenPhong.Text = "";
                tb_SoGhe.Text = "";
                tb_TenPhong.ReadOnly = true; // Đặt lại thành chỉ đọc
                tb_SoGhe.ReadOnly = true;   // Đặt lại thành chỉ đọc
                btn_Luu.Enabled = false;
                selectedPhongID = -1;
                mode = "";
            }
            else
            {
                MessageBox.Show(message, "Lỗi");
            }
        }

        private void btn_LaySuatChieu_Click(object sender, EventArgs e)
        {
            if (selectedPhongID <= 0)
            {
                MessageBox.Show("Vui lòng chọn phòng từ danh sách!", "Thông báo");
                return;
            }
            LichChieuTheoPhongForm lctp = new LichChieuTheoPhongForm(selectedPhongID);
            lctp.ShowDialog();
        }

        private void btn_XemLichSu_Click(object sender, EventArgs e)
        {
            LichSuPhongForm form = new LichSuPhongForm(selectedPhongID);
            form.ShowDialog();
        }

        private void LoadPhongChieuFiltered(string searchTerm = null)
        {
            try
            {
                DataTable phongChieuTable = phongDAL.GetPhongFiltered(searchTerm);

                // Gán DataTable vào DataGridView
                dgv_Phong.DataSource = phongChieuTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phòng chiếu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void tb_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = tb_TimKiem.Text.Trim();
            LoadPhongChieuFiltered(searchTerm);
        }
        private void LoadPhongChieu()
        {
            LoadPhongChieuFiltered(null);
        }
    }
}
