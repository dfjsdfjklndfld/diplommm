using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Quality.Forms.Shared;
using Quality.Models;
using Quality.Services;

namespace Quality.Forms.Doctor
{
    public partial class DoctorMainForm : Form
    {
        private readonly CurrentUser _user;
        private readonly CrudService _crud = new CrudService();
        private readonly AuditService _audit = new AuditService();

        public DoctorMainForm(CurrentUser user)
        {
            _user = user;
            InitializeComponent();
            UiStyle.ApplyForm(this);
            UiStyle.StyleReadableGrid(grid);
            GridHelper.AttachModernGrid(grid, "DoctorMainGrid");

            foreach (var button in new[] { btnRefresh, btnAdd, btnEdit, btnSurvey })
                UiStyle.StyleButton(button, button == btnAdd);

            UiStyle.StyleButton(btnExit);
            lblUser.Text = "Врач: " + _user.FullName;
            Load += (s, e) => { UpdateAdaptiveLayout(); LoadTab(); };
            Resize += (s, e) => UpdateAdaptiveLayout();
            tabs.SelectedIndexChanged += (s, e) => { txtFilter.Clear(); UpdateAdaptiveLayout(); LoadTab(); };
        }

        private void UpdateAdaptiveLayout()
        {
            int margin = 20;
            int availableWidth = Math.Max(600, ClientSize.Width - margin * 2);
            tabs.Width = availableWidth;
            btnExit.Left = ClientSize.Width - margin - btnExit.Width;
            btnRefresh.Left = btnExit.Left - 10 - btnRefresh.Width;
            txtFilter.Width = Math.Max(220, btnRefresh.Left - 20 - txtFilter.Left);
            grid.Width = availableWidth;
            grid.Height = Math.Max(260, ClientSize.Height - grid.Top - margin);
        }

        private void LoadTab()
        {
            btnAdd.Visible = btnEdit.Visible = tabs.SelectedTab.Text != "История";
            btnSurvey.Visible = tabs.SelectedTab.Text == "Приёмы";

            string sql = tabs.SelectedTab.Text switch
            {
                "Пациенты" => "SELECT id, card_number AS 'Карта', full_name AS 'ФИО пациента', birth_date AS 'Дата рождения', gender AS 'Пол', phone AS 'Телефон', email AS 'Email', policy_number AS 'Полис ОМС', snils AS 'СНИЛС', passport AS 'Паспорт', address AS 'Адрес', notes AS 'Примечание' FROM patients ORDER BY full_name",
                "Приёмы" => $"SELECT a.id, a.patient_id, a.department_id, a.appointment_date AS 'Дата и время', p.full_name AS 'Пациент', p.phone AS 'Телефон пациента', d.name AS 'Отделение', a.status AS 'Статус', a.diagnosis AS 'Диагноз', a.recommendations AS 'Рекомендации' FROM appointments a JOIN patients p ON p.id=a.patient_id JOIN departments d ON d.id=a.department_id WHERE a.doctor_id={_user.Id} ORDER BY a.appointment_date DESC",
                _ => $"SELECT a.id, a.appointment_date AS 'Дата', p.full_name AS 'Пациент', p.phone AS 'Телефон', GROUP_CONCAT(ms.name SEPARATOR ', ') AS 'Услуги', SUM(aps.price) AS 'Стоимость', a.status AS 'Статус' FROM appointments a JOIN patients p ON p.id=a.patient_id LEFT JOIN appointment_services aps ON aps.appointment_id=a.id LEFT JOIN medical_services ms ON ms.id=aps.service_id WHERE a.doctor_id={_user.Id} GROUP BY a.id ORDER BY a.appointment_date DESC"
            };

            grid.DataSource = _crud.Query(sql);
            HideIds();
            ApplyFilter();
        }

        private void HideIds()
        {
            foreach (var columnName in new[] { "id", "patient_id", "department_id" })
                if (grid.Columns.Contains(columnName)) grid.Columns[columnName].Visible = false;
        }

