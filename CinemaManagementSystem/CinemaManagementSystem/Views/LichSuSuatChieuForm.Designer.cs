namespace CinemaManagementSystem.Views
{
    partial class LichSuSuatChieuForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LichSuSuatChieuForm));
            this.dgv_LichSuSuatChieu = new Guna.UI2.WinForms.Guna2DataGridView();
            this.LichSuID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhimID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhongID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiGianBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiGianKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GiaVe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoGheConLai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NguoiThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Thoat = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichSuSuatChieu)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_LichSuSuatChieu
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_LichSuSuatChieu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LichSuSuatChieu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_LichSuSuatChieu.ColumnHeadersHeight = 42;
            this.dgv_LichSuSuatChieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_LichSuSuatChieu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LichSuID,
            this.PhimID,
            this.PhongID,
            this.ThoiGianBatDau,
            this.ThoiGianKetThuc,
            this.GiaVe,
            this.SoGheConLai,
            this.ThaoTac,
            this.NgayThaoTac,
            this.NguoiThaoTac});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LichSuSuatChieu.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_LichSuSuatChieu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv_LichSuSuatChieu.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_LichSuSuatChieu.Location = new System.Drawing.Point(0, 53);
            this.dgv_LichSuSuatChieu.Name = "dgv_LichSuSuatChieu";
            this.dgv_LichSuSuatChieu.RowHeadersVisible = false;
            this.dgv_LichSuSuatChieu.RowHeadersWidth = 62;
            this.dgv_LichSuSuatChieu.RowTemplate.Height = 28;
            this.dgv_LichSuSuatChieu.Size = new System.Drawing.Size(1080, 688);
            this.dgv_LichSuSuatChieu.TabIndex = 0;
            this.dgv_LichSuSuatChieu.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            this.dgv_LichSuSuatChieu.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_LichSuSuatChieu.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_LichSuSuatChieu.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_LichSuSuatChieu.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_LichSuSuatChieu.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_LichSuSuatChieu.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_LichSuSuatChieu.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_LichSuSuatChieu.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            this.dgv_LichSuSuatChieu.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_LichSuSuatChieu.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_LichSuSuatChieu.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_LichSuSuatChieu.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_LichSuSuatChieu.ThemeStyle.HeaderStyle.Height = 42;
            this.dgv_LichSuSuatChieu.ThemeStyle.ReadOnly = false;
            this.dgv_LichSuSuatChieu.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.dgv_LichSuSuatChieu.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_LichSuSuatChieu.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_LichSuSuatChieu.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_LichSuSuatChieu.ThemeStyle.RowsStyle.Height = 28;
            this.dgv_LichSuSuatChieu.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            this.dgv_LichSuSuatChieu.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
            // 
            // LichSuID
            // 
            this.LichSuID.DataPropertyName = "LichSuID";
            this.LichSuID.HeaderText = "LichSuID";
            this.LichSuID.MinimumWidth = 8;
            this.LichSuID.Name = "LichSuID";
            // 
            // PhimID
            // 
            this.PhimID.DataPropertyName = "PhimID";
            this.PhimID.HeaderText = "PhimID";
            this.PhimID.MinimumWidth = 8;
            this.PhimID.Name = "PhimID";
            // 
            // PhongID
            // 
            this.PhongID.DataPropertyName = "PhongID";
            this.PhongID.HeaderText = "PhongID";
            this.PhongID.MinimumWidth = 8;
            this.PhongID.Name = "PhongID";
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
            // ThaoTac
            // 
            this.ThaoTac.DataPropertyName = "ThaoTac";
            this.ThaoTac.HeaderText = "Thao Tác";
            this.ThaoTac.MinimumWidth = 8;
            this.ThaoTac.Name = "ThaoTac";
            // 
            // NgayThaoTac
            // 
            this.NgayThaoTac.DataPropertyName = "NgayThaoTac";
            this.NgayThaoTac.HeaderText = "Ngày Thao Tác";
            this.NgayThaoTac.MinimumWidth = 8;
            this.NgayThaoTac.Name = "NgayThaoTac";
            // 
            // NguoiThaoTac
            // 
            this.NguoiThaoTac.DataPropertyName = "NguoiThaoTac";
            this.NguoiThaoTac.HeaderText = "Người Thao Tác";
            this.NguoiThaoTac.MinimumWidth = 8;
            this.NguoiThaoTac.Name = "NguoiThaoTac";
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
            this.btn_Thoat.Location = new System.Drawing.Point(1022, 3);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(46, 44);
            this.btn_Thoat.TabIndex = 6;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // LichSuSuatChieuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1080, 741);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.dgv_LichSuSuatChieu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LichSuSuatChieuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LichSuSuatChieuForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichSuSuatChieu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgv_LichSuSuatChieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn LichSuID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhimID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhongID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGianBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiGianKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn GiaVe;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoGheConLai;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThaoTac;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayThaoTac;
        private System.Windows.Forms.DataGridViewTextBoxColumn NguoiThaoTac;
        private Guna.UI2.WinForms.Guna2Button btn_Thoat;
    }
}