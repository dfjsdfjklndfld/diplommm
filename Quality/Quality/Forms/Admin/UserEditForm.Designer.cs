namespace Quality.Forms.Admin
{
    partial class UserEditForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhoneExample;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUsername = new System.Windows.Forms.Label();
            lblPassword = new System.Windows.Forms.Label();
            lblFullName = new System.Windows.Forms.Label();
            lblRole = new System.Windows.Forms.Label();
            lblDepartment = new System.Windows.Forms.Label();
            lblPhone = new System.Windows.Forms.Label();
            lblEmail = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            txtPassword = new System.Windows.Forms.TextBox();
            txtFullName = new System.Windows.Forms.TextBox();
            cmbRole = new System.Windows.Forms.ComboBox();
            cmbDepartment = new System.Windows.Forms.ComboBox();
            txtPhone = new System.Windows.Forms.TextBox();
            txtEmail = new System.Windows.Forms.TextBox();
            lblPhoneExample = new System.Windows.Forms.Label();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            SuspendLayout();

            lblUsername.Text = "Логин";
            lblUsername.Left = 28;
            lblUsername.Top = 24;
            lblUsername.Width = 250;
            lblUsername.Height = 22;

            txtUsername.Left = 28;
            txtUsername.Top = 50;
            txtUsername.Width = 420;
            txtUsername.Height = 32;

            lblPassword.Text = "Пароль";
            lblPassword.Left = 28;
            lblPassword.Top = 92;
            lblPassword.Width = 420;
            lblPassword.Height = 22;

            txtPassword.Left = 28;
            txtPassword.Top = 118;
            txtPassword.Width = 420;
            txtPassword.Height = 32;
            txtPassword.PasswordChar = '•';

            lblFullName.Text = "ФИО";
            lblFullName.Left = 28;
            lblFullName.Top = 160;
            lblFullName.Width = 420;
            lblFullName.Height = 22;

            txtFullName.Left = 28;
            txtFullName.Top = 186;
            txtFullName.Width = 420;
            txtFullName.Height = 32;

            lblRole.Text = "Роль";
            lblRole.Left = 28;
            lblRole.Top = 228;
            lblRole.Width = 190;
            lblRole.Height = 22;

            cmbRole.Left = 28;
            cmbRole.Top = 254;
            cmbRole.Width = 200;
            cmbRole.Height = 32;
            cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            lblDepartment.Text = "Отделение";
            lblDepartment.Left = 248;
            lblDepartment.Top = 228;
            lblDepartment.Width = 200;
            lblDepartment.Height = 22;

            cmbDepartment.Left = 248;
            cmbDepartment.Top = 254;
            cmbDepartment.Width = 200;
            cmbDepartment.Height = 32;
            cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            lblPhone.Text = "Телефон";
            lblPhone.Left = 28;
            lblPhone.Top = 296;
            lblPhone.Width = 420;
            lblPhone.Height = 22;

            txtPhone.Left = 28;
            txtPhone.Top = 322;
            txtPhone.Width = 420;
            txtPhone.Height = 32;
            txtPhone.MaxLength = 18;
            txtPhone.PlaceholderText = "+7 (999) 123-45-67";
            txtPhone.KeyPress += txtPhone_KeyPress;
            txtPhone.TextChanged += txtPhone_TextChanged;

            lblPhoneExample.Text = "Пример: вводите только цифры 9991234567 — программа оформит номер сама";
            lblPhoneExample.Left = 28;
            lblPhoneExample.Top = 358;
            lblPhoneExample.Width = 420;
            lblPhoneExample.Height = 36;
            lblPhoneExample.ForeColor = System.Drawing.Color.FromArgb(95, 95, 95);

            lblEmail.Text = "Email";
            lblEmail.Left = 28;
            lblEmail.Top = 400;
            lblEmail.Width = 420;
            lblEmail.Height = 22;

            txtEmail.Left = 28;
            txtEmail.Top = 426;
            txtEmail.Width = 420;
            txtEmail.Height = 32;

            btnSave.Text = "Сохранить";
            btnSave.Left = 222;
            btnSave.Top = 480;
            btnSave.Width = 110;
            btnSave.Height = 38;
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "Отмена";
            btnCancel.Left = 340;
            btnCancel.Top = 480;
            btnCancel.Width = 108;
            btnCancel.Height = 38;
            btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(476, 545);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblRole);
            Controls.Add(cmbRole);
            Controls.Add(lblDepartment);
            Controls.Add(cmbDepartment);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblPhoneExample);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Пользователь";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
