using CinemaManagementSystem.Controllers;
using CinemaManagementSystem.Views;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CinemaManagementSystem.UserControls
{
    public partial class UcQuanLySuatChieu : UserControl
    {
        private SuatChieuController controller = new SuatChieuController();
        private int selectedSuatChieuID = -1; // Lưu ID suất chiếu được chọn
        private string mode = ""; // "add", "delete", "edit"
        private List<UcSuatChieu> ucSuatChieuList = new List<UcSuatChieu>();
        public UcQuanLySuatChieu()
        {
            InitializeComponent();
            dtp_ThoiGianBatDau.Format = DateTimePickerFormat.Custom;
            dtp_ThoiGianBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
            dtp_ThoiGianBatDau.ShowUpDown = true;
            dtp_ThoiGianBatDau.ShowCheckBox = false;
            SetSafeDateTimeValue(DateTime.Now.AddHours(1));
            tb_TimKiem.TextChanged += tb_TimKiem_TextChanged;
            LoadSuatChieu();
        }

        private void DisableControls()
        {
            cb_ChonPhim.DropDownStyle = ComboBoxStyle.DropDownList; // Chỉ đọc, không cho phép nhập
            cb_ChonPhong.DropDownStyle = ComboBoxStyle.DropDownList; // Chỉ đọc, không cho phép nhập
            dtp_ThoiGianBatDau.Enabled = false; // DateTimePicker không có ReadOnly, giữ Enabled = false
            tb_GiaVe.ReadOnly = true; // Đặt textbox thành chỉ đọc
        }

        private void EnableControls()
        {
            cb_ChonPhim.DropDownStyle = ComboBoxStyle.DropDown; // Cho phép chọn và nhập
            cb_ChonPhong.DropDownStyle = ComboBoxStyle.DropDown; // Cho phép chọn và nhập
            dtp_ThoiGianBatDau.Enabled = true; // Cho phép chỉnh sửa
            tb_GiaVe.ReadOnly = false; // Cho phép chỉnh sửa
        }
        private void LoadComboBoxes()
        {
            // Load phim
            DataTable dtPhim = controller.GetAllPhim();
            cb_ChonPhim.DataSource = dtPhim;
            cb_ChonPhim.DisplayMember = "TenPhim";
            cb_ChonPhim.ValueMember = "PhimID";
            cb_ChonPhim.SelectedIndex = -1;

            // Load phòng
            DataTable dtPhong = controller.GetAllPhong();
            cb_ChonPhong.DataSource = dtPhong;
            cb_ChonPhong.DisplayMember = "TenPhong";
            cb_ChonPhong.ValueMember = "PhongID";
            cb_ChonPhong.SelectedIndex = -1;
        }

        private void RefreshFlowLayoutPanel()
        {
            // Xóa tất cả UcSuatChieu cũ
            foreach (var uc in ucSuatChieuList)
            {
                uc.Dispose();
            }
            ucSuatChieuList.Clear();
            flp_SuatChieu.Controls.Clear();

            // Load dữ liệu mới
            DataTable dt = controller.GetAllSuatChieu();
            foreach (DataRow row in dt.Rows)
            {
                UcSuatChieu uc = new UcSuatChieu();
                uc.LoadSuatChieu(
                    Convert.ToInt32(row["SuatChieuID"]),
                    row["TenPhim"].ToString(),
                    row["TenPhong"].ToString(),
                    Convert.ToDateTime(row["ThoiGianBatDau"]),
                    Convert.ToDateTime(row["ThoiGianKetThuc"]),
                    Convert.ToDecimal(row["GiaVe"]),
                    Convert.ToInt32(row["SoGheConLai"]),
                    row["AnhPhim"] as byte[]
                );

                // Đăng ký sự kiện
                uc.SuatChieuSelected += UcSuatChieu_Selected;
                uc.SuatChieuAction += UcSuatChieu_Action;

                flp_SuatChieu.Controls.Add(uc);
                ucSuatChieuList.Add(uc);
            }
        }

        private void ClearControls()
        {
            cb_ChonPhim.SelectedIndex = -1;
            cb_ChonPhong.SelectedIndex = -1;
            // Đặt thời gian mặc định là 1 giờ sau thời điểm hiện tại
            SetSafeDateTimeValue(DateTime.Now.AddHours(1));
            tb_GiaVe.Text = "";
        }

        private void SetSafeDateTimeValue(DateTime value)
        {
            try
            {
                if (value >= dtp_ThoiGianBatDau.MinDate && value <= dtp_ThoiGianBatDau.MaxDate)
                {
                    dtp_ThoiGianBatDau.Value = value;
                }
                else
                {
                    dtp_ThoiGianBatDau.Value = DateTime.Now.AddHours(1);
                }
            }
            catch
            {
                dtp_ThoiGianBatDau.Value = DateTime.Now.AddHours(1);
            }
        }

        private void btn_ThemSuatChieu_Click(object sender, EventArgs e)
        {
            mode = "add";
            ClearControls();
            EnableControls();
            btn_ThucHienThaoTac.Visible = true;
            btn_ThucHienThaoTac.Text = "Thêm Suất Chiếu";
            selectedSuatChieuID = -1; // Reset ID
        }


        private void btn_ThucHienThaoTac_Click(object sender, EventArgs e)
        {
            int result;
            string message;

            if (mode == "add")
            {
                // Kiểm tra dữ liệu đầu vào
                if (cb_ChonPhim.SelectedIndex == -1 || cb_ChonPhong.SelectedIndex == -1 || string.IsNullOrWhiteSpace(tb_GiaVe.Text) || !decimal.TryParse(tb_GiaVe.Text, out decimal giaVe) || giaVe <= 0)
                {
                    MessageBox.Show("Dữ liệu không hợp lệ! Vui lòng chọn phim, phòng và nhập giá vé hợp lệ (> 0).", "Cảnh báo");
                    return;
                }
                // Kiểm tra DateTime hợp lệ cho thêm suất chiếu
                DateTime thoiGianBatDau;
                try
                {
                    thoiGianBatDau = dtp_ThoiGianBatDau.Value;
                    if (thoiGianBatDau <= DateTime.Now)
                    {
                        MessageBox.Show("Thời gian bắt đầu phải lớn hơn thời gian hiện tại!", "Cảnh báo");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Thời gian không hợp lệ: {ex.Message}", "Cảnh báo");
                    return;
                }

                int phimID = Convert.ToInt32(cb_ChonPhim.SelectedValue);
                int phongID = Convert.ToInt32(cb_ChonPhong.SelectedValue);

                (result, message) = controller.AddSuatChieu(phimID, phongID, thoiGianBatDau, giaVe);
            }
            else if (mode == "delete")
            {
                (result, message) = controller.DeleteSuatChieu(selectedSuatChieuID);
            }
            else if (mode == "edit")
            {
                // Kiểm tra dữ liệu đầu vào
                int? phimID = cb_ChonPhim.SelectedIndex != -1 ? Convert.ToInt32(cb_ChonPhim.SelectedValue) : (int?)null;
                int? phongID = cb_ChonPhong.SelectedIndex != -1 ? Convert.ToInt32(cb_ChonPhong.SelectedValue) : (int?)null;
                DateTime? thoiGianBatDau = null;
                
                // Kiểm tra DateTime hợp lệ
                try
                {
                    DateTime currentValue = dtp_ThoiGianBatDau.Value;
                    if (currentValue > DateTime.Now && currentValue >= dtp_ThoiGianBatDau.MinDate && currentValue <= dtp_ThoiGianBatDau.MaxDate)
                    {
                        thoiGianBatDau = currentValue;
                    }
                    else if (currentValue <= DateTime.Now)
                    {
                        MessageBox.Show("Thời gian bắt đầu phải lớn hơn thời gian hiện tại!", "Cảnh báo");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Thời gian không hợp lệ: {ex.Message}", "Cảnh báo");
                    return;
                }

                // Xử lý giá vé
                decimal? giaVe = null;
                if (!string.IsNullOrWhiteSpace(tb_GiaVe.Text))
                {
                    if (decimal.TryParse(tb_GiaVe.Text, out decimal giaVeValue) && giaVeValue > 0)
                    {
                        giaVe = giaVeValue;
                    }
                    else
                    {
                        MessageBox.Show("Giá vé không hợp lệ! Vui lòng nhập số lớn hơn 0.", "Cảnh báo");
                        return;
                    }
                }

                if (phimID == null && phongID == null && thoiGianBatDau == null && giaVe == null)
                {
                    MessageBox.Show("Vui lòng nhập ít nhất một trường để sửa!", "Cảnh báo");
                    return;
                }

                (result, message) = controller.UpdateSuatChieu(selectedSuatChieuID, phimID, phongID, thoiGianBatDau, giaVe);
            }
            else
            {
                return;
            }

            // Hiển thị thông báo từ database
            if (result == 0)
            {
                MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshFlowLayoutPanel();
                ClearControls();
                DisableControls();
                btn_ThucHienThaoTac.Visible = false;
                btn_ThucHienThaoTac.Text = "Thực Hiện Thao Tác";
                selectedSuatChieuID = -1;
                mode = "";
            }
            else
            {
                MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void UcQuanLySuatChieu_Load(object sender, EventArgs e)
        {
            // Ẩn btn_ThucHienThaoTac
            btn_ThucHienThaoTac.Visible = false;

            // Disable các control nhập liệu
            DisableControls();

            // Load dữ liệu vào FlowLayoutPanel
            RefreshFlowLayoutPanel();

            // Load danh sách phim và phòng vào ComboBox
            LoadComboBoxes();

            // Phân quyền: Nhân viên không được thêm suất chiếu
            if (SessionContext.IsNhanVien)
            {
                btn_ThemSuatChieu.Enabled = false;
                btn_ThucHienThaoTac.Enabled = false;
            }
        }

        private void btn_LayLichTheoTG_Click(object sender, EventArgs e)
        {
            LichChieuTheoThoiGianForm form = new LichChieuTheoThoiGianForm();
            form.ShowDialog();
        }

        private void btn_LichSuThaoTac_Click(object sender, EventArgs e)
        {
            LichSuSuatChieuForm form = new LichSuSuatChieuForm();
            form.ShowDialog();
        }

        private void btn_XemPhongTrong_Click(object sender, EventArgs e)
        {
                PhongTrongTheoThoiGianForm phongTrongForm = new PhongTrongTheoThoiGianForm();
                phongTrongForm.ShowDialog();
        }

        private void UpdateControlsFromSuatChieu(SuatChieuSelectedEventArgs e)
        {
            // Cập nhật các control bên phải khi chọn suất chiếu
            selectedSuatChieuID = e.SuatChieuID;
            
            // Tìm phim trong ComboBox
            for (int i = 0; i < cb_ChonPhim.Items.Count; i++)
            {
                DataRowView row = (DataRowView)cb_ChonPhim.Items[i];
                if (row["TenPhim"].ToString() == e.TenPhim)
                {
                    cb_ChonPhim.SelectedIndex = i;
                    break;
                }
            }

            // Tìm phòng trong ComboBox
            for (int i = 0; i < cb_ChonPhong.Items.Count; i++)
            {
                DataRowView row = (DataRowView)cb_ChonPhong.Items[i];
                if (row["TenPhong"].ToString() == e.TenPhong)
                {
                    cb_ChonPhong.SelectedIndex = i;
                    break;
                }
            }

            // Kiểm tra và đặt DateTime hợp lệ
            SetSafeDateTimeValue(e.ThoiGianBatDau);
            
            tb_GiaVe.Text = e.GiaVe.ToString();
        }

        private void UcSuatChieu_Selected(object sender, SuatChieuSelectedEventArgs e)
        {
            UpdateControlsFromSuatChieu(e);
            
            // Disable controls và reset mode
            DisableControls();
            btn_ThucHienThaoTac.Visible = false;
            btn_ThucHienThaoTac.Text = "Thực Hiện Thao Tác";
            selectedSuatChieuID = e.SuatChieuID;
            mode = "";
        }

        private void UcSuatChieu_Action(object sender, SuatChieuActionEventArgs e)
        {
            if (e.Action == "Delete")
            {
                mode = "delete";
                selectedSuatChieuID = e.SuatChieuID;
                DisableControls();
                btn_ThucHienThaoTac.Visible = true;
                btn_ThucHienThaoTac.Text = "Xóa Suất Chiếu";
                
                // Hiển thị thông tin suất chiếu sẽ bị xóa
                UpdateControlsFromSuatChieu(new SuatChieuSelectedEventArgs
                {
                    SuatChieuID = e.SuatChieuID,
                    TenPhim = e.TenPhim,
                    TenPhong = e.TenPhong,
                    ThoiGianBatDau = e.ThoiGianBatDau,
                    GiaVe = e.GiaVe,
                    AnhPhim = e.AnhPhim
                });
            }
            else if (e.Action == "Edit")
            {
                mode = "edit";
                selectedSuatChieuID = e.SuatChieuID;
                
                // Tạo SuatChieuSelectedEventArgs để tái sử dụng method helper
                var suatChieuArgs = new SuatChieuSelectedEventArgs
                {
                    SuatChieuID = e.SuatChieuID,
                    TenPhim = e.TenPhim,
                    TenPhong = e.TenPhong,
                    ThoiGianBatDau = e.ThoiGianBatDau,
                    GiaVe = e.GiaVe,
                    AnhPhim = e.AnhPhim
                };
                
                UpdateControlsFromSuatChieu(suatChieuArgs);
                EnableControls();
                btn_ThucHienThaoTac.Visible = true;
                btn_ThucHienThaoTac.Text = "Sửa Suất Chiếu";
            }
        }

        private void LoadSuatChieuFiltered(string searchTerm = null)
        {
            try
            {
                // Xóa tất cả UcSuatChieu cũ
                foreach (var uc in ucSuatChieuList)
                {
                    uc.Dispose();
                }
                ucSuatChieuList.Clear();
                flp_SuatChieu.Controls.Clear();

                // Load dữ liệu mới
                DataTable dt = controller.GetSuatChieuFiltered(searchTerm);
                foreach (DataRow row in dt.Rows)
                {
                    UcSuatChieu uc = new UcSuatChieu();
                    uc.LoadSuatChieu(
                        Convert.ToInt32(row["SuatChieuID"]),
                        row["TenPhim"].ToString(),
                        row["TenPhong"].ToString(),
                        Convert.ToDateTime(row["ThoiGianBatDau"]),
                        Convert.ToDateTime(row["ThoiGianKetThuc"]),
                        Convert.ToDecimal(row["GiaVe"]),
                        Convert.ToInt32(row["SoGheConLai"]),
                        row["AnhPhim"] as byte[]
                    );
                    uc.SuatChieuSelected += UcSuatChieu_Selected;
                    uc.SuatChieuAction += UcSuatChieu_Action;
                    flp_SuatChieu.Controls.Add(uc);
                    ucSuatChieuList.Add(uc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách suất chiếu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void tb_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = tb_TimKiem.Text.Trim();
            LoadSuatChieuFiltered(searchTerm);
        }
        private void LoadSuatChieu()
        {
            LoadSuatChieuFiltered(null);
        }
    }
}
