namespace CinemaManagementSystem.UserControls
{
    partial class UcLogin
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
            this.lbl_Title = new System.Windows.Forms.Label();
            this.txt_Username = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_Password = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_Login = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.AutoSize = true;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.Location = new System.Drawing.Point(40, 30);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(253, 45);
            this.lbl_Title.TabIndex = 0;
            this.lbl_Title.Text = "Đăng nhập";
            // 
            // txt_Username
            // 
            this.txt_Username.PlaceholderText = "Tài khoản";
            this.txt_Username.Location = new System.Drawing.Point(48, 100);
            this.txt_Username.Size = new System.Drawing.Size(380, 45);
            this.txt_Username.TabIndex = 1;
            // 
            // txt_Password
            // 
            this.txt_Password.PlaceholderText = "Mật khẩu";
            this.txt_Password.PasswordChar = '•';
            this.txt_Password.Location = new System.Drawing.Point(48, 160);
            this.txt_Password.Size = new System.Drawing.Size(380, 45);
            this.txt_Password.TabIndex = 2;
            // 
            // btn_Login
            // 
            this.btn_Login.Text = "Đăng nhập";
            this.btn_Login.Location = new System.Drawing.Point(48, 220);
            this.btn_Login.Size = new System.Drawing.Size(180, 45);
            this.btn_Login.Click += new System.EventHandler(this.btn_Login_Click);
            // 
            // UcLogin
            // 
            this.Controls.Add(this.lbl_Title);
            this.Controls.Add(this.txt_Username);
            this.Controls.Add(this.txt_Password);
            this.Controls.Add(this.btn_Login);
            this.Name = "UcLogin";
            this.Size = new System.Drawing.Size(500, 320);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private Guna.UI2.WinForms.Guna2TextBox txt_Username;
        private Guna.UI2.WinForms.Guna2TextBox txt_Password;
        private Guna.UI2.WinForms.Guna2Button btn_Login;
    }
}












