namespace CinemaManagementSystem.Views
{
    partial class LichChieuTheoPhimForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LichChieuTheoPhimForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lb_TongSoLichChieu = new System.Windows.Forms.Label();
            this.btn_Thoat = new Guna.UI2.WinForms.Guna2Button();
            this.dgv_LichChieuTheoPhim = new Guna.UI2.WinForms.Guna2DataGridView();
            this.SuatChieuID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiGianBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiGianKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaVe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoGheConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichChieuTheoPhim)).BeginInit();
            this.SuspendLayout();
            // 
            // lb_TongSoLichChieu
            // 
            this.lb_TongSoLichChieu.AutoSize = true;
            this.lb_TongSoLichChieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_TongSoLichChieu.ForeColor = System.Drawing.Color.Transparent;
            this.lb_TongSoLichChieu.Location = new System.Drawing.Point(12, 31);
            this.lb_TongSoLichChieu.Name = "lb_TongSoLichChieu";
            this.lb_TongSoLichChieu.Size = new System.Drawing.Size(212, 25);
            this.lb_TongSoLichChieu.TabIndex = 1;
            this.lb_TongSoLichChieu.Text = "Tổng Số Lịch chiếu :";
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Thoat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Thoat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Thoat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Thoat.FillColor = System.Drawing.Color.Black;
            this.btn_Thoat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Thoat.ForeColor = System.Drawing.Color.White;
            this.btn_Thoat.Image = ((System.Drawing.Image)(resources.GetObject("btn_Thoat.Image")));
            this.btn_Thoat.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_Thoat.Location = new System.Drawing.Point(1022, 12);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(46, 44);
            this.btn_Thoat.TabIndex = 7;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // dgv_LichChieuTheoPhim
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgv_LichChieuTheoPhim.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LichChieuTheoPhim.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_LichChieuTheoPhim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_LichChieuTheoPhim.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SuatChieuID,
            this.TenPhim,
            this.TenPhong,
            this.ThoiGianBatDau,
            this.ThoiGianKetThuc,
            this.GiaVe,
            this.SoGheConLai});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LichChieuTheoPhim.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_LichChieuTheoPhim.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv_LichChieuTheoPhim.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_LichChieuTheoPhim.Location = new System.Drawing.Point(0, 120);
            this.dgv_LichChieuTheoPhim.Name = "dgv_LichChieuTheoPhim";
            this.dgv_LichChieuTheoPhim.RowHeadersVisible = false;
            this.dgv_LichChieuTheoPhim.RowHeadersWidth = 62;
            this.dgv_LichChieuTheoPhim.RowTemplate.Height = 28;
            this.dgv_LichChieuTheoPhim.Size = new System.Drawing.Size(1080, 621);
            this.dgv_LichChieuTheoPhim.TabIndex = 8;
            this.dgv_LichChieuTheoPhim.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv_LichChieuTheoPhim.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_LichChieuTheoPhim.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_LichChieuTheoPhim.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_LichChieuTheoPhim.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_LichChieuTheoPhim.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_LichChieuTheoPhim.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_LichChieuTheoPhim.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgv_LichChieuTheoPhim.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_LichChieuTheoPhim.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_LichChieuTheoPhim.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_LichChieuTheoPhim.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_LichChieuTheoPhim.ThemeStyle.HeaderStyle.Height = 22;
            this.dgv_LichChieuTheoPhim.ThemeStyle.ReadOnly = false;
            this.dgv_LichChieuTheoPhim.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgv_LichChieuTheoPhim.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_LichChieuTheoPhim.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_LichChieuTheoPhim.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgv_LichChieuTheoPhim.ThemeStyle.RowsStyle.Height = 28;
            this.dgv_LichChieuTheoPhim.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgv_LichChieuTheoPhim.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // SuatChieuID
            // 
            this.SuatChieuID.DataPropertyName = "SuatChieuID";
            this.SuatChieuID.HeaderText = "Suất Chiếu ID";
            this.SuatChieuID.MinimumWidth = 8;
            this.SuatChieuID.Name = "SuatChieuID";
            // 
            // TenPhim
            // 
            this.TenPhim.DataPropertyName = "TenPhim";
            this.TenPhim.HeaderText = "Tên Phim";
            this.TenPhim.MinimumWidth = 8;
            this.TenPhim.Name = "TenPhim";
            // 
            // TenPhong
            // 
            this.TenPhong.DataPropertyName = "TenPhong";
            this.TenPhong.HeaderText = "Tên Phòng";
            this.TenPhong.MinimumWidth = 8;
            this.TenPhong.Name = "TenPhong";
            // 
            // ThoiGianBatDau
            // 
            this.ThoiGianBatDau.DataPropertyName = "ThoiGianBatDau";
            this.ThoiGianBatDau.HeaderText = "Bắt Đầu";
            this.ThoiGianBatDau.MinimumWidth = 8;
            this.ThoiGianBatDau.Name = "ThoiGianBatDau";
            // 
            // ThoiGianKetThuc
            // 
            this.ThoiGianKetThuc.DataPropertyName = "ThoiGianKetThuc";
            this.ThoiGianKetThuc.HeaderText = "Kết Thúc";
            this.ThoiGianKetThuc.MinimumWidth = 8;
            this.ThoiGianKetThuc.Name = "ThoiGianKetThuc";
            // 
            // GiaVe
            // 
            this.GiaVe.DataPropertyName = "GiaVe";
            this.GiaVe.HeaderText = "Giá Vé";
            this.GiaVe.MinimumWidth = 8;
            this.GiaVe.Name = "GiaVe";
            // 
            // SoGheConLai
            // 
            this.SoGheConLai.DataPropertyName = "SoGheConLai";
            this.SoGheConLai.HeaderText = "Số Ghế";
            this.SoGheConLai.MinimumWidth = 8;
            this.SoGheConLai.Name = "SoGheConLai";
            // 
            // LichChieuTheoPhimForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1080, 741);
            this.Controls.Add(this.dgv_LichChieuTheoPhim);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.lb_TongSoLichChieu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LichChieuTheoPhimForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LichChieuTheoPhimForm";
            this.Load += new System.EventHandler(this.LichChieuTheoPhimForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichChieuTheoPhim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lb_TongSoLichChieu;
        private Guna.UI2.WinForms.Guna2Button btn_Thoat;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_LichChieuTheoPhim;
        private System.Windows.Forms.DataGridViewTextBoxColumn SuatChieuID;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhim;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhong;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGianBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGianKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaVe;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoGheConLai;
    }
}