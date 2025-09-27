namespace CinemaManagementSystem.UserControls
{
    partial class UcSuatChieu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcSuatChieu));
            this.pb_AnhPhim = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lbl_TenPhim = new System.Windows.Forms.Label();
            this.lbl_TenPhong = new System.Windows.Forms.Label();
            this.lbl_ThoiGianBatDau = new System.Windows.Forms.Label();
            this.lbl_ThoiGianKetThuc = new System.Windows.Forms.Label();
            this.lbl_GiaVe = new System.Windows.Forms.Label();
            this.lbl_SoGheConLai = new System.Windows.Forms.Label();
            this.btn_XoaSuatChieu = new Guna.UI2.WinForms.Guna2Button();
            this.btn_SuaSuatChieu = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.pb_AnhPhim)).BeginInit();
            this.SuspendLayout();
            // 
            // pb_AnhPhim
            // 
            this.pb_AnhPhim.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pb_AnhPhim.BackColor = System.Drawing.Color.Transparent;
            this.pb_AnhPhim.BorderRadius = 10;
            this.pb_AnhPhim.FillColor = System.Drawing.Color.Red;
            this.pb_AnhPhim.Image = ((System.Drawing.Image)(resources.GetObject("pb_AnhPhim.Image")));
            this.pb_AnhPhim.ImageRotate = 0F;
            this.pb_AnhPhim.Location = new System.Drawing.Point(3, 4);
            this.pb_AnhPhim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pb_AnhPhim.Name = "pb_AnhPhim";
            this.pb_AnhPhim.Size = new System.Drawing.Size(253, 267);
            this.pb_AnhPhim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_AnhPhim.TabIndex = 0;
            this.pb_AnhPhim.TabStop = false;
            // 
            // lbl_TenPhim
            // 
            this.lbl_TenPhim.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_TenPhim.AutoSize = true;
            this.lbl_TenPhim.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_TenPhim.ForeColor = System.Drawing.Color.White;
            this.lbl_TenPhim.Location = new System.Drawing.Point(262, 10);
            this.lbl_TenPhim.Name = "lbl_TenPhim";
            this.lbl_TenPhim.Size = new System.Drawing.Size(119, 32);
            this.lbl_TenPhim.TabIndex = 1;
            this.lbl_TenPhim.Text = "Tên phim";
            // 
            // lbl_TenPhong
            // 
            this.lbl_TenPhong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_TenPhong.AutoSize = true;
            this.lbl_TenPhong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lbl_TenPhong.ForeColor = System.Drawing.Color.Silver;
            this.lbl_TenPhong.Location = new System.Drawing.Point(263, 58);
            this.lbl_TenPhong.Name = "lbl_TenPhong";
            this.lbl_TenPhong.Size = new System.Drawing.Size(104, 28);
            this.lbl_TenPhong.TabIndex = 2;
            this.lbl_TenPhong.Text = "Tên phòng";
            // 
            // lbl_ThoiGianBatDau
            // 
            this.lbl_ThoiGianBatDau.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_ThoiGianBatDau.AutoSize = true;
            this.lbl_ThoiGianBatDau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_ThoiGianBatDau.ForeColor = System.Drawing.Color.Silver;
            this.lbl_ThoiGianBatDau.Location = new System.Drawing.Point(263, 106);
            this.lbl_ThoiGianBatDau.Name = "lbl_ThoiGianBatDau";
            this.lbl_ThoiGianBatDau.Size = new System.Drawing.Size(93, 25);
            this.lbl_ThoiGianBatDau.TabIndex = 3;
            this.lbl_ThoiGianBatDau.Text = "Bắt đầu: ...";
            // 
            // lbl_ThoiGianKetThuc
            // 
            this.lbl_ThoiGianKetThuc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_ThoiGianKetThuc.AutoSize = true;
            this.lbl_ThoiGianKetThuc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_ThoiGianKetThuc.ForeColor = System.Drawing.Color.Silver;
            this.lbl_ThoiGianKetThuc.Location = new System.Drawing.Point(263, 144);
            this.lbl_ThoiGianKetThuc.Name = "lbl_ThoiGianKetThuc";
            this.lbl_ThoiGianKetThuc.Size = new System.Drawing.Size(97, 25);
            this.lbl_ThoiGianKetThuc.TabIndex = 4;
            this.lbl_ThoiGianKetThuc.Text = "Kết thúc: ...";
            // 
            // lbl_GiaVe
            // 
            this.lbl_GiaVe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_GiaVe.AutoSize = true;
            this.lbl_GiaVe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_GiaVe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.lbl_GiaVe.Location = new System.Drawing.Point(263, 243);
            this.lbl_GiaVe.Name = "lbl_GiaVe";
            this.lbl_GiaVe.Size = new System.Drawing.Size(71, 28);
            this.lbl_GiaVe.TabIndex = 5;
            this.lbl_GiaVe.Text = "Giá vé";
            // 
            // lbl_SoGheConLai
            // 
            this.lbl_SoGheConLai.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_SoGheConLai.AutoSize = true;
            this.lbl_SoGheConLai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_SoGheConLai.ForeColor = System.Drawing.Color.Silver;
            this.lbl_SoGheConLai.Location = new System.Drawing.Point(263, 181);
            this.lbl_SoGheConLai.Name = "lbl_SoGheConLai";
            this.lbl_SoGheConLai.Size = new System.Drawing.Size(108, 25);
            this.lbl_SoGheConLai.TabIndex = 6;
            this.lbl_SoGheConLai.Text = "Ghế còn lại: ";
            // 
            // btn_XoaSuatChieu
            // 
            this.btn_XoaSuatChieu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_XoaSuatChieu.AutoRoundedCorners = true;
            this.btn_XoaSuatChieu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaSuatChieu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_XoaSuatChieu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_XoaSuatChieu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_XoaSuatChieu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(34)))), ((int)(((byte)(0)))));
            this.btn_XoaSuatChieu.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btn_XoaSuatChieu.ForeColor = System.Drawing.Color.White;
            this.btn_XoaSuatChieu.Location = new System.Drawing.Point(495, 233);
            this.btn_XoaSuatChieu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_XoaSuatChieu.Name = "btn_XoaSuatChieu";
            this.btn_XoaSuatChieu.Size = new System.Drawing.Size(90, 38);
            this.btn_XoaSuatChieu.TabIndex = 7;
            this.btn_XoaSuatChieu.Text = "Xóa";
            this.btn_XoaSuatChieu.Click += new System.EventHandler(this.btn_XoaSuatChieu_Click);
            // 
            // btn_SuaSuatChieu
            // 
            this.btn_SuaSuatChieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_SuaSuatChieu.AutoRoundedCorners = true;
            this.btn_SuaSuatChieu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_SuaSuatChieu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_SuaSuatChieu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_SuaSuatChieu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_SuaSuatChieu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btn_SuaSuatChieu.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btn_SuaSuatChieu.ForeColor = System.Drawing.Color.White;
            this.btn_SuaSuatChieu.Location = new System.Drawing.Point(495, 187);
            this.btn_SuaSuatChieu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btn_SuaSuatChieu.Name = "btn_SuaSuatChieu";
            this.btn_SuaSuatChieu.Size = new System.Drawing.Size(90, 38);
            this.btn_SuaSuatChieu.TabIndex = 8;
            this.btn_SuaSuatChieu.Text = "Sửa";
            this.btn_SuaSuatChieu.Click += new System.EventHandler(this.btn_SuaSuatChieu_Click);
            // 
            // UcSuatChieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.Controls.Add(this.lbl_TenPhim);
            this.Controls.Add(this.lbl_TenPhong);
            this.Controls.Add(this.lbl_SoGheConLai);
            this.Controls.Add(this.lbl_GiaVe);
            this.Controls.Add(this.lbl_ThoiGianKetThuc);
            this.Controls.Add(this.lbl_ThoiGianBatDau);
            this.Controls.Add(this.btn_XoaSuatChieu);
            this.Controls.Add(this.btn_SuaSuatChieu);
            this.Controls.Add(this.pb_AnhPhim);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UcSuatChieu";
            this.Size = new System.Drawing.Size(599, 275);
            this.Click += new System.EventHandler(this.UcSuatChieu_Click);
            ((System.ComponentModel.ISupportInitialize)(this.pb_AnhPhim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox pb_AnhPhim;
        private System.Windows.Forms.Label lbl_TenPhim;
        private System.Windows.Forms.Label lbl_TenPhong;
        private System.Windows.Forms.Label lbl_ThoiGianBatDau;
        private System.Windows.Forms.Label lbl_ThoiGianKetThuc;
        private System.Windows.Forms.Label lbl_GiaVe;
        private System.Windows.Forms.Label lbl_SoGheConLai;
        private Guna.UI2.WinForms.Guna2Button btn_XoaSuatChieu;
        private Guna.UI2.WinForms.Guna2Button btn_SuaSuatChieu;
    }
}
