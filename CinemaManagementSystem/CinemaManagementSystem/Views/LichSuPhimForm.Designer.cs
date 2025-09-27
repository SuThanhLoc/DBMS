namespace CinemaManagementSystem.Views
{
    partial class LichSuPhimForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LichSuPhimForm));
            this.dgv_LichSuPhim = new Guna.UI2.WinForms.Guna2DataGridView();
            this.LichSuID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhimID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenPhim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TheLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DaoDien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThoiLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NguoiThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Thoat = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichSuPhim)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_LichSuPhim
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_LichSuPhim.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_LichSuPhim.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_LichSuPhim.ColumnHeadersHeight = 62;
            this.dgv_LichSuPhim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_LichSuPhim.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LichSuID,
            this.PhimID,
            this.TenPhim,
            this.TheLoai,
            this.DaoDien,
            this.ThoiLuong,
            this.MoTa,
            this.ThaoTac,
            this.NgayThaoTac,
            this.NguoiThaoTac});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_LichSuPhim.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_LichSuPhim.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv_LichSuPhim.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_LichSuPhim.Location = new System.Drawing.Point(0, 77);
            this.dgv_LichSuPhim.Name = "dgv_LichSuPhim";
            this.dgv_LichSuPhim.RowHeadersVisible = false;
            this.dgv_LichSuPhim.RowHeadersWidth = 62;
            this.dgv_LichSuPhim.RowTemplate.Height = 28;
            this.dgv_LichSuPhim.Size = new System.Drawing.Size(1080, 664);
            this.dgv_LichSuPhim.TabIndex = 0;
            this.dgv_LichSuPhim.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            this.dgv_LichSuPhim.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(48)))), ((int)(((byte)(52)))));
            this.dgv_LichSuPhim.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgv_LichSuPhim.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgv_LichSuPhim.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgv_LichSuPhim.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgv_LichSuPhim.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgv_LichSuPhim.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(56)))), ((int)(((byte)(62)))));
            this.dgv_LichSuPhim.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(16)))), ((int)(((byte)(18)))));
            this.dgv_LichSuPhim.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_LichSuPhim.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_LichSuPhim.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_LichSuPhim.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgv_LichSuPhim.ThemeStyle.HeaderStyle.Height = 62;
            this.dgv_LichSuPhim.ThemeStyle.ReadOnly = false;
            this.dgv_LichSuPhim.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.dgv_LichSuPhim.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_LichSuPhim.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_LichSuPhim.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.White;
            this.dgv_LichSuPhim.ThemeStyle.RowsStyle.Height = 28;
            this.dgv_LichSuPhim.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(117)))), ((int)(((byte)(119)))));
            this.dgv_LichSuPhim.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.White;
            // 
            // LichSuID
            // 
            this.LichSuID.DataPropertyName = "LichSuID";
            this.LichSuID.HeaderText = "Lịch SửID";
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
            this.ThoiLuong.HeaderText = "ThoiLuong";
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
            this.btn_Thoat.Location = new System.Drawing.Point(1022, 12);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(46, 44);
            this.btn_Thoat.TabIndex = 7;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // LichSuPhimForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1080, 741);
            this.Controls.Add(this.btn_Thoat);
            this.Controls.Add(this.dgv_LichSuPhim);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LichSuPhimForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LichSuPhimForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_LichSuPhim)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgv_LichSuPhim;
        private System.Windows.Forms.DataGridViewTextBoxColumn LichSuID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhimID;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenPhim;
        private System.Windows.Forms.DataGridViewTextBoxColumn TheLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn DaoDien;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThoiLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn MoTa;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThaoTac;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayThaoTac;
        private System.Windows.Forms.DataGridViewTextBoxColumn NguoiThaoTac;
        private Guna.UI2.WinForms.Guna2Button btn_Thoat;
    }
}