namespace CinemaManagementSystem.UserControls
{
    partial class UcQuanLyPhim
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcQuanLyPhim));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tb_TheLoai = new Guna.UI2.WinForms.Guna2TextBox();
            this.pb_AnhPhim = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btn_ThemPhim = new Guna.UI2.WinForms.Guna2Button();
            this.btn_XoaPhim = new Guna.UI2.WinForms.Guna2Button();
            this.btn_SuaPhim = new Guna.UI2.WinForms.Guna2Button();
            this.btn_XemLichSu = new Guna.UI2.WinForms.Guna2Button();
            this.btn_XemSuatChieu = new Guna.UI2.WinForms.Guna2Button();
            this.tb_TenPhim = new Guna.UI2.WinForms.Guna2TextBox();
            this.tb_DaoDien = new Guna.UI2.WinForms.Guna2TextBox();
            this.tb_MoTa = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_ThucHienThaoTac = new Guna.UI2.WinForms.Guna2Button();
            this.btn_ChonAnh = new Guna.UI2.WinForms.Guna2Button();
            this.tb_ThoiLuong = new Guna.UI2.WinForms.Guna2TextBox();
            this.dgv_Phim = new Guna.UI2.WinForms.Guna2DataGridView();
            this.PhimID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TheLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DaoDien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tb_TimKiem = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pb_AnhPhim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Phim)).BeginInit();
            this.SuspendLayout();
            // 
            // tb_TheLoai
            // 
            this.tb_TheLoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_TheLoai.AutoRoundedCorners = true;
            this.tb_TheLoai.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_TheLoai.DefaultText = "";
            this.tb_TheLoai.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tb_TheLoai.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tb_TheLoai.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_TheLoai.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_TheLoai.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.tb_TheLoai.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_TheLoai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tb_TheLoai.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_TheLoai.Location = new System.Drawing.Point(1062, 453);
            this.tb_TheLoai.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_TheLoai.Name = "tb_TheLoai";
            this.tb_TheLoai.PlaceholderText = "Thể Loại";
            this.tb_TheLoai.SelectedText = "";
            this.tb_TheLoai.Size = new System.Drawing.Size(401, 60);
            this.tb_TheLoai.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_TheLoai.TabIndex = 6;
            // 
            // pb_AnhPhim
            // 
            this.pb_AnhPhim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pb_AnhPhim.BorderRadius = 8;
            this.pb_AnhPhim.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.pb_AnhPhim.ImageRotate = 0F;
            this.pb_AnhPhim.Location = new System.Drawing.Point(1022, 14);
            this.pb_AnhPhim.Name = "pb_AnhPhim";
            this.pb_AnhPhim.Size = new System.Drawing.Size(467, 290);
            this.pb_AnhPhim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_AnhPhim.TabIndex = 6;
            this.pb_AnhPhim.TabStop = false;
            // 
            // btn_ThemPhim
            // 
            this.btn_ThemPhim.AutoRoundedCorners = true;
            this.btn_ThemPhim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.btn_ThemPhim.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_ThemPhim.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemPhim.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemPhim.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ThemPhim.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ThemPhim.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_ThemPhim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ThemPhim.ForeColor = System.Drawing.Color.White;
            this.btn_ThemPhim.Image = ((System.Drawing.Image)(resources.GetObject("btn_ThemPhim.Image")));
            this.btn_ThemPhim.Location = new System.Drawing.Point(17, 112);
            this.btn_ThemPhim.Name = "btn_ThemPhim";
            this.btn_ThemPhim.Size = new System.Drawing.Size(149, 45);
            this.btn_ThemPhim.TabIndex = 1;
            this.btn_ThemPhim.Text = "Thêm Phim";
            this.btn_ThemPhim.Click += new System.EventHandler(this.btn_ThemPhim_Click);
            // 
            // btn_XoaPhim
            // 
            this.btn_XoaPhim.AutoRoundedCorners = true;
            this.btn_XoaPhim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.btn_XoaPhim.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaPhim.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaPhim.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_XoaPhim.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_XoaPhim.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_XoaPhim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_XoaPhim.ForeColor = System.Drawing.Color.White;
            this.btn_XoaPhim.Image = ((System.Drawing.Image)(resources.GetObject("btn_XoaPhim.Image")));
            this.btn_XoaPhim.Location = new System.Drawing.Point(172, 112);
            this.btn_XoaPhim.Name = "btn_XoaPhim";
            this.btn_XoaPhim.Size = new System.Drawing.Size(149, 45);
            this.btn_XoaPhim.TabIndex = 2;
            this.btn_XoaPhim.Text = "Xóa Phim";
            this.btn_XoaPhim.Click += new System.EventHandler(this.btn_XoaPhim_Click);
            // 
            // btn_SuaPhim
            // 
            this.btn_SuaPhim.AutoRoundedCorners = true;
            this.btn_SuaPhim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.btn_SuaPhim.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_SuaPhim.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_SuaPhim.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_SuaPhim.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_SuaPhim.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_SuaPhim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_SuaPhim.ForeColor = System.Drawing.Color.White;
            this.btn_SuaPhim.Image = ((System.Drawing.Image)(resources.GetObject("btn_SuaPhim.Image")));
            this.btn_SuaPhim.Location = new System.Drawing.Point(327, 112);
            this.btn_SuaPhim.Name = "btn_SuaPhim";
            this.btn_SuaPhim.Size = new System.Drawing.Size(149, 45);
            this.btn_SuaPhim.TabIndex = 3;
            this.btn_SuaPhim.Text = "Sửa Phim";
            this.btn_SuaPhim.Click += new System.EventHandler(this.btn_SuaPhim_Click);
            // 
            // btn_XemLichSu
            // 
            this.btn_XemLichSu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_XemLichSu.AutoRoundedCorners = true;
            this.btn_XemLichSu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_XemLichSu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_XemLichSu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_XemLichSu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_XemLichSu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_XemLichSu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_XemLichSu.ForeColor = System.Drawing.Color.White;
            this.btn_XemLichSu.Location = new System.Drawing.Point(822, 112);
            this.btn_XemLichSu.Name = "btn_XemLichSu";
            this.btn_XemLichSu.Size = new System.Drawing.Size(180, 45);
            this.btn_XemLichSu.TabIndex = 4;
            this.btn_XemLichSu.Text = "Lịch Sử Thao Tác";
            this.btn_XemLichSu.Click += new System.EventHandler(this.btn_XemLichSu_Click);
            // 
            // btn_XemSuatChieu
            // 
            this.btn_XemSuatChieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_XemSuatChieu.AutoRoundedCorners = true;
            this.btn_XemSuatChieu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_XemSuatChieu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_XemSuatChieu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_XemSuatChieu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_XemSuatChieu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_XemSuatChieu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_XemSuatChieu.ForeColor = System.Drawing.Color.White;
            this.btn_XemSuatChieu.Location = new System.Drawing.Point(636, 112);
            this.btn_XemSuatChieu.Name = "btn_XemSuatChieu";
            this.btn_XemSuatChieu.Size = new System.Drawing.Size(180, 45);
            this.btn_XemSuatChieu.TabIndex = 5;
            this.btn_XemSuatChieu.Text = "Xem Suất Chiếu";
            this.btn_XemSuatChieu.Click += new System.EventHandler(this.btn_XemSuatChieu_Click);
            // 
            // tb_TenPhim
            // 
            this.tb_TenPhim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_TenPhim.AutoRoundedCorners = true;
            this.tb_TenPhim.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_TenPhim.DefaultText = "";
            this.tb_TenPhim.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tb_TenPhim.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tb_TenPhim.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_TenPhim.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_TenPhim.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.tb_TenPhim.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_TenPhim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tb_TenPhim.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_TenPhim.Location = new System.Drawing.Point(1062, 383);
            this.tb_TenPhim.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_TenPhim.Name = "tb_TenPhim";
            this.tb_TenPhim.PlaceholderText = "Tên Phim ";
            this.tb_TenPhim.SelectedText = "";
            this.tb_TenPhim.Size = new System.Drawing.Size(401, 60);
            this.tb_TenPhim.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_TenPhim.TabIndex = 7;
            // 
            // tb_DaoDien
            // 
            this.tb_DaoDien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_DaoDien.AutoRoundedCorners = true;
            this.tb_DaoDien.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_DaoDien.DefaultText = "";
            this.tb_DaoDien.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tb_DaoDien.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tb_DaoDien.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_DaoDien.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_DaoDien.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.tb_DaoDien.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_DaoDien.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tb_DaoDien.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_DaoDien.Location = new System.Drawing.Point(1062, 523);
            this.tb_DaoDien.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_DaoDien.Name = "tb_DaoDien";
            this.tb_DaoDien.PlaceholderText = "Đạo Diễn";
            this.tb_DaoDien.SelectedText = "";
            this.tb_DaoDien.Size = new System.Drawing.Size(401, 60);
            this.tb_DaoDien.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_DaoDien.TabIndex = 8;
            // 
            // tb_MoTa
            // 
            this.tb_MoTa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_MoTa.AutoRoundedCorners = true;
            this.tb_MoTa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_MoTa.DefaultText = "";
            this.tb_MoTa.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tb_MoTa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tb_MoTa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_MoTa.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_MoTa.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.tb_MoTa.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_MoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tb_MoTa.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_MoTa.Location = new System.Drawing.Point(1062, 663);
            this.tb_MoTa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_MoTa.Multiline = true;
            this.tb_MoTa.Name = "tb_MoTa";
            this.tb_MoTa.PlaceholderText = "Mô Tả";
            this.tb_MoTa.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.tb_MoTa.SelectedText = "";
            this.tb_MoTa.Size = new System.Drawing.Size(401, 60);
            this.tb_MoTa.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_MoTa.TabIndex = 9;
            // 
            // btn_ThucHienThaoTac
            // 
            this.btn_ThucHienThaoTac.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ThucHienThaoTac.AutoRoundedCorners = true;
            this.btn_ThucHienThaoTac.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThucHienThaoTac.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThucHienThaoTac.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ThucHienThaoTac.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ThucHienThaoTac.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_ThucHienThaoTac.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ThucHienThaoTac.ForeColor = System.Drawing.Color.White;
            this.btn_ThucHienThaoTac.Location = new System.Drawing.Point(1062, 769);
            this.btn_ThucHienThaoTac.Name = "btn_ThucHienThaoTac";
            this.btn_ThucHienThaoTac.Size = new System.Drawing.Size(401, 60);
            this.btn_ThucHienThaoTac.TabIndex = 10;
            this.btn_ThucHienThaoTac.Text = "Thực Hiện Thao Tác";
            this.btn_ThucHienThaoTac.Click += new System.EventHandler(this.btn_ThucHienThaoTac_Click);
            // 
            // btn_ChonAnh
            // 
            this.btn_ChonAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ChonAnh.AutoRoundedCorners = true;
            this.btn_ChonAnh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ChonAnh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ChonAnh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ChonAnh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ChonAnh.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_ChonAnh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ChonAnh.ForeColor = System.Drawing.Color.White;
            this.btn_ChonAnh.Location = new System.Drawing.Point(1062, 310);
            this.btn_ChonAnh.Name = "btn_ChonAnh";
            this.btn_ChonAnh.Size = new System.Drawing.Size(401, 45);
            this.btn_ChonAnh.TabIndex = 11;
            this.btn_ChonAnh.Text = "Poster Phim";
            this.btn_ChonAnh.Click += new System.EventHandler(this.btn_ChonAnh_Click);
            // 
            // tb_ThoiLuong
            // 
            this.tb_ThoiLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_ThoiLuong.AutoRoundedCorners = true;
            this.tb_ThoiLuong.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_ThoiLuong.DefaultText = "";
            this.tb_ThoiLuong.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tb_ThoiLuong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tb_ThoiLuong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_ThoiLuong.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_ThoiLuong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.tb_ThoiLuong.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_ThoiLuong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tb_ThoiLuong.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_ThoiLuong.Location = new System.Drawing.Point(1062, 593);
            this.tb_ThoiLuong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_ThoiLuong.Name = "tb_ThoiLuong";
            this.tb_ThoiLuong.PlaceholderText = "Thời Lượng";
            this.tb_ThoiLuong.SelectedText = "";
            this.tb_ThoiLuong.Size = new System.Drawing.Size(401, 60);
            this.tb_ThoiLuong.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_ThoiLuong.TabIndex = 13;
            // 
            // dgv_Phim
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_Phim.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Phim.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Phim.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_Phim.ColumnHeadersHeight = 22;
            this.dgv_Phim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_Phim.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.PhimID,
            this.TenPhim,
            this.TheLoai,
            this.DaoDien,
            this.ThoiLuong,
            this.MoTa});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Phim.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_Phim.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_Phim.Location = new System.Drawing.Point(17, 184);
            this.dgv_Phim.Name = "dgv_Phim";
            this.dgv_Phim.RowHeadersVisible = false;
            this.dgv_Phim.RowHeadersWidth = 62;
            this.dgv_Phim.RowTemplate.Height = 28;
            this.dgv_Phim.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_Phim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.RowHeaderSelect;
            this.dgv_Phim.Size = new System.Drawing.Size(985, 645);
            this.dgv_Phim.TabIndex = 14;
            this.dgv_Phim.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            this.dgv_Phim.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_Phim.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_Phim.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_Phim.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_Phim.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_Phim.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_Phim.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_Phim.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            this.dgv_Phim.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_Phim.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_Phim.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_Phim.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_Phim.ThemeStyle.HeaderStyle.Height = 22;
            this.dgv_Phim.ThemeStyle.ReadOnly = false;
            this.dgv_Phim.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.dgv_Phim.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Phim.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_Phim.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_Phim.ThemeStyle.RowsStyle.Height = 28;
            this.dgv_Phim.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            this.dgv_Phim.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_Phim.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Phim_CellClick);
            // 
            // PhimID
            // 
            this.PhimID.DataPropertyName = "PhimID";
            this.PhimID.HeaderText = "ID";
            this.PhimID.MinimumWidth = 8;
            this.PhimID.Name = "PhimID";
            // 
            // TenPhim
            // 
            this.TenPhim.DataPropertyName = "TenPhim";
            this.TenPhim.HeaderText = "Tên Phim";
            this.TenPhim.MinimumWidth = 8;
            this.TenPhim.Name = "TenPhim";
            // 
            // TheLoai
            // 
            this.TheLoai.DataPropertyName = "TheLoai";
            this.TheLoai.HeaderText = "Thể Loại";
            this.TheLoai.MinimumWidth = 8;
            this.TheLoai.Name = "TheLoai";
            // 
            // DaoDien
            // 
            this.DaoDien.DataPropertyName = "DaoDien";
            this.DaoDien.HeaderText = "Đạo Diễn";
            this.DaoDien.MinimumWidth = 8;
            this.DaoDien.Name = "DaoDien";
            // 
            // ThoiLuong
            // 
            this.ThoiLuong.DataPropertyName = "ThoiLuong";
            this.ThoiLuong.HeaderText = "Thời Lượng";
            this.ThoiLuong.MinimumWidth = 8;
            this.ThoiLuong.Name = "ThoiLuong";
            // 
            // MoTa
            // 
            this.MoTa.DataPropertyName = "MoTa";
            this.MoTa.HeaderText = "Mô Tả";
            this.MoTa.MinimumWidth = 8;
            this.MoTa.Name = "MoTa";
            // 
            // tb_TimKiem
            // 
            this.tb_TimKiem.AutoRoundedCorners = true;
            this.tb_TimKiem.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_TimKiem.DefaultText = "";
            this.tb_TimKiem.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tb_TimKiem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tb_TimKiem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_TimKiem.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_TimKiem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.tb_TimKiem.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_TimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tb_TimKiem.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_TimKiem.IconRight = ((System.Drawing.Image)(resources.GetObject("tb_TimKiem.IconRight")));
            this.tb_TimKiem.IconRightSize = new System.Drawing.Size(25, 25);
            this.tb_TimKiem.Location = new System.Drawing.Point(17, 28);
            this.tb_TimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_TimKiem.Name = "tb_TimKiem";
            this.tb_TimKiem.PlaceholderText = "Tìm kiếm (Tên Phim, Thể Loại, Đạo Diễn)";
            this.tb_TimKiem.SelectedText = "";
            this.tb_TimKiem.Size = new System.Drawing.Size(436, 51);
            this.tb_TimKiem.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_TimKiem.TabIndex = 15;
            this.tb_TimKiem.TextChanged += new System.EventHandler(this.tb_TimKiem_TextChanged);
            // 
            // UcQuanLyPhim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.Controls.Add(this.tb_TimKiem);
            this.Controls.Add(this.dgv_Phim);
            this.Controls.Add(this.tb_ThoiLuong);
            this.Controls.Add(this.btn_ChonAnh);
            this.Controls.Add(this.btn_ThucHienThaoTac);
            this.Controls.Add(this.tb_MoTa);
            this.Controls.Add(this.tb_DaoDien);
            this.Controls.Add(this.tb_TenPhim);
            this.Controls.Add(this.pb_AnhPhim);
            this.Controls.Add(this.tb_TheLoai);
            this.Controls.Add(this.btn_XemSuatChieu);
            this.Controls.Add(this.btn_XemLichSu);
            this.Controls.Add(this.btn_SuaPhim);
            this.Controls.Add(this.btn_XoaPhim);
            this.Controls.Add(this.btn_ThemPhim);
            this.Name = "UcQuanLyPhim";
            this.Size = new System.Drawing.Size(1530, 846);
            this.Load += new System.EventHandler(this.UcQuanLyPhim_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_AnhPhim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Phim)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button btn_ThemPhim;
        private Guna.UI2.WinForms.Guna2Button btn_XoaPhim;
        private Guna.UI2.WinForms.Guna2Button btn_SuaPhim;
        private Guna.UI2.WinForms.Guna2Button btn_XemLichSu;
        private Guna.UI2.WinForms.Guna2Button btn_XemSuatChieu;
        private Guna.UI2.WinForms.Guna2PictureBox pb_AnhPhim;
        private Guna.UI2.WinForms.Guna2TextBox tb_TheLoai;
        private Guna.UI2.WinForms.Guna2TextBox tb_TenPhim;
        private Guna.UI2.WinForms.Guna2TextBox tb_DaoDien;
        private Guna.UI2.WinForms.Guna2TextBox tb_MoTa;
        private Guna.UI2.WinForms.Guna2Button btn_ThucHienThaoTac;
        private Guna.UI2.WinForms.Guna2Button btn_ChonAnh;
        private Guna.UI2.WinForms.Guna2TextBox tb_ThoiLuong;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_Phim;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhimID;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhim;
        private System.Windows.Forms.DataGridViewTextBoxColumn TheLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn DaoDien;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoTa;
        private Guna.UI2.WinForms.Guna2TextBox tb_TimKiem;
    }
}
