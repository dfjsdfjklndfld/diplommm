namespace Quality.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblTitle;
        protected override void Dispose(bool disposing){ if(disposing && (components!=null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            txtLogin = new System.Windows.Forms.TextBox(); txtPassword = new System.Windows.Forms.TextBox(); btnLogin = new System.Windows.Forms.Button(); lblTitle = new System.Windows.Forms.Label();
            SuspendLayout();
            lblTitle.Text = "Quality — вход"; lblTitle.Left = 40; lblTitle.Top = 28; lblTitle.Width = 320; lblTitle.Height = 36; lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            txtLogin.Left = 40; txtLogin.Top = 95; txtLogin.Width = 320; txtLogin.PlaceholderText = "Логин";
            txtPassword.Left = 40; txtPassword.Top = 145; txtPassword.Width = 320; txtPassword.PlaceholderText = "Пароль";
            btnLogin.Left = 40; btnLogin.Top = 200; btnLogin.Width = 320; btnLogin.Text = "Войти"; btnLogin.Click += btnLogin_Click;
            Controls.Add(lblTitle); Controls.Add(txtLogin); Controls.Add(txtPassword); Controls.Add(btnLogin);
            Text = "Авторизация"; ClientSize = new System.Drawing.Size(400,270); ResumeLayout(false); PerformLayout();
        }
    }
}
