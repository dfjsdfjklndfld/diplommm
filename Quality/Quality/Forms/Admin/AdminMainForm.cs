using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Quality.Forms.Shared;
using Quality.Models;
using Quality.Services;

namespace Quality.Forms.Admin
{
    public partial class AdminMainForm : Form
    {
        private readonly CurrentUser _user;
        private readonly CrudService _crud = new CrudService();
        private readonly AuditService _audit = new AuditService();
        private readonly ExcelReportService _excel = new ExcelReportService();

        public AdminMainForm(CurrentUser user)
        {
            _user = user;
            InitializeComponent();
            UiStyle.ApplyForm(this);
            UiStyle.StyleReadableGrid(grid);
            GridHelper.AttachModernGrid(grid, "AdminMainGrid");

            foreach (var button in new[] { btnRefresh, btnAdd, btnEdit, btnDelete, btnExport })
                UiStyle.StyleButton(button, button == btnAdd || button == btnExport);

            UiStyle.StyleButton(btnExit);
            lblUser.Text = "Администратор: " + _user.FullName;

            Load += (s, e) => { tabs.SelectedTab = tabDash; UpdateAdaptiveLayout(); LoadTab(); };
            Resize += (s, e) => { UpdateAdaptiveLayout(); if (IsDash) LoadCharts(); };
            tabs.SelectedIndexChanged += (s, e) => { txtFilter.Clear(); UpdateAdaptiveLayout(); LoadTab(); };
        }

        private bool IsDash => tabs.SelectedTab.Text == "Дашборд";

        private void LoadTab()
        {
            btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = !IsDash;
            btnExport.Visible = true;
            lblFilter.Visible = txtFilter.Visible = !IsDash;
            chartHost.Visible = IsDash;
            UpdateAdaptiveLayout();

            string sql = tabs.SelectedTab.Text switch
            {
                "Пользователи" => "SELECT id, username AS 'Логин', full_name AS 'ФИО', role AS 'Роль', department_id, phone AS 'Телефон', email AS 'Email', is_active AS 'Активен' FROM users ORDER BY id",
                "Отделения" => "SELECT id, name AS 'Отделение', description AS 'Описание', is_active AS 'Активно' FROM departments ORDER BY id",
                "Услуги" => "SELECT id, name AS 'Услуга', category AS 'Категория', price AS 'Цена', duration_minutes AS 'Минут', description AS 'Описание', is_active AS 'Активна' FROM medical_services ORDER BY category,name",
                _ => "SELECT (SELECT COUNT(*) FROM users) AS 'Пользователей',(SELECT COUNT(*) FROM users WHERE role='doctor') AS 'Врачей',(SELECT COUNT(*) FROM patients) AS 'Пациентов',(SELECT COUNT(*) FROM appointments) AS 'Приёмов',(SELECT COUNT(*) FROM medical_services) AS 'Услуг',(SELECT COUNT(*) FROM corrective_actions WHERE status!='completed' AND deadline<CURDATE()) AS 'Просроченных действий'"
            };

            grid.DataSource = _crud.Query(sql);
            HideIds();
            ConfigureGridColumns();
            ApplyFilter();

            if (IsDash)
                LoadCharts();
        }

        private void UpdateAdaptiveLayout()
        {
            int margin = 20;
            int bottom = 20;
            int availableWidth = Math.Max(600, ClientSize.Width - margin * 2);

            tabs.Width = availableWidth;
            btnExit.Left = ClientSize.Width - margin - btnExit.Width;
            btnRefresh.Left = btnExit.Left - 10 - btnRefresh.Width;
            btnExport.Left = ClientSize.Width - margin - btnExport.Width;
            txtFilter.Width = Math.Max(220, btnExport.Left - 20 - txtFilter.Left);

            grid.Width = availableWidth;

            if (IsDash)
            {
                grid.Height = 185;
                chartHost.Top = grid.Bottom + 15;
                chartHost.Width = availableWidth;
                chartHost.Height = Math.Max(160, ClientSize.Height - chartHost.Top - bottom);
            }
            else
            {
                grid.Height = Math.Max(260, ClientSize.Height - grid.Top - bottom);
            }
        }

