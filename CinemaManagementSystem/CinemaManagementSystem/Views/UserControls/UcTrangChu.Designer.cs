namespace CinemaManagementSystem.Views.UserControls
{
    partial class UcTrangChu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcTrangChu));
            this.fl_panel = new System.Windows.Forms.FlowLayoutPanel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.tb_TimKiem = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fl_panel
            // 
            this.fl_panel.AutoScroll = true;
            this.fl_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.fl_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fl_panel.Location = new System.Drawing.Point(0, 68);
            this.fl_panel.Name = "fl_panel";
            this.fl_panel.Size = new System.Drawing.Size(1530, 778);
            this.fl_panel.TabIndex = 6;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(34)))), ((int)(((byte)(33)))));
            this.guna2Panel1.Controls.Add(this.tb_TimKiem);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1530, 68);
            this.guna2Panel1.TabIndex = 7;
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
            this.tb_TimKiem.Location = new System.Drawing.Point(14, 9);
            this.tb_TimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tb_TimKiem.Name = "tb_TimKiem";
            this.tb_TimKiem.PlaceholderText = "Tìm kiếm (Tên Phim, Thể Loại)";
            this.tb_TimKiem.SelectedText = "";
            this.tb_TimKiem.Size = new System.Drawing.Size(436, 51);
            this.tb_TimKiem.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.tb_TimKiem.TabIndex = 0;
            this.tb_TimKiem.TextChanged += new System.EventHandler(this.tb_TimKiem_TextChanged);
            // 
            // UcTrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.fl_panel);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "UcTrangChu";
            this.Size = new System.Drawing.Size(1530, 846);
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel fl_panel;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2TextBox tb_TimKiem;
    }
}
