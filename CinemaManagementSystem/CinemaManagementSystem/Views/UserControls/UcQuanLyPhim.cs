using CinemaManagementSystem.Controllers;
using CinemaManagementSystem.Views;
using Guna.UI2.AnimatorNS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagementSystem.UserControls
{
    public partial class UcQuanLyPhim : UserControl
    {
        private PhimController controller = new PhimController();
        private int selectedPhimID = -1; // Lưu ID phim được chọn
        private string mode = ""; // "add", "edit", "delete"
        private byte[] currentAnhPhim = null; // Lưu ảnh tạm khi chọn, chỉ lưu vào DB khi ThucHienThaoTac
        public UcQuanLyPhim()
        {
            InitializeComponent();
        }
        private void UcQuanLyPhim_Load(object sender, EventArgs e)
        {
            // Disable textbox, ẩn btn_ChonAnh và btn_ThucHienThaoTac
            DisableTextBoxes();
            btn_ChonAnh.Visible = false;
            btn_ThucHienThaoTac.Visible = false;
            pb_AnhPhim.Image = null; // Xóa ảnh
            LoadPhim();

            RefreshDgv();

            // Phân quyền: Nhân viên không được thêm/xóa/sửa phim
            if (SessionContext.IsNhanVien)
            {
                btn_ThemPhim.Enabled = false;
                btn_XoaPhim.Enabled = false;
                btn_SuaPhim.Enabled = false;
                btn_ThucHienThaoTac.Enabled = false;
                btn_ChonAnh.Enabled = false;
            }
        }

        private void dgv_Phim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgv_Phim.Rows.Count && !dgv_Phim.Rows[e.RowIndex].IsNewRow)
            {
                // Kiểm tra xem ô PhimID có giá trị hợp lệ không
                if (dgv_Phim.Rows[e.RowIndex].Cells["PhimID"].Value != null && int.TryParse(dgv_Phim.Rows[e.RowIndex].Cells["PhimID"].Value.ToString(), out int phimID))
                {
                    selectedPhimID = phimID;
                    tb_TenPhim.Text = dgv_Phim.Rows[e.RowIndex].Cells["TenPhim"].Value?.ToString() ?? "";
                    tb_TheLoai.Text = dgv_Phim.Rows[e.RowIndex].Cells["TheLoai"].Value?.ToString() ?? "";
                    tb_DaoDien.Text = dgv_Phim.Rows[e.RowIndex].Cells["DaoDien"].Value?.ToString() ?? "";
                    tb_ThoiLuong.Text = dgv_Phim.Rows[e.RowIndex].Cells["ThoiLuong"].Value?.ToString() ?? "";
                    tb_MoTa.Text = dgv_Phim.Rows[e.RowIndex].Cells["MoTa"].Value?.ToString() ?? "";

                    // Load ảnh nếu có
                    byte[] anh = controller.GetAnhPhim(selectedPhimID);
                    if (anh != null && anh.Length > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(anh))
                        {
                            pb_AnhPhim.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        pb_AnhPhim.Image = null;
                    }

                    // Disable nhập liệu, ẩn btn_ChonAnh và btn_ThucHienThaoTac
                    DisableTextBoxes();
                    btn_ChonAnh.Visible = false;
                    btn_ThucHienThaoTac.Visible = false;
                }
                else
                {
                    // Reset các trường nếu ô PhimID không hợp lệ
                    ResetFields();
                }
            }
            else
            {
                // Reset các trường nếu chọn hàng không hợp lệ
                ResetFields();
            }
        }

        private void ResetFields()
        {
            selectedPhimID = -1;
            tb_TenPhim.Text = "";
            tb_TheLoai.Text = "";
            tb_DaoDien.Text = "";
            tb_ThoiLuong.Text = "";
            tb_MoTa.Text = "";
            pb_AnhPhim.Image = null;
            DisableTextBoxes();
            btn_ChonAnh.Visible = false;
            btn_ThucHienThaoTac.Visible = false;
        }

        private void DisableTextBoxes()
        {
            tb_TenPhim.ReadOnly = true;
            tb_TheLoai.ReadOnly = true;
            tb_DaoDien.ReadOnly = true;
            tb_ThoiLuong.ReadOnly = true;
            tb_MoTa.ReadOnly = true;
        }

        private void EnableTextBoxes()
        {
            tb_TenPhim.ReadOnly = false;
            tb_TheLoai.ReadOnly = false;
            tb_DaoDien.ReadOnly = false;
            tb_ThoiLuong.ReadOnly = false;
            tb_MoTa.ReadOnly = false;
        }

        private void RefreshDgv()
        {
            dgv_Phim.DataSource = controller.GetAllPhim();
            dgv_Phim.Columns["PhimID"].Visible = false; // Ẩn cột ID
        }
        private void btn_ThemPhim_Click(object sender, EventArgs e)
        {
            mode = "add";
            ClearTextBoxes();
            EnableTextBoxes();
            btn_ChonAnh.Visible = true;
            btn_ThucHienThaoTac.Visible = true;
            pb_AnhPhim.Image = null;
            currentAnhPhim = null;
            selectedPhimID = -1; // Reset ID
        }

        private void btn_XoaPhim_Click(object sender, EventArgs e)
        {
            if (selectedPhimID == -1)
            {
                MessageBox.Show("Vui lòng chọn một phim từ danh sách!");
                return;
            }
            mode = "delete";
            DisableTextBoxes();
            btn_ChonAnh.Visible = false;
            btn_ThucHienThaoTac.Visible = true; // Chỉ show btn_ThucHienThaoTac để xác nhận xóa
        }

        private void btn_SuaPhim_Click(object sender, EventArgs e)
        {
            if (selectedPhimID == -1)
            {
                MessageBox.Show("Vui lòng chọn một phim từ danh sách!");
                return;
            }
            mode = "edit";
            EnableTextBoxes();
            btn_ChonAnh.Visible = true;
            btn_ThucHienThaoTac.Visible = true;
        }

        private void btn_ChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentAnhPhim = File.ReadAllBytes(openFileDialog.FileName); // Lưu tạm byte[]
                pb_AnhPhim.Image = Image.FromFile(openFileDialog.FileName); // Hiển thị tạm
            }
        }

        private void btn_ThucHienThaoTac_Click(object sender, EventArgs e)
        {
            int result;
            string message;

            if (mode == "add")
            {
               
                (result, message, _) = controller.AddPhim(tb_TenPhim.Text, tb_TheLoai.Text, tb_DaoDien.Text,
                            int.TryParse(tb_ThoiLuong.Text, out int ThoiLuong) ? ThoiLuong : 0, tb_MoTa.Text, currentAnhPhim);
            }
            else if (mode == "delete")
            {
                (result, message) = controller.DeletePhim(selectedPhimID);
            }
            else if (mode == "edit")
            {
                int? thoiLuongMoi = int.TryParse(tb_ThoiLuong.Text, out int tl) ? tl : (int?)null;
                (result, message) = controller.UpdatePhim(selectedPhimID, tb_TenPhim.Text, tb_TheLoai.Text, tb_DaoDien.Text, thoiLuongMoi, tb_MoTa.Text, currentAnhPhim);
            }
            else
            {
                return;
            }

            if (result == 0)
            {
                MessageBox.Show(message, "Thành công");
                RefreshDgv();
                ClearTextBoxes();
                DisableTextBoxes();
                btn_ChonAnh.Visible = false;
                btn_ThucHienThaoTac.Visible = false;
                pb_AnhPhim.Image = null;
                currentAnhPhim = null;
                selectedPhimID = -1;
                mode = "";
            }
            else
            {
                MessageBox.Show(message, "Lỗi");
            }
        }
        private void ClearTextBoxes()
        {
            tb_TenPhim.Text = "";
            tb_TheLoai.Text = "";
            tb_DaoDien.Text = "";
            tb_ThoiLuong.Text = "";
            tb_MoTa.Text = "";
        }

        private void btn_XemSuatChieu_Click(object sender, EventArgs e)
        {
            if (selectedPhimID <= 0)
            {
                MessageBox.Show("Vui lòng chọn phim từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LichChieuTheoPhimForm form = new LichChieuTheoPhimForm(selectedPhimID);
            form.ShowDialog();
        }

        private void btn_XemLichSu_Click(object sender, EventArgs e)
        {
            LichSuPhimForm form = new LichSuPhimForm();
            form.ShowDialog();
        }
        private void LoadPhimFiltered(string searchTerm = null)
        {
            try
            {
                DataTable phimTable = controller.GetPhimFiltered(searchTerm);
                dgv_Phim.DataSource = phimTable;
                dgv_Phim.Columns["PhimID"].Visible = false; // Ẩn cột ID
                // Tùy chỉnh tiêu đề cột
                dgv_Phim.Columns["TenPhim"].HeaderText = "Tên Phim";
                dgv_Phim.Columns["TheLoai"].HeaderText = "Thể Loại";
                dgv_Phim.Columns["DaoDien"].HeaderText = "Đạo Diễn";
                dgv_Phim.Columns["ThoiLuong"].HeaderText = "Thời Lượng (phút)";
                dgv_Phim.Columns["MoTa"].HeaderText = "Mô Tả";
                dgv_Phim.Columns["AnhPhim"].Visible = false; // Ẩn cột ảnh
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phim: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPhim()
        {
            LoadPhimFiltered(null);
        }

        private void tb_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = tb_TimKiem.Text.Trim();
            LoadPhimFiltered(searchTerm);
        }
    }
}
