using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Quality.Forms.Shared
{
    public class FieldSpec
    {
        public string Key { get; set; }
        public string Label { get; set; }
        public string Type { get; set; } = "text"; // text, memo, date, datetime, number, combo, password, phone
        public object Value { get; set; }
        public List<KeyValuePair<int, string>> Items { get; set; }
        public bool Required { get; set; }
    }

    public partial class RecordEditForm : Form
    {
        private readonly Dictionary<string, Control> _controls = new Dictionary<string, Control>();
        public Dictionary<string, object> Values { get; private set; } = new Dictionary<string, object>();

        public RecordEditForm(string title, IEnumerable<FieldSpec> fields)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 246, 248);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Width = 620;

            int y = 20;
            foreach (var field in fields)
            {
                var label = new Label
                {
                    Text = field.Label,
                    Left = 24,
                    Top = y + 6,
                    Width = 235,
                    Height = 26,
                    ForeColor = Color.FromArgb(45, 45, 45),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                Controls.Add(label);

                Control editor;
                if (field.Type == "memo")
                {
                    editor = new TextBox
                    {
                        Multiline = true,
                        ScrollBars = ScrollBars.Vertical,
                        Left = 275,
                        Top = y,
                        Width = 300,
                        Height = 72,
                        Text = Convert.ToString(field.Value ?? string.Empty)
                    };
                    y += 88;
                }
                else if (field.Type == "date" || field.Type == "datetime")
                {
                    var dateTime = new DateTimePicker
                    {
                        Left = 275,
                        Top = y,
                        Width = 300,
                        Height = 32,
                        Format = field.Type == "date" ? DateTimePickerFormat.Short : DateTimePickerFormat.Custom
                    };

                    if (field.Type == "datetime")
                        dateTime.CustomFormat = "dd.MM.yyyy HH:mm";

                    if (field.Value != null && DateTime.TryParse(Convert.ToString(field.Value), out var parsed))
                        dateTime.Value = parsed;

                    editor = dateTime;
                    y += 46;
                }
                else if (field.Type == "combo")
                {
                    var comboBox = new ComboBox
                    {
                        Left = 275,
                        Top = y,
                        Width = 300,
                        Height = 32,
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    comboBox.DisplayMember = "Value";
                    comboBox.ValueMember = "Key";

                    if (field.Items != null)
                    {
                        foreach (var item in field.Items)
                            comboBox.Items.Add(item);
                    }

                    if (field.Value != null && int.TryParse(Convert.ToString(field.Value), out var selectedValue))
                    {
                        for (int i = 0; i < comboBox.Items.Count; i++)
                        {
                            if (((KeyValuePair<int, string>)comboBox.Items[i]).Key == selectedValue)
                            {
                                comboBox.SelectedIndex = i;
                                break;
                            }
                        }
                    }

                    if (comboBox.SelectedIndex < 0 && comboBox.Items.Count > 0)
                        comboBox.SelectedIndex = 0;

                    editor = comboBox;
                    y += 46;
                }
                else
                {
                    var textBox = new TextBox
                    {
                        Left = 275,
                        Top = y,
                        Width = 300,
                        Height = 32,
                        Text = field.Type == "phone" ? FormatPhone(Convert.ToString(field.Value ?? string.Empty)) : Convert.ToString(field.Value ?? string.Empty)
                    };

                    if (field.Type == "password")
                        textBox.PasswordChar = '•';

                    if (field.Type == "phone")
                    {
                        textBox.PlaceholderText = "+7 (999) 123-45-67";
                        textBox.MaxLength = 18;
                        textBox.TextChanged += PhoneTextChanged;
                        textBox.KeyPress += PhoneKeyPress;
                    }

                    editor = textBox;
                    y += 46;
                }

                editor.Tag = field;
                _controls[field.Key] = editor;
                Controls.Add(editor);
            }

            var btnSave = new Button { Text = "Сохранить", Left = 355, Top = y + 10, Width = 105, Height = 38, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "Отмена", Left = 470, Top = y + 10, Width = 105, Height = 38, DialogResult = DialogResult.Cancel };
            btnSave.Click += SaveClick;

            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Height = Math.Min(y + 105, 760);
        }

        private void PhoneKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void PhoneTextChanged(object sender, EventArgs e)
        {
            if (sender is not TextBox textBox) return;

            var formatted = FormatPhone(textBox.Text);
            if (textBox.Text == formatted) return;

            textBox.TextChanged -= PhoneTextChanged;
            textBox.Text = formatted;
            textBox.SelectionStart = textBox.Text.Length;
            textBox.TextChanged += PhoneTextChanged;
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

        private void SaveClick(object sender, EventArgs e)
        {
            Values = new Dictionary<string, object>();

            foreach (var pair in _controls)
            {
                var spec = (FieldSpec)pair.Value.Tag;
                object value;

                if (pair.Value is TextBox textBox)
                    value = textBox.Text.Trim();
                else if (pair.Value is DateTimePicker dateTime)
                    value = spec.Type == "date" ? dateTime.Value.Date : dateTime.Value;
                else if (pair.Value is ComboBox comboBox && comboBox.SelectedItem is KeyValuePair<int, string> selectedItem)
                    value = selectedItem.Key;
                else
                    value = null;

                if (spec.Required && (value == null || string.IsNullOrWhiteSpace(Convert.ToString(value))))
                {
                    MessageBox.Show("Заполните поле: " + spec.Label, "Quality", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }

                if (spec.Type == "phone")
                {
                    var digits = DigitsOnly(Convert.ToString(value));
                    if (!string.IsNullOrWhiteSpace(digits) && digits.Length != 11)
                    {
                        MessageBox.Show("Телефон должен содержать 11 цифр. Пример: +7 (999) 123-45-67", "Quality", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DialogResult = DialogResult.None;
                        return;
                    }
                }

                Values[pair.Key] = value;
            }
        }
    }
}
