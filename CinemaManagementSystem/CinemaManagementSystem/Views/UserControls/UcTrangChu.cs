using CinemaManagementSystem.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagementSystem.Views.UserControls
{
    public partial class UcTrangChu : UserControl
    {
        private SuatChieuDAL suatChieuDAL = new SuatChieuDAL();
        public UcTrangChu()
        {
            InitializeComponent();
            LoadSuatChieu();
            tb_TimKiem.TextChanged += tb_TimKiem_TextChanged;
        }
        private void LoadSuatChieu()
        {
            try
            {
                fl_panel.Controls.Clear(); // Xóa các control hiện có
                DataTable suatChieuTable = suatChieuDAL.GetSuatChieuForUcVe();

                foreach (DataRow row in suatChieuTable.Rows)
                {
                    UcVe ucVe = new UcVe();
                    ucVe.LoadSuatChieu(
                        suatChieuID: Convert.ToInt32(row["SuatChieuID"]),
                        tenPhim: row["TenPhim"].ToString(),
                        theLoai: row["TheLoai"].ToString(),
                        thoiGianBatDau: Convert.ToDateTime(row["ThoiGianBatDau"]),
                        giaVe: Convert.ToDecimal(row["GiaVe"]),
                        anhPhim: row["AnhPhim"] as byte[]
                    );
                    fl_panel.Controls.Add(ucVe); // Thêm UcVe vào FlowLayoutPanel
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách suất chiếu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadSuatChieuFiltered(null);
        }

        private void LoadSuatChieuFiltered(string searchTerm = null)
        {
            try
            {
                fl_panel.Controls.Clear();
                DataTable suatChieuTable = suatChieuDAL.GetSuatChieuFiltered(searchTerm);

                foreach (DataRow row in suatChieuTable.Rows)
                {
                    UcVe ucVe = new UcVe();
                    ucVe.LoadSuatChieu(
                        suatChieuID: Convert.ToInt32(row["SuatChieuID"]),
                        tenPhim: row["TenPhim"].ToString(),
                        theLoai: row["TheLoai"].ToString(),
                        thoiGianBatDau: Convert.ToDateTime(row["ThoiGianBatDau"]),
                        giaVe: Convert.ToDecimal(row["GiaVe"]),
                        anhPhim: row["AnhPhim"] as byte[]
                    );
                    fl_panel.Controls.Add(ucVe);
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
    }
}
