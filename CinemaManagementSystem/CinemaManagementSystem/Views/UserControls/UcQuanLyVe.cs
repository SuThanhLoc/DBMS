using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CinemaManagementSystem.Controllers;

namespace CinemaManagementSystem.UserControls
{
    public partial class UcQuanLyVe : UserControl
    {
        private readonly VeController veController = new VeController();
        private DataTable veData;
        public UcQuanLyVe()
        {
            InitializeComponent();
            LoadVeToGrid();
            StyleGrid();
        }

        private void LoadVeToGrid()
        {
            veData = veController.GetAllVeThongTin();
            dgv_Ve.DataSource = veData;
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            LoadVeToGrid();
            txt_Search.Text = string.Empty;
        }

        private void StyleGrid()
        {
            dgv_Ve.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgv_Ve.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 240, 254);
            dgv_Ve.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv_Ve.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 71, 103);
            dgv_Ve.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv_Ve.EnableHeadersVisualStyles = false;

            if (dgv_Ve.Columns.Contains("GiaVe02"))
            {
                dgv_Ve.Columns["GiaVe02"].DefaultCellStyle.Format = "c0"; // currency no decimals
            }
            if (dgv_Ve.Columns.Contains("ThoiGianBatDau"))
            {
                dgv_Ve.Columns["ThoiGianBatDau"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgv_Ve.Columns.Contains("NgayMua"))
            {
                dgv_Ve.Columns["NgayMua"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            if (veData == null) return;
            string keyword = txt_Search.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                dgv_Ve.DataSource = veData;
                return;
            }

            string escaped = keyword.Replace("'", "''");
            string filter = $"TenPhim LIKE '%{escaped}%' OR TenKhachHang LIKE '%{escaped}%' OR SoDienThoai LIKE '%{escaped}%'";
            DataView view = new DataView(veData) { RowFilter = filter };
            dgv_Ve.DataSource = view;
        }
    }
}
