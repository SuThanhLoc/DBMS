using CinemaManagementSystem.Controllers;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CinemaManagementSystem.UserControls
{
    public partial class UcSuatChieu : UserControl
    {
        private SuatChieuController controller = new SuatChieuController();
        public int SuatChieuID { get; set; }
        public string TenPhim { get; set; }
        public string TenPhong { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public decimal GiaVe { get; set; }
        public int SoGheConLai { get; set; }
        public byte[] AnhPhim { get; set; }

        public event EventHandler<SuatChieuSelectedEventArgs> SuatChieuSelected;
        public event EventHandler<SuatChieuActionEventArgs> SuatChieuAction;

        public UcSuatChieu()
        {
            InitializeComponent();
        }

        public void LoadSuatChieu(int suatChieuID, string tenPhim, string tenPhong, 
            DateTime thoiGianBatDau, DateTime thoiGianKetThuc, decimal giaVe, 
            int soGheConLai, byte[] anhPhim)
        {
            SuatChieuID = suatChieuID;
            TenPhim = tenPhim;
            TenPhong = tenPhong;
            ThoiGianBatDau = thoiGianBatDau;
            ThoiGianKetThuc = thoiGianKetThuc;
            GiaVe = giaVe;
            SoGheConLai = soGheConLai;
            AnhPhim = anhPhim;

            lbl_TenPhim.Text = tenPhim;
            lbl_TenPhong.Text = tenPhong;
            lbl_ThoiGianBatDau.Text = thoiGianBatDau.ToString("dd/MM/yyyy HH:mm");
            lbl_ThoiGianKetThuc.Text = thoiGianKetThuc.ToString("dd/MM/yyyy HH:mm");
            lbl_GiaVe.Text = giaVe.ToString("N0") + " VNĐ";
            lbl_SoGheConLai.Text = soGheConLai.ToString();

            // Load ảnh phim
            if (anhPhim != null && anhPhim.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(anhPhim))
                {
                    pb_AnhPhim.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pb_AnhPhim.Image = null;
            }

            // Phân quyền: Nhân viên không được sửa/xóa
            if (SessionContext.IsNhanVien)
            {
                btn_XoaSuatChieu.Visible = false;
                btn_SuaSuatChieu.Visible = false;
            }
        }

        private void UcSuatChieu_Click(object sender, EventArgs e)
        {
            // Kích hoạt sự kiện khi click vào UserControl
            SuatChieuSelected?.Invoke(this, new SuatChieuSelectedEventArgs
            {
                SuatChieuID = this.SuatChieuID,
                TenPhim = this.TenPhim,
                TenPhong = this.TenPhong,
                ThoiGianBatDau = this.ThoiGianBatDau,
                ThoiGianKetThuc = this.ThoiGianKetThuc,
                GiaVe = this.GiaVe,
                SoGheConLai = this.SoGheConLai,
                AnhPhim = this.AnhPhim
            });
        }

        private void btn_XoaSuatChieu_Click(object sender, EventArgs e)
        {
            SuatChieuAction?.Invoke(this, new SuatChieuActionEventArgs
            {
                Action = "Delete",
                SuatChieuID = this.SuatChieuID
            });
        }

        private void btn_SuaSuatChieu_Click(object sender, EventArgs e)
        {
            SuatChieuAction?.Invoke(this, new SuatChieuActionEventArgs
            {
                Action = "Edit",
                SuatChieuID = this.SuatChieuID,
                TenPhim = this.TenPhim,
                TenPhong = this.TenPhong,
                ThoiGianBatDau = this.ThoiGianBatDau,
                ThoiGianKetThuc = this.ThoiGianKetThuc,
                GiaVe = this.GiaVe,
                SoGheConLai = this.SoGheConLai,
                AnhPhim = this.AnhPhim
            });
        }
    }

    public class SuatChieuSelectedEventArgs : EventArgs
    {
        public int SuatChieuID { get; set; }
        public string TenPhim { get; set; }
        public string TenPhong { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public decimal GiaVe { get; set; }
        public int SoGheConLai { get; set; }
        public byte[] AnhPhim { get; set; }
    }

    public class SuatChieuActionEventArgs : EventArgs
    {
        public string Action { get; set; } // "Delete" hoặc "Edit"
        public int SuatChieuID { get; set; }
        public string TenPhim { get; set; }
        public string TenPhong { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public decimal GiaVe { get; set; }
        public int SoGheConLai { get; set; }
        public byte[] AnhPhim { get; set; }
    }
}
