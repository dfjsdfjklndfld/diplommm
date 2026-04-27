using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Quality.Forms.Shared;

namespace Quality.Forms.Admin
{
    public partial class UserEditForm : Form
    {
        private bool _formattingPhone;

        public string UserName => txtUsername.Text.Trim();
        public string Password => txtPassword.Text;
        public string FullName => txtFullName.Text.Trim();
        public string Role => Convert.ToString(cmbRole.SelectedItem);
        public int DepartmentId => cmbDepartment.SelectedItem is KeyValuePair<int, string> item ? item.Key : 0;
        public string Phone => txtPhone.Text.Trim();
        public string Email => txtEmail.Text.Trim();

        public UserEditForm(string title, IEnumerable<KeyValuePair<int, string>> departments)
        {
            InitializeComponent();
            Text = title;
            ApplyStyle();
            FillRoles();
            FillDepartments(departments);
        }

        public void SetData(string username, string fullName, string role, int departmentId, string phone, string email, bool isNew)
        {
            txtUsername.Text = username ?? string.Empty;
            txtFullName.Text = fullName ?? string.Empty;
            txtPassword.Text = string.Empty;
            lblPassword.Text = isNew ? "Пароль" : "Новый пароль (можно оставить пустым)";
            txtPhone.Text = FormatPhone(phone ?? string.Empty);
            txtEmail.Text = email ?? string.Empty;

            cmbRole.SelectedItem = string.IsNullOrWhiteSpace(role) ? "doctor" : role;
            SelectDepartment(departmentId);
        }

        private void ApplyStyle()
        {
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 246, 248);

            foreach (Control control in Controls)
            {
                if (control is TextBox textBox)
                    UiStyle.StyleTextBox(textBox);
                else if (control is ComboBox comboBox)
                    comboBox.Font = new Font("Segoe UI", 10F);
            }

            UiStyle.StyleButton(btnSave, true);
            UiStyle.StyleButton(btnCancel, false);
        }

        private void FillRoles()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("admin");
            cmbRole.Items.Add("doctor");
            cmbRole.Items.Add("quality_manager");
            cmbRole.SelectedIndex = 1;
        }

        private void FillDepartments(IEnumerable<KeyValuePair<int, string>> departments)
        {
            cmbDepartment.DisplayMember = "Value";
            cmbDepartment.ValueMember = "Key";
            cmbDepartment.Items.Clear();

            foreach (var department in departments)
                cmbDepartment.Items.Add(department);

            if (cmbDepartment.Items.Count > 0)
                cmbDepartment.SelectedIndex = 0;
        }

        private void SelectDepartment(int departmentId)
        {
            for (int i = 0; i < cmbDepartment.Items.Count; i++)
            {
                if (((KeyValuePair<int, string>)cmbDepartment.Items[i]).Key == departmentId)
                {
                    cmbDepartment.SelectedIndex = i;
                    return;
                }
            }

            if (cmbDepartment.Items.Count > 0)
                cmbDepartment.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserName))
            {
                MessageBox.Show("Введите логин.", "Quality", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(FullName))
            {
                MessageBox.Show("Введите ФИО пользователя.", "Quality", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                txtFullName.Focus();
                return;
            }

            var digits = DigitsOnly(Phone);
            if (!string.IsNullOrWhiteSpace(digits) && digits.Length != 11)
            {
                MessageBox.Show("Телефон должен содержать 11 цифр. Пример: +7 (999) 123-45-67", "Quality", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                txtPhone.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            if (_formattingPhone) return;
            _formattingPhone = true;
            txtPhone.Text = FormatPhone(txtPhone.Text);
            txtPhone.SelectionStart = txtPhone.Text.Length;
            _formattingPhone = false;
        }

        private static string DigitsOnly(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            return new string(value.Where(char.IsDigit).ToArray());
        }

        private static string FormatPhone(string value)
        {
            var digits = DigitsOnly(value);
            if (string.IsNullOrWhiteSpace(digits)) return string.Empty;
            if (digits.StartsWith("8")) digits = "7" + digits.Substring(1);
            if (!digits.StartsWith("7")) digits = "7" + digits;
            if (digits.Length > 11) digits = digits.Substring(0, 11);

            if (digits.Length <= 1) return "+7";

            var local = digits.Substring(1);
            var builder = new StringBuilder("+7");

            if (local.Length > 0)
            {
                builder.Append(" (");
                builder.Append(local.Substring(0, Math.Min(3, local.Length)));
                if (local.Length >= 3) builder.Append(")");
            }

            if (local.Length > 3)
            {
                builder.Append(" ");
                builder.Append(local.Substring(3, Math.Min(3, local.Length - 3)));
            }

            if (local.Length > 6)
            {
                builder.Append("-");
                builder.Append(local.Substring(6, Math.Min(2, local.Length - 6)));
            }

            if (local.Length > 8)
            {
                builder.Append("-");
                builder.Append(local.Substring(8, Math.Min(2, local.Length - 8)));
            }

            return builder.ToString();
        }
    }
}
