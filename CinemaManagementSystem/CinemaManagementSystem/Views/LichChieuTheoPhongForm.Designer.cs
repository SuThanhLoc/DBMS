namespace CinemaManagementSystem.Views
{
    partial class LichChieuTheoPhongForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LichChieuTheoPhongForm));
            this.dgv_LichChieuTheoPhong = new Guna.UI2.WinForms.Guna2DataGridView();
            this.TenPhim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiGianBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiGianKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaVe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoGheConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lb_TongSoLichChieu = new System.Windows.Forms.Label();
            this.btn_Thoat = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichChieuTheoPhong)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_LichChieuTheoPhong
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_LichChieuTheoPhong.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LichChieuTheoPhong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_LichChieuTheoPhong.ColumnHeadersHeight = 22;
            this.dgv_LichChieuTheoPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_LichChieuTheoPhong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TenPhim,
            this.TenPhong,
            this.ThoiGianBatDau,
            this.ThoiGianKetThuc,
            this.GiaVe,
            this.SoGheConLai});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LichChieuTheoPhong.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_LichChieuTheoPhong.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv_LichChieuTheoPhong.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_LichChieuTheoPhong.Location = new System.Drawing.Point(0, 75);
            this.dgv_LichChieuTheoPhong.Name = "dgv_LichChieuTheoPhong";
            this.dgv_LichChieuTheoPhong.RowHeadersVisible = false;
            this.dgv_LichChieuTheoPhong.RowHeadersWidth = 62;
            this.dgv_LichChieuTheoPhong.RowTemplate.Height = 28;
            this.dgv_LichChieuTheoPhong.Size = new System.Drawing.Size(1080, 666);
            this.dgv_LichChieuTheoPhong.TabIndex = 3;
            this.dgv_LichChieuTheoPhong.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            this.dgv_LichChieuTheoPhong.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_LichChieuTheoPhong.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_LichChieuTheoPhong.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_LichChieuTheoPhong.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_LichChieuTheoPhong.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_LichChieuTheoPhong.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_LichChieuTheoPhong.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_LichChieuTheoPhong.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            this.dgv_LichChieuTheoPhong.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_LichChieuTheoPhong.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_LichChieuTheoPhong.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_LichChieuTheoPhong.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_LichChieuTheoPhong.ThemeStyle.HeaderStyle.Height = 22;
            this.dgv_LichChieuTheoPhong.ThemeStyle.ReadOnly = false;
            this.dgv_LichChieuTheoPhong.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.dgv_LichChieuTheoPhong.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_LichChieuTheoPhong.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_LichChieuTheoPhong.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_LichChieuTheoPhong.ThemeStyle.RowsStyle.Height = 28;
            this.dgv_LichChieuTheoPhong.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            this.dgv_LichChieuTheoPhong.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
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
            this.ThoiGianBatDau.HeaderText = "Thời Gian Bắt Đầu";
            this.ThoiGianBatDau.MinimumWidth = 8;
            this.ThoiGianBatDau.Name = "ThoiGianBatDau";
            // 
            // ThoiGianKetThuc
            // 
            this.ThoiGianKetThuc.DataPropertyName = "ThoiGianKetThuc";
            this.ThoiGianKetThuc.HeaderText = "Thời Gian Kết Thúc";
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
            this.SoGheConLai.HeaderText = "Số Ghế Còn Lại";
            this.SoGheConLai.MinimumWidth = 8;
            this.SoGheConLai.Name = "SoGheConLai";
            // 
            // lb_TongSoLichChieu
            // 
            this.lb_TongSoLichChieu.AutoSize = true;
            this.lb_TongSoLichChieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_TongSoLichChieu.ForeColor = System.Drawing.Color.White;
            this.lb_TongSoLichChieu.Location = new System.Drawing.Point(12, 22);
            this.lb_TongSoLichChieu.Name = "lb_TongSoLichChieu";
            this.lb_TongSoLichChieu.Size = new System.Drawing.Size(201, 25);
            this.lb_TongSoLichChieu.TabIndex = 1;
            this.lb_TongSoLichChieu.Text = "Tổng số lịch chiếu :";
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
            // LichChieuTheoPhongForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1080, 741);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.lb_TongSoLichChieu);
            this.Controls.Add(this.dgv_LichChieuTheoPhong);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LichChieuTheoPhongForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LichChieuTheoPhongForm";
            this.Load += new System.EventHandler(this.LichChieuTheoPhongForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichChieuTheoPhong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgv_LichChieuTheoPhong;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhim;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhong;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGianBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGianKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaVe;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoGheConLai;
        private System.Windows.Forms.Label lb_TongSoLichChieu;
        private Guna.UI2.WinForms.Guna2Button btn_Thoat;
    }
}