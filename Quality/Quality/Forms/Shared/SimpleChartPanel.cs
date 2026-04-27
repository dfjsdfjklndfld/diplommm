using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Quality.Forms.Shared
{
    public class SimpleChartPanel : Panel
    {
        public string ChartTitle { get; set; } = "График";
        public List<KeyValuePair<string, decimal>> Data { get; set; } = new List<KeyValuePair<string, decimal>>();

        public SimpleChartPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Padding = new Padding(12);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using var titleFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            using var labelFont = new Font("Segoe UI", 8.5F);
            using var valueFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.FromArgb(35, 35, 35));
            using var mutedBrush = new SolidBrush(Color.FromArgb(95, 95, 95));
            using var barBrush = new SolidBrush(Color.FromArgb(62, 76, 91));
            using var gridPen = new Pen(Color.FromArgb(225, 225, 225));
            using var axisPen = new Pen(Color.FromArgb(155, 155, 155));

            g.DrawString(ChartTitle, titleFont, textBrush, 14, 12);

            if (Data == null || Data.Count == 0)
            {
                g.DrawString("Нет данных для отображения", labelFont, mutedBrush, 14, 48);
                return;
            }

            int left = 58;
            int top = 52;
            int bottom = Height - 78;
            int right = Width - 20;

            if (bottom <= top || right <= left) return;

            decimal max = Math.Max(1, Data.Max(x => x.Value));
            decimal roundedMax = Math.Ceiling(max);

            for (int i = 0; i <= 4; i++)
            {
                int y = bottom - (int)((bottom - top) * i / 4.0);
                g.DrawLine(gridPen, left, y, right, y);
                var label = (roundedMax * i / 4m).ToString("0.#");
                g.DrawString(label, labelFont, mutedBrush, 12, y - 8);
            }

            g.DrawLine(axisPen, left, bottom, right, bottom);
            g.DrawLine(axisPen, left, top, left, bottom);

            int count = Data.Count;
            int gap = Math.Max(8, Math.Min(18, (right - left) / Math.Max(1, count * 5)));
            int barWidth = Math.Max(24, (right - left - gap * (count + 1)) / Math.Max(1, count));

            for (int i = 0; i < count; i++)
            {
                var item = Data[i];
                int height = (int)((bottom - top - 8) * (double)(item.Value / roundedMax));
                int x = left + gap + i * (barWidth + gap);
                int y = bottom - height;

                var rect = new Rectangle(x, y, barWidth, height);
                g.FillRectangle(barBrush, rect);
                g.DrawRectangle(Pens.WhiteSmoke, rect);

                var value = item.Value.ToString("0.##");
                var valueSize = g.MeasureString(value, valueFont);
                g.DrawString(value, valueFont, textBrush, x + (barWidth - valueSize.Width) / 2, Math.Max(top, y - 22));

                string name = item.Key ?? string.Empty;
                if (name.Length > 15) name = name.Substring(0, 14) + "…";
                var nameSize = g.MeasureString(name, labelFont);
                g.DrawString(name, labelFont, mutedBrush, x + (barWidth - nameSize.Width) / 2, bottom + 10);
            }
        }
    }
}
