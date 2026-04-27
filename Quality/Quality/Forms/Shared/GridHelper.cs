using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Quality.Forms.Shared
{
    public static class GridHelper
    {
        private sealed class GridState
        {
            public string Key = string.Empty;
            public string QuickFilter = string.Empty;
            public readonly Dictionary<string, string> ColumnFilters = new Dictionary<string, string>();
            public readonly Dictionary<string, string> OriginalHeaders = new Dictionary<string, string>();
            public bool WidthsLoaded;
            public bool RestoringWidths;
        }

        public static void AttachModernGrid(DataGridView grid, string key)
        {
            if (grid.Tag is GridState) return;

            var state = new GridState { Key = key };
            grid.Tag = state;

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeColumns = true;
            grid.AllowUserToResizeRows = true;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoGenerateColumns = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            grid.ScrollBars = ScrollBars.Both;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(232, 235, 238);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.Padding = new Padding(8, 7, 8, 7);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(35, 35, 35);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 226, 235);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 20, 20);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 251);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 240, 243);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(45, 45, 45);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            grid.RowTemplate.MinimumHeight = 38;

            grid.DataBindingComplete += (s, e) => PrepareColumns(grid);
            grid.ColumnWidthChanged += (s, e) => SaveColumnWidths(grid);
            grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;
            grid.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                    e.ToolTipText = Convert.ToString(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
            };
        }

        public static void ApplyQuickFilter(DataGridView grid, string text)
        {
            if (grid.Tag is not GridState state) return;
            state.QuickFilter = text?.Trim() ?? string.Empty;
            ApplyCombinedFilter(grid);
        }

        public static void ClearColumnFilters(DataGridView grid)
        {
            if (grid.Tag is not GridState state) return;
            state.ColumnFilters.Clear();
            ApplyCombinedFilter(grid);
            RefreshHeaders(grid);
        }

        private static void PrepareColumns(DataGridView grid)
        {
            if (grid.Tag is not GridState state) return;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!state.OriginalHeaders.ContainsKey(column.Name))
                    state.OriginalHeaders[column.Name] = column.HeaderText;

                column.SortMode = DataGridViewColumnSortMode.Automatic;
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                column.MinimumWidth = GetMinWidth(column.HeaderText);
                column.FillWeight = GetFillWeight(column.HeaderText);
                column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                column.Resizable = DataGridViewTriState.True;
            }

            LoadColumnWidths(grid);
            RefreshHeaders(grid);
        }

        private static int GetMinWidth(string header)
        {
            var h = (header ?? string.Empty).ToLowerInvariant();
            if (h.Contains("опис") || h.Contains("комментар") || h.Contains("рекомен") || h.Contains("адрес") || h.Contains("примеч")) return 220;
            if (h.Contains("фио") || h.Contains("пациент") || h.Contains("врач") || h.Contains("услуг") || h.Contains("название")) return 190;
            if (h.Contains("телефон") || h.Contains("паспорт") || h.Contains("полис") || h.Contains("снилс")) return 150;
            if (h.Contains("email")) return 180;
            if (h.Contains("дата") || h.Contains("срок")) return 130;
            if (h.Contains("качество") || h.Contains("оцен") || h.Contains("ожид") || h.Contains("чист")) return 115;
            return 105;
        }

        private static float GetFillWeight(string header)
        {
            var h = (header ?? string.Empty).ToLowerInvariant();
            if (h.Contains("опис") || h.Contains("комментар") || h.Contains("рекомен") || h.Contains("адрес") || h.Contains("примеч")) return 210;
            if (h.Contains("фио") || h.Contains("пациент") || h.Contains("врач") || h.Contains("услуг") || h.Contains("название")) return 170;
            if (h.Contains("email")) return 140;
            if (h.Contains("телефон") || h.Contains("паспорт") || h.Contains("полис") || h.Contains("снилс")) return 125;
            if (h.Contains("дата") || h.Contains("срок")) return 105;
            if (h.Contains("id")) return 50;
            return 100;
        }

        private static void Grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridView grid = sender as DataGridView;

            if (grid == null || e.ColumnIndex < 0)
                return;

            if (e.Button == MouseButtons.Right || Control.ModifierKeys == Keys.Control)
            {
                ShowColumnFilter(grid, e.ColumnIndex);
                return;
            }
        }

        private static void ShowColumnFilter(DataGridView grid, int columnIndex)
        {
            if (grid.Tag is not GridState state) return;
            var column = grid.Columns[columnIndex];
            if (!column.Visible) return;

            var menu = new ContextMenuStrip { ShowImageMargin = false, Width = 330 };
            var title = new ToolStripLabel("Фильтр по колонке: " + CleanHeader(column.HeaderText)) { Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            var input = new ToolStripTextBox { Width = 260, Text = state.ColumnFilters.ContainsKey(column.Name) ? state.ColumnFilters[column.Name] : string.Empty };
            var apply = new ToolStripMenuItem("Применить фильтр");
            var clear = new ToolStripMenuItem("Очистить фильтр этой колонки");
            var clearAll = new ToolStripMenuItem("Очистить все фильтры колонок");

            apply.Click += (s, e) =>
            {
                var value = input.Text.Trim();
                if (string.IsNullOrWhiteSpace(value)) state.ColumnFilters.Remove(column.Name);
                else state.ColumnFilters[column.Name] = value;
                ApplyCombinedFilter(grid);
                RefreshHeaders(grid);
            };
            clear.Click += (s, e) =>
            {
                state.ColumnFilters.Remove(column.Name);
                ApplyCombinedFilter(grid);
                RefreshHeaders(grid);
            };
            clearAll.Click += (s, e) => ClearColumnFilters(grid);

            input.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { apply.PerformClick(); menu.Close(); } };
            menu.Items.Add(title);
            menu.Items.Add(input);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(apply);
            menu.Items.Add(clear);
            menu.Items.Add(clearAll);

            var rect = grid.GetCellDisplayRectangle(columnIndex, -1, true);
            menu.Show(grid, rect.Left, rect.Bottom);
            input.Focus();
        }

        private static void ApplyCombinedFilter(DataGridView grid)
        {
            if (grid.Tag is not GridState state || grid.DataSource is not DataTable table) return;

            var filters = new List<string>();
            if (!string.IsNullOrWhiteSpace(state.QuickFilter))
            {
                var escaped = EscapeLikeValue(state.QuickFilter);
                var quickParts = new List<string>();
                foreach (DataColumn column in table.Columns)
                {
                    if (IsTechnicalColumn(column.ColumnName)) continue;
                    quickParts.Add($"CONVERT([{EscapeColumn(column.ColumnName)}], 'System.String') LIKE '%{escaped}%'");
                }
                if (quickParts.Count > 0) filters.Add("(" + string.Join(" OR ", quickParts) + ")");
            }

            foreach (var item in state.ColumnFilters.ToArray())
            {
                if (!table.Columns.Contains(item.Key) || string.IsNullOrWhiteSpace(item.Value)) continue;
                filters.Add($"CONVERT([{EscapeColumn(item.Key)}], 'System.String') LIKE '%{EscapeLikeValue(item.Value)}%'");
            }

            table.DefaultView.RowFilter = filters.Count == 0 ? string.Empty : string.Join(" AND ", filters);
        }

        private static bool IsTechnicalColumn(string name) => name == "id" || name.EndsWith("_id", StringComparison.OrdinalIgnoreCase);
        private static string EscapeColumn(string name) => name.Replace("]", "\\]");
        private static string EscapeLikeValue(string value) => value.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
        private static string CleanHeader(string header) => (header ?? string.Empty).Replace(" 🔎", string.Empty);

        private static void RefreshHeaders(DataGridView grid)
        {
            if (grid.Tag is not GridState state) return;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                var baseHeader = state.OriginalHeaders.ContainsKey(column.Name) ? state.OriginalHeaders[column.Name] : CleanHeader(column.HeaderText);
                column.HeaderText = state.ColumnFilters.ContainsKey(column.Name) ? baseHeader + " 🔎" : baseHeader;
            }
        }

        private static string WidthFile(GridState state)
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Quality");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, state.Key + "_columns.txt");
        }

        private static void LoadColumnWidths(DataGridView grid)
        {
            if (grid.Tag is not GridState state || state.WidthsLoaded) return;
            state.WidthsLoaded = true;
            var file = WidthFile(state);
            if (!File.Exists(file)) return;

            try
            {
                state.RestoringWidths = true;
                foreach (var line in File.ReadAllLines(file, Encoding.UTF8))
                {
                    var parts = line.Split('|');
                    if (parts.Length != 2 || !grid.Columns.Contains(parts[0])) continue;
                    if (float.TryParse(parts[1], out var weight) && weight > 10)
                    {
                        grid.Columns[parts[0]].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        grid.Columns[parts[0]].FillWeight = weight;
                    }
                }
            }
            catch { }
            finally { state.RestoringWidths = false; }
        }

        private static void SaveColumnWidths(DataGridView grid)
        {
            GridState state = grid.Tag as GridState;

            if (state == null || state.RestoringWidths || grid.Columns.Count == 0)
                return;

            try
            {
                var lines = grid.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .Select(c =>
                        c.Name + "|" +
                        Math.Max(10f, c.FillWeight).ToString(System.Globalization.CultureInfo.InvariantCulture))
                    .ToArray();

                File.WriteAllLines(WidthFile(state), lines, Encoding.UTF8);
            }
            catch
            {
            }
        }
    }
}
