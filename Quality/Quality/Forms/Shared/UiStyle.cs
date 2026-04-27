using System.Drawing;
using System.Windows.Forms;

namespace Quality.Forms.Shared
{
    public static class UiStyle
    {
        public static void ApplyForm(Form f, bool big = true)
        {
            f.Font = new Font("Segoe UI", 10F);
            f.BackColor = Color.FromArgb(245,246,248);
            f.StartPosition = FormStartPosition.CenterScreen;
            if (big) { f.MinimumSize = new Size(1050, 680); f.Size = new Size(1180, 760); }
        }
        public static void StyleButton(Button b, bool main = false)
        {
            b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0; b.Height = 38;
            b.BackColor = main ? Color.FromArgb(70,75,82) : Color.FromArgb(225,228,232);
            b.ForeColor = main ? Color.White : Color.FromArgb(35,35,35);
        }
        public static void StyleTextBox(TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle; t.Height = 34; t.Font = new Font("Segoe UI", 10F);
            t.Multiline = false;
        }
        public static void StyleReadableGrid(DataGridView g)
        {
            g.BackgroundColor = Color.White; g.BorderStyle = BorderStyle.None; g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; g.MultiSelect = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            g.ScrollBars = ScrollBars.Both;
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.DefaultCellStyle.Padding = new Padding(6);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            g.RowTemplate.Height = 44;
        }
        public static Label Label(string text, int x, int y, int w = 160) => new Label { Text = text, Left = x, Top = y, Width = w, Height = 22, ForeColor = Color.FromArgb(80,80,80) };
    }
}