        private int SelectedId()
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("id")) return 0;
            return Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        }

        private object Cell(string name) => grid.CurrentRow?.Cells[name]?.Value;

        private List<KeyValuePair<int, string>> List(string sql)
        {
            var dt = _crud.Query(sql);
            var list = new List<KeyValuePair<int, string>>();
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
        private void btnAdd_Click(object sender, EventArgs e) { if (tabs.SelectedTab.Text == "Пациенты") EditPatient(0); else EditAppointment(0); }
        private void btnEdit_Click(object sender, EventArgs e) { var id = SelectedId(); if (id <= 0) return; if (tabs.SelectedTab.Text == "Пациенты") EditPatient(id); else EditAppointment(id); }

        private void EditPatient(int id)
        {
            var fields = new[]
            {
                new FieldSpec{Key="card",Label="Номер карты",Required=true,Value=Cell("Карта")},
                new FieldSpec{Key="name",Label="ФИО пациента",Required=true,Value=Cell("ФИО пациента")},
                new FieldSpec{Key="birth",Label="Дата рождения",Type="date",Value=Cell("Дата рождения")},
                new FieldSpec{Key="gender",Label="Пол",Value=Cell("Пол")},
                new FieldSpec{Key="phone",Label="Телефон",Type="phone",Value=Cell("Телефон")},
                new FieldSpec{Key="email",Label="Email",Value=Cell("Email")},
                new FieldSpec{Key="policy",Label="Полис ОМС",Value=Cell("Полис ОМС")},
                new FieldSpec{Key="snils",Label="СНИЛС",Value=Cell("СНИЛС")},
                new FieldSpec{Key="passport",Label="Паспорт",Value=Cell("Паспорт")},
                new FieldSpec{Key="address",Label="Адрес",Value=Cell("Адрес")},
                new FieldSpec{Key="notes",Label="Примечание",Type="memo",Value=Cell("Примечание")}
            };

            using var form = new RecordEditForm(id == 0 ? "Новый пациент" : "Редактирование пациента", fields);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            if (id == 0)
                _crud.Execute("INSERT INTO patients(card_number,full_name,birth_date,gender,phone,email,policy_number,snils,passport,address,notes) VALUES(@c,@n,@b,@g,@p,@e,@pol,@s,@pass,@a,@no)", P("@c", form.Values["card"]), P("@n", form.Values["name"]), P("@b", form.Values["birth"]), P("@g", form.Values["gender"]), P("@p", form.Values["phone"]), P("@e", form.Values["email"]), P("@pol", form.Values["policy"]), P("@s", form.Values["snils"]), P("@pass", form.Values["passport"]), P("@a", form.Values["address"]), P("@no", form.Values["notes"]));
            else
                _crud.Execute("UPDATE patients SET card_number=@c,full_name=@n,birth_date=@b,gender=@g,phone=@p,email=@e,policy_number=@pol,snils=@s,passport=@pass,address=@a,notes=@no WHERE id=@id", P("@c", form.Values["card"]), P("@n", form.Values["name"]), P("@b", form.Values["birth"]), P("@g", form.Values["gender"]), P("@p", form.Values["phone"]), P("@e", form.Values["email"]), P("@pol", form.Values["policy"]), P("@s", form.Values["snils"]), P("@pass", form.Values["passport"]), P("@a", form.Values["address"]), P("@no", form.Values["notes"]), P("@id", id));

            _audit.Log(_user.Id, id == 0 ? "insert" : "update", "patients", id.ToString());
            LoadTab();
        }

        private void EditAppointment(int id)
        {
            var fields = new[]
            {
                new FieldSpec{Key="patient",Label="Пациент",Type="combo",Required=true,Items=List("SELECT id,full_name FROM patients ORDER BY full_name"),Value=Cell("patient_id")},
                new FieldSpec{Key="dep",Label="Отделение",Type="combo",Required=true,Items=List("SELECT id,name FROM departments WHERE is_active=1 ORDER BY name"),Value=Cell("department_id")},
                new FieldSpec{Key="date",Label="Дата и время",Type="datetime",Value=Cell("Дата и время")??DateTime.Now},
                new FieldSpec{Key="status",Label="Статус",Type="combo",Items=new List<KeyValuePair<int,string>>{new(1,"planned"),new(2,"completed"),new(3,"cancelled")},Value=StatusVal(Convert.ToString(Cell("Статус")))},
                new FieldSpec{Key="diagnosis",Label="Диагноз",Type="memo",Value=Cell("Диагноз")},
                new FieldSpec{Key="rec",Label="Рекомендации",Type="memo",Value=Cell("Рекомендации")}
            };

            using var form = new RecordEditForm(id == 0 ? "Новый приём" : "Редактирование приёма", fields);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            var status = ((int)form.Values["status"]) == 1 ? "planned" : ((int)form.Values["status"] == 2 ? "completed" : "cancelled");
            if (id == 0)
                _crud.Execute("INSERT INTO appointments(patient_id,doctor_id,department_id,appointment_date,status,diagnosis,recommendations) VALUES(@p,@doc,@d,@dt,@s,@diag,@rec)", P("@p", form.Values["patient"]), P("@doc", _user.Id), P("@d", form.Values["dep"]), P("@dt", form.Values["date"]), P("@s", status), P("@diag", form.Values["diagnosis"]), P("@rec", form.Values["rec"]));
            else
                _crud.Execute("UPDATE appointments SET patient_id=@p,department_id=@d,appointment_date=@dt,status=@s,diagnosis=@diag,recommendations=@rec WHERE id=@id AND doctor_id=@doc", P("@p", form.Values["patient"]), P("@d", form.Values["dep"]), P("@dt", form.Values["date"]), P("@s", status), P("@diag", form.Values["diagnosis"]), P("@rec", form.Values["rec"]), P("@id", id), P("@doc", _user.Id));

            _audit.Log(_user.Id, id == 0 ? "insert" : "update", "appointments", id.ToString());
            LoadTab();
        }

        private int StatusVal(string status) => status == "completed" ? 2 : status == "cancelled" ? 3 : 1;

        private void btnSurvey_Click(object sender, EventArgs e)
        {
            int id = SelectedId();
            if (id <= 0) return;

            var fields = new[]
            {
                new FieldSpec{Key="quality",Label="Качество услуги (1-5)",Type="combo",Items=Scores(),Value=5},
                new FieldSpec{Key="doctor",Label="Внимательность врача (1-5)",Type="combo",Items=Scores(),Value=5},
                new FieldSpec{Key="waiting",Label="Время ожидания (1-5)",Type="combo",Items=Scores(),Value=5},
                new FieldSpec{Key="clean",Label="Чистота (1-5)",Type="combo",Items=Scores(),Value=5},
                new FieldSpec{Key="comment",Label="Комментарий",Type="memo"}
            };

            using var form = new RecordEditForm("Оценка качества после приёма", fields);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            _crud.Execute("UPDATE appointments SET status='completed' WHERE id=@id AND doctor_id=@doc", P("@id", id), P("@doc", _user.Id));
            _crud.Execute("INSERT INTO patient_surveys(appointment_id,patient_id,doctor_id,department_id,service_quality_score,doctor_attention_score,waiting_time_score,cleanliness_score,comment) SELECT id,patient_id,doctor_id,department_id,@q,@d,@w,@c,@com FROM appointments WHERE id=@id AND NOT EXISTS(SELECT 1 FROM patient_surveys WHERE appointment_id=@id)", P("@q", form.Values["quality"]), P("@d", form.Values["doctor"]), P("@w", form.Values["waiting"]), P("@c", form.Values["clean"]), P("@com", form.Values["comment"]), P("@id", id));
            LoadTab();
        }

        private List<KeyValuePair<int, string>> Scores() => new List<KeyValuePair<int, string>> { new(1, "1"), new(2, "2"), new(3, "3"), new(4, "4"), new(5, "5") };
        private MySqlParameter P(string name, object value) => new MySqlParameter(name, value ?? DBNull.Value);
    }
}
