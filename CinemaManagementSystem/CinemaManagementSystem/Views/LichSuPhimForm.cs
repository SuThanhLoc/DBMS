using CinemaManagementSystem.Controllers;
using CinemaManagementSystem.Models;
using Guna.UI2.AnimatorNS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CinemaManagementSystem.Views
{
    public partial class LichSuPhimForm : Form
    {
        private PhimController controller = new PhimController();
        public LichSuPhimForm()
        {
            InitializeComponent();
            dgv_LichSuPhim.Columns["LichSuID"].Visible = false;
            LoadData();
        }
        private void LoadData()
        {
            // Load dữ liệu vào DataGridView
            List<LichSuPhim> lichSuList = controller.GetLichSuPhim();
            dgv_LichSuPhim.DataSource = lichSuList;
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
