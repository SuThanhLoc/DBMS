namespace CinemaManagementSystem.Views
{
    partial class LichChieuTheoThoiGianForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LichChieuTheoThoiGianForm));
            this.dtp_BatDau = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dgv_SuatChieuTheoThoiGian = new Guna.UI2.WinForms.Guna2DataGridView();
            this.SuatChieuID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiGianBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiGianKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaVe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoGheConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtp_KetThuc = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.btn_Tim = new Guna.UI2.WinForms.Guna2Button();
            this.lb_TongSoSuatChieu = new System.Windows.Forms.Label();
            this.btn_Thoat = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SuatChieuTheoThoiGian)).BeginInit();
            this.SuspendLayout();
            // 
            // dtp_BatDau
            // 
            this.dtp_BatDau.AutoRoundedCorners = true;
            this.dtp_BatDau.Checked = true;
            this.dtp_BatDau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtp_BatDau.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtp_BatDau.Location = new System.Drawing.Point(136, 28);
            this.dtp_BatDau.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtp_BatDau.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtp_BatDau.Name = "dtp_BatDau";
            this.dtp_BatDau.Size = new System.Drawing.Size(229, 25);
            this.dtp_BatDau.TabIndex = 0;
            this.dtp_BatDau.Value = new System.DateTime(2025, 9, 22, 14, 55, 25, 444);
            // 
            // dgv_SuatChieuTheoThoiGian
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_SuatChieuTheoThoiGian.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_SuatChieuTheoThoiGian.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_SuatChieuTheoThoiGian.ColumnHeadersHeight = 42;
            this.dgv_SuatChieuTheoThoiGian.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_SuatChieuTheoThoiGian.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SuatChieuID,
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
            this.dgv_SuatChieuTheoThoiGian.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_SuatChieuTheoThoiGian.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv_SuatChieuTheoThoiGian.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_SuatChieuTheoThoiGian.Location = new System.Drawing.Point(0, 113);
            this.dgv_SuatChieuTheoThoiGian.Name = "dgv_SuatChieuTheoThoiGian";
            this.dgv_SuatChieuTheoThoiGian.RowHeadersVisible = false;
            this.dgv_SuatChieuTheoThoiGian.RowHeadersWidth = 62;
            this.dgv_SuatChieuTheoThoiGian.RowTemplate.Height = 28;
            this.dgv_SuatChieuTheoThoiGian.Size = new System.Drawing.Size(1080, 628);
            this.dgv_SuatChieuTheoThoiGian.TabIndex = 1;
            this.dgv_SuatChieuTheoThoiGian.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.HeaderStyle.Height = 42;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.ReadOnly = false;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.RowsStyle.Height = 28;
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            this.dgv_SuatChieuTheoThoiGian.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
            // 
            // SuatChieuID
            // 
            this.SuatChieuID.DataPropertyName = "SuatChieuID";
            this.SuatChieuID.HeaderText = "ID";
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
            this.SoGheConLai.HeaderText = "Số Ghế Còn Lại";
            this.SoGheConLai.MinimumWidth = 8;
            this.SoGheConLai.Name = "SoGheConLai";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Từ Ngày :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(20, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Đến Ngày :";
            // 
            // dtp_KetThuc
            // 
            this.dtp_KetThuc.AutoRoundedCorners = true;
            this.dtp_KetThuc.Checked = true;
            this.dtp_KetThuc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtp_KetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtp_KetThuc.Location = new System.Drawing.Point(136, 59);
            this.dtp_KetThuc.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtp_KetThuc.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtp_KetThuc.Name = "dtp_KetThuc";
            this.dtp_KetThuc.Size = new System.Drawing.Size(229, 25);
            this.dtp_KetThuc.TabIndex = 3;
            this.dtp_KetThuc.Value = new System.DateTime(2025, 9, 22, 14, 55, 25, 444);
            // 
            // btn_Tim
            // 
            this.btn_Tim.AutoRoundedCorners = true;
            this.btn_Tim.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Tim.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Tim.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Tim.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Tim.FillColor = System.Drawing.Color.Maroon;
            this.btn_Tim.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Tim.ForeColor = System.Drawing.Color.White;
            this.btn_Tim.Image = ((System.Drawing.Image)(resources.GetObject("btn_Tim.Image")));
            this.btn_Tim.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_Tim.Location = new System.Drawing.Point(382, 28);
            this.btn_Tim.Name = "btn_Tim";
            this.btn_Tim.Size = new System.Drawing.Size(65, 56);
            this.btn_Tim.TabIndex = 5;
            this.btn_Tim.Click += new System.EventHandler(this.btn_Tim_Click);
            // 
            // lb_TongSoSuatChieu
            // 
            this.lb_TongSoSuatChieu.AutoSize = true;
            this.lb_TongSoSuatChieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_TongSoSuatChieu.ForeColor = System.Drawing.Color.White;
            this.lb_TongSoSuatChieu.Location = new System.Drawing.Point(551, 44);
            this.lb_TongSoSuatChieu.Name = "lb_TongSoSuatChieu";
            this.lb_TongSoSuatChieu.Size = new System.Drawing.Size(189, 25);
            this.lb_TongSoSuatChieu.TabIndex = 7;
            this.lb_TongSoSuatChieu.Text = "Tổng số suất chiếu :";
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
            this.btn_Thoat.TabIndex = 8;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // LichChieuTheoThoiGianForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1080, 741);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.lb_TongSoSuatChieu);
            this.Controls.Add(this.btn_Tim);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtp_KetThuc);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgv_SuatChieuTheoThoiGian);
            this.Controls.Add(this.dtp_BatDau);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LichChieuTheoThoiGianForm";
            this.Text = "LichChieuTheoThoiGianForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SuatChieuTheoThoiGian)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DateTimePicker dtp_BatDau;
        private Guna.UI2.WinForms.Guna2DataGridView dgv_SuatChieuTheoThoiGian;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtp_KetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn SuatChieuID;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhim;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhong;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGianBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGianKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaVe;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoGheConLai;
        private Guna.UI2.WinForms.Guna2Button btn_Tim;
        private System.Windows.Forms.Label lb_TongSoSuatChieu;
        private Guna.UI2.WinForms.Guna2Button btn_Thoat;
    }
}