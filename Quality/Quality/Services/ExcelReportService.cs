using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml;

namespace Quality.Services
{
    public class ExcelSheet
    {
        public string Name { get; set; }
        public DataTable Data { get; set; }

        public ExcelSheet(string name, DataTable data)
        {
            Name = name;
            Data = data;
        }
    }

    public class ExcelReportService
    {
        public void SaveReport(string filePath, IEnumerable<ExcelSheet> sheets)
        {
            var sheetList = sheets.Where(s => s != null && s.Data != null).ToList();
            if (sheetList.Count == 0)
                throw new InvalidOperationException("Нет данных для формирования отчёта.");

            if (File.Exists(filePath))
                File.Delete(filePath);

            using (var archive = ZipFile.Open(filePath, ZipArchiveMode.Create))
            {
                AddText(archive, "[Content_Types].xml", BuildContentTypes(sheetList.Count));
                AddText(archive, "_rels/.rels", BuildRootRels());
                AddText(archive, "xl/workbook.xml", BuildWorkbook(sheetList));
                AddText(archive, "xl/_rels/workbook.xml.rels", BuildWorkbookRels(sheetList.Count));
                AddText(archive, "xl/styles.xml", BuildStyles());

                for (int i = 0; i < sheetList.Count; i++)
                    AddText(archive, $"xl/worksheets/sheet{i + 1}.xml", BuildWorksheet(sheetList[i].Data));
            }
        }

        private static void AddText(ZipArchive archive, string path, string content)
        {
            var entry = archive.CreateEntry(path, CompressionLevel.Optimal);
            using var stream = entry.Open();
            using var writer = new StreamWriter(stream, new UTF8Encoding(false));
            writer.Write(content);
        }

        private static string BuildContentTypes(int sheetCount)
        {
            var sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.Append("<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">");
            sb.Append("<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>");
            sb.Append("<Default Extension=\"xml\" ContentType=\"application/xml\"/>");
            sb.Append("<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>");
            sb.Append("<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>");
            for (int i = 1; i <= sheetCount; i++)
                sb.Append($"<Override PartName=\"/xl/worksheets/sheet{i}.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>");
            sb.Append("</Types>");
            return sb.ToString();
        }

        private static string BuildRootRels()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                   "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                   "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                   "</Relationships>";
        }

        private static string BuildWorkbook(List<ExcelSheet> sheets)
        {
            var sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.Append("<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
            sb.Append("<sheets>");
            for (int i = 0; i < sheets.Count; i++)
                sb.Append($"<sheet name=\"{XmlEscape(SafeSheetName(sheets[i].Name, i + 1))}\" sheetId=\"{i + 1}\" r:id=\"rId{i + 1}\"/>");
            sb.Append("</sheets></workbook>");
            return sb.ToString();
        }

        private static string BuildWorkbookRels(int sheetCount)
        {
            var sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.Append("<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            for (int i = 1; i <= sheetCount; i++)
                sb.Append($"<Relationship Id=\"rId{i}\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet{i}.xml\"/>");
            sb.Append($"<Relationship Id=\"rId{sheetCount + 1}\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>");
            sb.Append("</Relationships>");
            return sb.ToString();
        }

        private static string BuildStyles()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                   "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                   "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Segoe UI\"/></font><font><b/><sz val=\"11\"/><name val=\"Segoe UI\"/></font></fonts>" +
                   "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill></fills>" +
                   "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
                   "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                   "<cellXfs count=\"2\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/><xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/></cellXfs>" +
                   "</styleSheet>";
        }

        private static string BuildWorksheet(DataTable table)
        {
            var sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
            sb.Append(BuildColumns(table.Columns.Count));
            sb.Append("<sheetData>");
            sb.Append("<row r=\"1\">");
            for (int c = 0; c < table.Columns.Count; c++)
                sb.Append(Cell(c + 1, 1, table.Columns[c].ColumnName, true));
            sb.Append("</row>");

            for (int r = 0; r < table.Rows.Count; r++)
            {
                sb.Append($"<row r=\"{r + 2}\">");
                for (int c = 0; c < table.Columns.Count; c++)
                    sb.Append(Cell(c + 1, r + 2, table.Rows[r][c], false));
                sb.Append("</row>");
            }

            sb.Append("</sheetData>");
            if (table.Columns.Count > 0)
                sb.Append($"<autoFilter ref=\"A1:{ColumnName(table.Columns.Count)}{Math.Max(1, table.Rows.Count + 1)}\"/>");
            sb.Append("</worksheet>");
            return sb.ToString();
        }

        private static string BuildColumns(int count)
        {
            var sb = new StringBuilder("<cols>");
            for (int i = 1; i <= Math.Max(count, 1); i++)
                sb.Append($"<col min=\"{i}\" max=\"{i}\" width=\"24\" customWidth=\"1\"/>");
            sb.Append("</cols>");
            return sb.ToString();
        }

        private static string Cell(int column, int row, object value, bool header)
        {
            string cellRef = ColumnName(column) + row;
            string style = header ? " s=\"1\"" : string.Empty;

            if (value == null || value == DBNull.Value)
                return $"<c r=\"{cellRef}\"{style}/>";

            if (!header && IsNumber(value, out string number))
                return $"<c r=\"{cellRef}\"{style}><v>{number}</v></c>";

            string text = value is DateTime date ? date.ToString("dd.MM.yyyy HH:mm") : Convert.ToString(value);
            return $"<c r=\"{cellRef}\" t=\"inlineStr\"{style}><is><t>{XmlEscape(text)}</t></is></c>";
        }

        private static bool IsNumber(object value, out string number)
        {
            number = null;
            if (value is byte || value is short || value is int || value is long || value is float || value is double || value is decimal)
            {
                number = Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
                return true;
            }
            return false;
        }

        private static string ColumnName(int index)
        {
            var dividend = index;
            var columnName = string.Empty;
            while (dividend > 0)
            {
                int modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                dividend = (dividend - modulo) / 26;
            }
            return columnName;
        }

        private static string SafeSheetName(string name, int index)
        {
            if (string.IsNullOrWhiteSpace(name))
                name = "Лист " + index;
            foreach (char ch in new[] { ':', '\\', '/', '?', '*', '[', ']' })
                name = name.Replace(ch, ' ');
            return name.Length > 31 ? name.Substring(0, 31) : name;
        }

        private static string XmlEscape(string value)
        {
            return SecurityElementEscape(value ?? string.Empty);
        }

        private static string SecurityElementEscape(string value)
        {
            var sb = new StringBuilder(value.Length);
            foreach (var ch in value)
            {
                switch (ch)
                {
                    case '&': sb.Append("&amp;"); break;
                    case '<': sb.Append("&lt;"); break;
                    case '>': sb.Append("&gt;"); break;
                    case '\"': sb.Append("&quot;"); break;
                    case '\'': sb.Append("&apos;"); break;
                    default:
                        if (XmlConvert.IsXmlChar(ch)) sb.Append(ch);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}
