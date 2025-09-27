namespace CinemaManagementSystem.UserControls
{
    partial class UcQuanLyPhong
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcQuanLyPhong));
            this.btn_ThemPhong = new Guna.UI2.WinForms.Guna2Button();
            this.btn_XoaPhong = new Guna.UI2.WinForms.Guna2Button();
            this.btn_SuaPhong = new Guna.UI2.WinForms.Guna2Button();
            this.btn_LaySuatChieu = new Guna.UI2.WinForms.Guna2Button();
            this.btn_XemLichSu = new Guna.UI2.WinForms.Guna2Button();
            this.dgv_Phong = new Guna.UI2.WinForms.Guna2DataGridView();
            this.PhongID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoGhe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tb_SoGhe = new Guna.UI2.WinForms.Guna2TextBox();
            this.tb_TenPhong = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_Luu = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.tb_TimKiem = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Phong)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_ThemPhong
            // 
            this.btn_ThemPhong.AutoRoundedCorners = true;
            this.btn_ThemPhong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemPhong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ThemPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ThemPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ThemPhong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_ThemPhong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ThemPhong.ForeColor = System.Drawing.Color.White;
            this.btn_ThemPhong.Location = new System.Drawing.Point(29, 28);
            this.btn_ThemPhong.Name = "btn_ThemPhong";
            this.btn_ThemPhong.Size = new System.Drawing.Size(180, 45);
            this.btn_ThemPhong.TabIndex = 0;
            this.btn_ThemPhong.Text = "Thêm Phòng";
            this.btn_ThemPhong.Click += new System.EventHandler(this.btn_ThemPhong_Click);
            // 
            // btn_XoaPhong
            // 
            this.btn_XoaPhong.AutoRoundedCorners = true;
            this.btn_XoaPhong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaPhong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_XoaPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_XoaPhong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_XoaPhong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_XoaPhong.ForeColor = System.Drawing.Color.White;
            this.btn_XoaPhong.Location = new System.Drawing.Point(215, 28);
            this.btn_XoaPhong.Name = "btn_XoaPhong";
            this.btn_XoaPhong.Size = new System.Drawing.Size(180, 45);
            this.btn_XoaPhong.TabIndex = 1;
            this.btn_XoaPhong.Text = "Xóa Phòng";
            this.btn_XoaPhong.Click += new System.EventHandler(this.btn_XoaPhong_Click);
            // 
            // btn_SuaPhong
            // 
            this.btn_SuaPhong.AutoRoundedCorners = true;
            this.btn_SuaPhong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_SuaPhong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_SuaPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_SuaPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_SuaPhong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_SuaPhong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_SuaPhong.ForeColor = System.Drawing.Color.White;
            this.btn_SuaPhong.Location = new System.Drawing.Point(401, 28);
            this.btn_SuaPhong.Name = "btn_SuaPhong";
            this.btn_SuaPhong.Size = new System.Drawing.Size(180, 45);
            this.btn_SuaPhong.TabIndex = 2;
            this.btn_SuaPhong.Text = "Sửa Phòng";
            this.btn_SuaPhong.Click += new System.EventHandler(this.btn_SuaPhong_Click);
            // 
            // btn_LaySuatChieu
            // 
            this.btn_LaySuatChieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_LaySuatChieu.AutoRoundedCorners = true;
            this.btn_LaySuatChieu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_LaySuatChieu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_LaySuatChieu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_LaySuatChieu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_LaySuatChieu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_LaySuatChieu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_LaySuatChieu.ForeColor = System.Drawing.Color.White;
            this.btn_LaySuatChieu.Location = new System.Drawing.Point(648, 28);
            this.btn_LaySuatChieu.Name = "btn_LaySuatChieu";
            this.btn_LaySuatChieu.Size = new System.Drawing.Size(180, 45);
            this.btn_LaySuatChieu.TabIndex = 3;
            this.btn_LaySuatChieu.Text = "Xem Suất Chiếu";
            this.btn_LaySuatChieu.Click += new System.EventHandler(this.btn_LaySuatChieu_Click);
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
            this.btn_XemLichSu.Location = new System.Drawing.Point(834, 28);
            this.btn_XemLichSu.Name = "btn_XemLichSu";
            this.btn_XemLichSu.Size = new System.Drawing.Size(180, 45);
            this.btn_XemLichSu.TabIndex = 4;
            this.btn_XemLichSu.Text = "Lịch Sử Thao Tác";
            this.btn_XemLichSu.Click += new System.EventHandler(this.btn_XemLichSu_Click);
            // 
            // dgv_Phong
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_Phong.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Phong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Phong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_Phong.ColumnHeadersHeight = 22;
            this.dgv_Phong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_Phong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.PhongID,
            this.TenPhong,
            this.SoGhe});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_Phong.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_Phong.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_Phong.Location = new System.Drawing.Point(29, 105);
            this.dgv_Phong.Name = "dgv_Phong";
            this.dgv_Phong.RowHeadersVisible = false;
            this.dgv_Phong.RowHeadersWidth = 62;
            this.dgv_Phong.RowTemplate.Height = 28;
            this.dgv_Phong.Size = new System.Drawing.Size(985, 688);
            this.dgv_Phong.TabIndex = 5;
            this.dgv_Phong.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            this.dgv_Phong.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_Phong.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_Phong.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_Phong.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_Phong.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_Phong.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_Phong.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_Phong.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            this.dgv_Phong.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_Phong.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_Phong.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_Phong.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_Phong.ThemeStyle.HeaderStyle.Height = 22;
            this.dgv_Phong.ThemeStyle.ReadOnly = false;
            this.dgv_Phong.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.dgv_Phong.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_Phong.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_Phong.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_Phong.ThemeStyle.RowsStyle.Height = 28;
            this.dgv_Phong.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            this.dgv_Phong.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgv_Phong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Phong_CellClick);
            // 
            // PhongID
            // 
            this.PhongID.DataPropertyName = "PhongID";
            this.PhongID.HeaderText = "ID";
            this.PhongID.MinimumWidth = 8;
            this.PhongID.Name = "PhongID";
            // 
            // TenPhong
            // 
            this.TenPhong.DataPropertyName = "TenPhong";
            this.TenPhong.HeaderText = "Tên Phòng";
            this.TenPhong.MinimumWidth = 8;
            this.TenPhong.Name = "TenPhong";
            // 
            // SoGhe
            // 
            this.SoGhe.DataPropertyName = "SoGhe";
            this.SoGhe.HeaderText = "Số Ghế";
            this.SoGhe.MinimumWidth = 8;
            this.SoGhe.Name = "SoGhe";
            // 
            // tb_SoGhe
            // 
            this.tb_SoGhe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_SoGhe.AutoRoundedCorners = true;
            this.tb_SoGhe.BorderColor = System.Drawing.Color.Gray;
            this.tb_SoGhe.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_SoGhe.DefaultText = "";
            this.tb_SoGhe.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tb_SoGhe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tb_SoGhe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_SoGhe.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_SoGhe.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.tb_SoGhe.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_SoGhe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tb_SoGhe.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_SoGhe.Location = new System.Drawing.Point(62, 613);
            this.tb_SoGhe.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_SoGhe.Name = "tb_SoGhe";
            this.tb_SoGhe.PlaceholderText = "Số Ghế (0 - 500)";
            this.tb_SoGhe.SelectedText = "";
            this.tb_SoGhe.Size = new System.Drawing.Size(368, 60);
            this.tb_SoGhe.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_SoGhe.TabIndex = 9;
            // 
            // tb_TenPhong
            // 
            this.tb_TenPhong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tb_TenPhong.AutoRoundedCorners = true;
            this.tb_TenPhong.BorderColor = System.Drawing.Color.Gray;
            this.tb_TenPhong.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tb_TenPhong.DefaultText = "";
            this.tb_TenPhong.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tb_TenPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tb_TenPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_TenPhong.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tb_TenPhong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.tb_TenPhong.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_TenPhong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tb_TenPhong.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tb_TenPhong.Location = new System.Drawing.Point(62, 538);
            this.tb_TenPhong.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_TenPhong.Name = "tb_TenPhong";
            this.tb_TenPhong.PlaceholderText = "Tên Phòng (Không Trùng Tên)";
            this.tb_TenPhong.SelectedText = "";
            this.tb_TenPhong.Size = new System.Drawing.Size(368, 60);
            this.tb_TenPhong.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_TenPhong.TabIndex = 7;
            // 
            // btn_Luu
            // 
            this.btn_Luu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Luu.AutoRoundedCorners = true;
            this.btn_Luu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Luu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Luu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Luu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Luu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_Luu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Luu.ForeColor = System.Drawing.Color.White;
            this.btn_Luu.Location = new System.Drawing.Point(62, 733);
            this.btn_Luu.Name = "btn_Luu";
            this.btn_Luu.Size = new System.Drawing.Size(368, 60);
            this.btn_Luu.TabIndex = 13;
            this.btn_Luu.Text = "Thực Hiện Thao tác";
            this.btn_Luu.Click += new System.EventHandler(this.btn_Luu_Click);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.guna2Panel1.Controls.Add(this.tb_TimKiem);
            this.guna2Panel1.Controls.Add(this.btn_Luu);
            this.guna2Panel1.Controls.Add(this.tb_TenPhong);
            this.guna2Panel1.Controls.Add(this.tb_SoGhe);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.guna2Panel1.Location = new System.Drawing.Point(1038, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(492, 846);
            this.guna2Panel1.TabIndex = 13;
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
            this.tb_TimKiem.Location = new System.Drawing.Point(62, 38);
            this.tb_TimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_TimKiem.Name = "tb_TimKiem";
            this.tb_TimKiem.PlaceholderText = "Tìm kiếm (Tên Phòng)";
            this.tb_TimKiem.SelectedText = "";
            this.tb_TimKiem.Size = new System.Drawing.Size(351, 51);
            this.tb_TimKiem.TabIndex = 18;
            this.tb_TimKiem.TextChanged += new System.EventHandler(this.tb_TimKiem_TextChanged);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.Location = new System.Drawing.Point(29, 88);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(985, 1);
            this.panel1.TabIndex = 17;
            // 
            // UcQuanLyPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgv_Phong);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.btn_XemLichSu);
            this.Controls.Add(this.btn_LaySuatChieu);
            this.Controls.Add(this.btn_SuaPhong);
            this.Controls.Add(this.btn_XoaPhong);
            this.Controls.Add(this.btn_ThemPhong);
            this.Name = "UcQuanLyPhong";
            this.Size = new System.Drawing.Size(1530, 846);
            this.Load += new System.EventHandler(this.UcQuanLyPhong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Phong)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btn_ThemPhong;
        private Guna.UI2.WinForms.Guna2Button btn_XoaPhong;
        private Guna.UI2.WinForms.Guna2Button btn_SuaPhong;
        private Guna.UI2.WinForms.Guna2Button btn_LaySuatChieu;
        private Guna.UI2.WinForms.Guna2Button btn_XemLichSu;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_Phong;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhongID;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhong;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoGhe;
        private Guna.UI2.WinForms.Guna2TextBox tb_SoGhe;
        private Guna.UI2.WinForms.Guna2TextBox tb_TenPhong;
        private Guna.UI2.WinForms.Guna2Button btn_Luu;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2TextBox tb_TimKiem;
    }
}
