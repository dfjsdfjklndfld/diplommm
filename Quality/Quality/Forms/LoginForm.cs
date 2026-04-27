using System;
using System.Windows.Forms;
using Quality.Forms.Admin;
using Quality.Forms.Doctor;
using Quality.Forms.QualityManager;
using Quality.Forms.Shared;
using Quality.Services;

namespace Quality.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();
        public LoginForm() { InitializeComponent(); ApplyUi(); }
        private void ApplyUi(){ UiStyle.ApplyForm(this,false); Size = new System.Drawing.Size(420,310); MinimumSize = Size; MaximumSize = Size; UiStyle.StyleTextBox(txtLogin); UiStyle.StyleTextBox(txtPassword); UiStyle.StyleButton(btnLogin,true); txtPassword.PasswordChar='•'; }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = _auth.Login(txtLogin.Text, txtPassword.Text);
            if (user == null) { MessageBox.Show("Неверный пароль или логин", "Quality", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            Hide();
            Form next = user.Role == "admin" ? new AdminMainForm(user) : user.Role == "doctor" ? new DoctorMainForm(user) : new QualityManagerMainForm(user);
            next.FormClosed += (s,a)=>{ txtPassword.Clear(); txtLogin.Focus(); Show(); };
            next.Show();
        }
    }
}