        private void HideIds()
        {
            if (grid.Columns.Contains("id")) grid.Columns["id"].Visible = false;
            if (grid.Columns.Contains("department_id")) grid.Columns["department_id"].Visible = false;
        }


        private void ConfigureGridColumns()
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ScrollBars = ScrollBars.Both;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                column.MinimumWidth = 105;
                column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }

            SetColumnWidth("Логин", 140);
            SetColumnWidth("ФИО", 260);
            SetColumnWidth("Роль", 150);
            SetColumnWidth("Телефон", 170);
            SetColumnWidth("Email", 230);
            SetColumnWidth("Отделение", 240);
            SetColumnWidth("Описание", 380);
            SetColumnWidth("Услуга", 260);
            SetColumnWidth("Категория", 190);
            SetColumnWidth("Цена", 110);
            SetColumnWidth("Минут", 100);
        }

        private void SetColumnWidth(string columnName, int width)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                grid.Columns[columnName].FillWeight = width;
            }
        }

        private int SelectedId()
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("id")) return 0;
            return Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        }

        private object Cell(string name) => grid.CurrentRow?.Cells[name]?.Value;

        private void LoadCharts()
        {
            chartHost.Controls.Clear();
            var quality = ToChart(_crud.Query("SELECT d.name, ROUND(IFNULL(AVG(ps.service_quality_score),0),2) val FROM departments d LEFT JOIN patient_surveys ps ON ps.department_id=d.id GROUP BY d.id,d.name ORDER BY d.name"));
            var doctors = ToChart(_crud.Query("SELECT u.full_name name, COUNT(a.id) val FROM users u LEFT JOIN appointments a ON a.doctor_id=u.id WHERE u.role='doctor' GROUP BY u.id,u.full_name ORDER BY val DESC LIMIT 8"));
            int chartWidth = Math.Max(520, (chartHost.ClientSize.Width - 35) / 2);
            int chartHeight = Math.Max(260, chartHost.ClientSize.Height - 30);
            chartHost.Controls.Add(new SimpleChartPanel { Width = chartWidth, Height = chartHeight, ChartTitle = "Средняя оценка качества по отделениям", Data = quality });
            chartHost.Controls.Add(new SimpleChartPanel { Width = chartWidth, Height = chartHeight, ChartTitle = "Количество приёмов у врачей", Data = doctors });
        }

        private List<KeyValuePair<string, decimal>> ToChart(DataTable dt)
        {
            var list = new List<KeyValuePair<string, decimal>>();
            foreach (DataRow row in dt.Rows)
                list.Add(new KeyValuePair<string, decimal>(Convert.ToString(row[0]), Convert.ToDecimal(row[1])));
            return list;
        }

        private List<KeyValuePair<int, string>> Departments()
        {
            var dt = _crud.Query("SELECT id,name FROM departments WHERE is_active=1 ORDER BY name");
            var list = new List<KeyValuePair<int, string>> { new KeyValuePair<int, string>(0, "Без отделения") };
            foreach (DataRow row in dt.Rows)
                list.Add(new KeyValuePair<int, string>(Convert.ToInt32(row[0]), Convert.ToString(row[1])));
            return list;
        }

        private void txtFilter_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            GridHelper.ApplyQuickFilter(grid, txtFilter?.Text ?? string.Empty);
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadTab();
        private void btnExit_Click(object sender, EventArgs e) => Close();
        private void btnAdd_Click(object sender, EventArgs e) { if (tabs.SelectedTab.Text == "Пользователи") EditUser(0); else if (tabs.SelectedTab.Text == "Отделения") EditDepartment(0); else if (tabs.SelectedTab.Text == "Услуги") EditService(0); }
        private void btnEdit_Click(object sender, EventArgs e) { int id = SelectedId(); if (id <= 0) return; if (tabs.SelectedTab.Text == "Пользователи") EditUser(id); else if (tabs.SelectedTab.Text == "Отделения") EditDepartment(id); else if (tabs.SelectedTab.Text == "Услуги") EditService(id); }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = SelectedId();
            if (id <= 0) return;
            if (MessageBox.Show("Удалить выбранную запись?", "Quality", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string table = tabs.SelectedTab.Text == "Пользователи" ? "users" : tabs.SelectedTab.Text == "Отделения" ? "departments" : "medical_services";
            try
            {
                _crud.Execute($"DELETE FROM {table} WHERE id=@id", new MySqlParameter("@id", id));
                _audit.Log(_user.Id, "delete", table, id.ToString());
                LoadTab();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Удаление невозможно: запись используется в связанных данных.\n" + ex.Message, "Quality", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EditUser(int id)
        {
            using var form = new UserEditForm(id == 0 ? "Новый пользователь" : "Редактирование пользователя", Departments());

            form.SetData(
                id == 0 ? string.Empty : Convert.ToString(Cell("Логин")),
                id == 0 ? string.Empty : Convert.ToString(Cell("ФИО")),
                id == 0 ? "doctor" : Convert.ToString(Cell("Роль")),
                id == 0 || Cell("department_id") == DBNull.Value ? 0 : Convert.ToInt32(Cell("department_id")),
                id == 0 ? string.Empty : Convert.ToString(Cell("Телефон")),
                id == 0 ? string.Empty : Convert.ToString(Cell("Email")),
                id == 0);

            if (form.ShowDialog(this) != DialogResult.OK) return;

            object departmentId = form.DepartmentId == 0 ? DBNull.Value : form.DepartmentId;

            if (id == 0)
            {
                if (string.IsNullOrWhiteSpace(form.Password))
                {
                    MessageBox.Show("Введите пароль для нового пользователя.", "Quality", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _crud.Execute("INSERT INTO users(username,password,full_name,role,department_id,phone,email,is_active) VALUES(@u,@p,@f,@r,@d,@ph,@e,1)",
                    P("@u", form.UserName), P("@p", form.Password), P("@f", form.FullName), P("@r", form.Role), P("@d", departmentId), P("@ph", form.Phone), P("@e", form.Email));
            }
            else
            {
                string sql = string.IsNullOrWhiteSpace(form.Password)
                    ? "UPDATE users SET username=@u,full_name=@f,role=@r,department_id=@d,phone=@ph,email=@e WHERE id=@id"
                    : "UPDATE users SET username=@u,password=@p,full_name=@f,role=@r,department_id=@d,phone=@ph,email=@e WHERE id=@id";

                var parameters = new List<MySqlParameter>
                {
                    P("@u", form.UserName), P("@f", form.FullName), P("@r", form.Role), P("@d", departmentId),
                    P("@ph", form.Phone), P("@e", form.Email), P("@id", id)
                };

                if (!string.IsNullOrWhiteSpace(form.Password))
                    parameters.Add(P("@p", form.Password));

                _crud.Execute(sql, parameters.ToArray());
            }

            _audit.Log(_user.Id, id == 0 ? "insert" : "update", "users", id.ToString());
            LoadTab();
        }

        private void EditDepartment(int id)
        {
            var fields = new[]
            {
                new FieldSpec{Key="name",Label="Название",Required=true,Value=Cell("Отделение")},
                new FieldSpec{Key="description",Label="Описание",Type="memo",Value=Cell("Описание")}
            };

            using var form = new RecordEditForm(id == 0 ? "Новое отделение" : "Редактирование отделения", fields);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (id == 0) _crud.Execute("INSERT INTO departments(name,description,is_active) VALUES(@n,@d,1)", P("@n", form.Values["name"]), P("@d", form.Values["description"]));
            else _crud.Execute("UPDATE departments SET name=@n,description=@d WHERE id=@id", P("@n", form.Values["name"]), P("@d", form.Values["description"]), P("@id", id));

            _audit.Log(_user.Id, id == 0 ? "insert" : "update", "departments", id.ToString());
            LoadTab();
        }

        private void EditService(int id)
        {
            var fields = new[]
            {
                new FieldSpec{Key="name",Label="Название услуги",Required=true,Value=Cell("Услуга")},
                new FieldSpec{Key="category",Label="Категория",Value=Cell("Категория")},
                new FieldSpec{Key="price",Label="Цена",Value=Cell("Цена")},
                new FieldSpec{Key="duration",Label="Длительность, мин",Value=Cell("Минут")},
                new FieldSpec{Key="description",Label="Описание",Type="memo",Value=Cell("Описание")}
            };

            using var form = new RecordEditForm(id == 0 ? "Новая услуга" : "Редактирование услуги", fields);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (id == 0) _crud.Execute("INSERT INTO medical_services(name,category,price,duration_minutes,description,is_active) VALUES(@n,@c,@p,@m,@d,1)", P("@n", form.Values["name"]), P("@c", form.Values["category"]), P("@p", form.Values["price"]), P("@m", form.Values["duration"]), P("@d", form.Values["description"]));
            else _crud.Execute("UPDATE medical_services SET name=@n,category=@c,price=@p,duration_minutes=@m,description=@d WHERE id=@id", P("@n", form.Values["name"]), P("@c", form.Values["category"]), P("@p", form.Values["price"]), P("@m", form.Values["duration"]), P("@d", form.Values["description"]), P("@id", id));

            _audit.Log(_user.Id, id == 0 ? "insert" : "update", "medical_services", id.ToString());
            LoadTab();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                using var dialog = new SaveFileDialog
                {
                    Filter = "Excel (*.xlsx)|*.xlsx",
                    FileName = "Quality_Отчёт_администратора_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".xlsx",
                    Title = "Сохранить отчёт администратора"
                };

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                var sheets = new List<ExcelSheet>
                {
                    new ExcelSheet("Сводка", _crud.Query("SELECT (SELECT COUNT(*) FROM users) AS 'Пользователей', (SELECT COUNT(*) FROM users WHERE role='doctor') AS 'Врачей', (SELECT COUNT(*) FROM patients) AS 'Пациентов', (SELECT COUNT(*) FROM appointments) AS 'Приёмов', (SELECT COUNT(*) FROM medical_services) AS 'Услуг', (SELECT COUNT(*) FROM corrective_actions WHERE status!='completed' AND deadline<CURDATE()) AS 'Просроченных действий'")),
                    new ExcelSheet("Качество по отделениям", _crud.Query("SELECT d.name AS 'Отделение', ROUND(IFNULL(AVG(ps.service_quality_score),0),2) AS 'Качество', ROUND(IFNULL(AVG(ps.waiting_time_score),0),2) AS 'Ожидание', ROUND(IFNULL(AVG(ps.doctor_attention_score),0),2) AS 'Внимательность врача', ROUND(IFNULL(AVG(ps.cleanliness_score),0),2) AS 'Чистота', COUNT(ps.id) AS 'Опросов' FROM departments d LEFT JOIN patient_surveys ps ON ps.department_id=d.id GROUP BY d.id,d.name ORDER BY d.name")),
                    new ExcelSheet("Приёмы врачей", _crud.Query("SELECT u.full_name AS 'Врач', COUNT(a.id) AS 'Количество приёмов' FROM users u LEFT JOIN appointments a ON a.doctor_id=u.id WHERE u.role='doctor' GROUP BY u.id,u.full_name ORDER BY COUNT(a.id) DESC")),
                    new ExcelSheet("Проблемные отделения", _crud.Query("SELECT d.name AS 'Отделение', ROUND(AVG(ps.service_quality_score),2) AS 'Средняя оценка' FROM patient_surveys ps JOIN departments d ON ps.department_id=d.id GROUP BY d.id,d.name HAVING AVG(ps.service_quality_score) < 3 ORDER BY AVG(ps.service_quality_score)")),
                    new ExcelSheet("Просроченные действия", _crud.Query("SELECT ca.title AS 'Название', d.name AS 'Отделение', ca.status AS 'Статус', ca.priority AS 'Приоритет', ca.deadline AS 'Срок' FROM corrective_actions ca LEFT JOIN departments d ON d.id=ca.department_id WHERE ca.status!='completed' AND ca.deadline<CURDATE() ORDER BY ca.deadline"))
                };

                _excel.SaveReport(dialog.FileName, sheets);
                _audit.Log(_user.Id, "export", "admin_excel_report", dialog.FileName);
                MessageBox.Show("Отчёт Excel успешно сохранён.", "Quality", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось создать Excel-отчёт.\n" + ex.Message, "Quality", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private MySqlParameter P(string name, object value) => new MySqlParameter(name, value ?? DBNull.Value);
    }
}
