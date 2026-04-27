using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Quality.Forms.Shared;
using Quality.Models;
using Quality.Services;

namespace Quality.Forms.QualityManager
{
    public partial class QualityManagerMainForm : Form
    { private readonly CurrentUser _user; private readonly CrudService _crud=new CrudService(); private readonly AuditService _audit=new AuditService(); private readonly ExcelReportService _excel=new ExcelReportService();
      public QualityManagerMainForm(CurrentUser user){_user=user;InitializeComponent();UiStyle.ApplyForm(this);UiStyle.StyleReadableGrid(grid);GridHelper.AttachModernGrid(grid, "QualityManagerMainGrid");foreach(var b in new[]{btnRefresh,btnAdd,btnEdit,btnDelete,btnExport})UiStyle.StyleButton(b,b==btnAdd || b==btnExport);UiStyle.StyleButton(btnExit);lblUser.Text="Менеджер по качеству: "+_user.FullName;Load+=(s,e)=>{ UpdateAdaptiveLayout(); LoadTab(); };Resize+=(s,e)=>UpdateAdaptiveLayout();tabs.SelectedIndexChanged+=(s,e)=>{ txtFilter.Clear(); UpdateAdaptiveLayout(); LoadTab(); };}
      private void UpdateAdaptiveLayout(){int margin=20;int availableWidth=Math.Max(600,ClientSize.Width-margin*2);tabs.Width=availableWidth;btnExit.Left=ClientSize.Width-margin-btnExit.Width;btnRefresh.Left=btnExit.Left-10-btnRefresh.Width;btnExport.Left=ClientSize.Width-margin-btnExport.Width;txtFilter.Width=Math.Max(220,btnExport.Left-20-txtFilter.Left);grid.Width=availableWidth;grid.Height=Math.Max(260,ClientSize.Height-grid.Top-margin);}
      private void LoadTab(){ bool actions=tabs.SelectedTab.Text=="Действия"; btnAdd.Visible=btnEdit.Visible=btnDelete.Visible=actions;btnExport.Visible=true; string sql=tabs.SelectedTab.Text switch {"Показатели"=>"SELECT d.name AS 'Отделение', ROUND(AVG(ps.service_quality_score),2) AS 'Качество', ROUND(AVG(ps.waiting_time_score),2) AS 'Ожидание', ROUND(AVG(ps.doctor_attention_score),2) AS 'Внимательность врача', ROUND(AVG(ps.cleanliness_score),2) AS 'Чистота', COUNT(ps.id) AS 'Опросов' FROM departments d LEFT JOIN patient_surveys ps ON ps.department_id=d.id GROUP BY d.id,d.name ORDER BY d.name","Опросы"=>"SELECT ps.id, ps.created_at AS 'Дата', d.name AS 'Отделение', u.full_name AS 'Врач', ps.service_quality_score AS 'Качество', ps.waiting_time_score AS 'Ожидание', ps.comment AS 'Комментарий пациента' FROM patient_surveys ps JOIN departments d ON d.id=ps.department_id JOIN users u ON u.id=ps.doctor_id ORDER BY ps.created_at DESC","Действия"=>"SELECT ca.id, ca.department_id, ca.title AS 'Название', d.name AS 'Отделение', ca.status AS 'Статус', ca.priority AS 'Приоритет', ca.deadline AS 'Срок', ca.description AS 'Описание', ca.result AS 'Результат' FROM corrective_actions ca LEFT JOIN departments d ON d.id=ca.department_id ORDER BY ca.deadline",_=>"SELECT ms.name AS 'Популярная услуга', COUNT(aps.id) AS 'Количество назначений', IFNULL(SUM(aps.price),0) AS 'Сумма' FROM medical_services ms LEFT JOIN appointment_services aps ON aps.service_id=ms.id GROUP BY ms.id,ms.name ORDER BY COUNT(aps.id) DESC, ms.name"}; grid.DataSource=_crud.Query(sql); HideIds(); ApplyFilter();}
      private void HideIds(){ foreach(var c in new[]{"id","department_id"}) if(grid.Columns.Contains(c)) grid.Columns[c].Visible=false; }
      private int SelectedId(){ if(grid.CurrentRow==null||!grid.Columns.Contains("id"))return 0; return Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);} private object Cell(string n)=>grid.CurrentRow?.Cells[n]?.Value;
      private List<KeyValuePair<int,string>> Departments(){ var dt=_crud.Query("SELECT id,name FROM departments WHERE is_active=1 ORDER BY name"); var l=new List<KeyValuePair<int,string>>(); foreach(DataRow r in dt.Rows) l.Add(new KeyValuePair<int,string>(Convert.ToInt32(r[0]),Convert.ToString(r[1]))); return l; }
      private void txtFilter_TextChanged(object sender,EventArgs e)=>ApplyFilter();
      private void ApplyFilter(){ GridHelper.ApplyQuickFilter(grid, txtFilter?.Text ?? string.Empty); }
      private void btnRefresh_Click(object sender,EventArgs e)=>LoadTab(); private void btnExit_Click(object sender,EventArgs e)=>Close();
      private void btnExport_Click(object sender, EventArgs e)
      {
          try
          {
              using var dialog = new SaveFileDialog
              {
                  Filter = "Excel (*.xlsx)|*.xlsx",
                  FileName = "Quality_Отчёт_качества_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".xlsx",
                  Title = "Сохранить отчёт менеджера по качеству"
              };

              if (dialog.ShowDialog(this) != DialogResult.OK)
                  return;

              var sheets = new List<ExcelSheet>
              {
                  new ExcelSheet("Показатели", _crud.Query("SELECT d.name AS 'Отделение', ROUND(IFNULL(AVG(ps.service_quality_score),0),2) AS 'Качество', ROUND(IFNULL(AVG(ps.waiting_time_score),0),2) AS 'Ожидание', ROUND(IFNULL(AVG(ps.doctor_attention_score),0),2) AS 'Внимательность врача', ROUND(IFNULL(AVG(ps.cleanliness_score),0),2) AS 'Чистота', COUNT(ps.id) AS 'Опросов' FROM departments d LEFT JOIN patient_surveys ps ON ps.department_id=d.id GROUP BY d.id,d.name ORDER BY d.name")),
                  new ExcelSheet("Опросы", _crud.Query("SELECT ps.created_at AS 'Дата', d.name AS 'Отделение', u.full_name AS 'Врач', ps.service_quality_score AS 'Качество', ps.waiting_time_score AS 'Ожидание', ps.doctor_attention_score AS 'Внимательность врача', ps.cleanliness_score AS 'Чистота', ps.comment AS 'Комментарий' FROM patient_surveys ps JOIN departments d ON d.id=ps.department_id JOIN users u ON u.id=ps.doctor_id ORDER BY ps.created_at DESC")),
                  new ExcelSheet("Действия", _crud.Query("SELECT ca.title AS 'Название', d.name AS 'Отделение', ca.status AS 'Статус', ca.priority AS 'Приоритет', ca.deadline AS 'Срок', ca.description AS 'Описание', ca.result AS 'Результат' FROM corrective_actions ca LEFT JOIN departments d ON d.id=ca.department_id ORDER BY ca.deadline")),
                  new ExcelSheet("Популярные услуги", _crud.Query("SELECT ms.name AS 'Услуга', COUNT(aps.id) AS 'Количество назначений', IFNULL(SUM(aps.price),0) AS 'Сумма' FROM medical_services ms LEFT JOIN appointment_services aps ON aps.service_id=ms.id GROUP BY ms.id,ms.name ORDER BY COUNT(aps.id) DESC, ms.name")),
                  new ExcelSheet("Динамика по месяцам", _crud.Query("SELECT DATE_FORMAT(ps.created_at,'%Y-%m') AS 'Месяц', ROUND(AVG(ps.service_quality_score),2) AS 'Средняя оценка качества', COUNT(ps.id) AS 'Опросов' FROM patient_surveys ps GROUP BY DATE_FORMAT(ps.created_at,'%Y-%m') ORDER BY DATE_FORMAT(ps.created_at,'%Y-%m')"))
              };

              _excel.SaveReport(dialog.FileName, sheets);
              _audit.Log(_user.Id, "export", "quality_excel_report", dialog.FileName);
              MessageBox.Show("Отчёт Excel успешно сохранён.", "Quality", MessageBoxButtons.OK, MessageBoxIcon.Information);
          }
          catch (Exception ex)
          {
              MessageBox.Show("Не удалось создать Excel-отчёт.\n" + ex.Message, "Quality", MessageBoxButtons.OK, MessageBoxIcon.Error);
          }
      }

      private void btnAdd_Click(object sender,EventArgs e)=>EditAction(0); private void btnEdit_Click(object sender,EventArgs e){var id=SelectedId(); if(id>0)EditAction(id);} private void btnDelete_Click(object sender,EventArgs e){var id=SelectedId(); if(id<=0)return; if(MessageBox.Show("Удалить корректирующее действие?","Quality",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return; _crud.Execute("DELETE FROM corrective_actions WHERE id=@id",P("@id",id)); _audit.Log(_user.Id,"delete","corrective_actions",id.ToString()); LoadTab();}
      private void EditAction(int id){ var fields=new[]{new FieldSpec{Key="title",Label="Название",Required=true,Value=Cell("Название")},new FieldSpec{Key="dep",Label="Отделение",Type="combo",Items=Departments(),Value=Cell("department_id")},new FieldSpec{Key="status",Label="Статус",Type="combo",Items=new List<KeyValuePair<int,string>>{new(1,"planned"),new(2,"in_progress"),new(3,"completed"),new(4,"overdue")},Value=StatusVal(Convert.ToString(Cell("Статус")))},new FieldSpec{Key="priority",Label="Приоритет",Type="combo",Items=new List<KeyValuePair<int,string>>{new(1,"low"),new(2,"medium"),new(3,"high")},Value=PriorityVal(Convert.ToString(Cell("Приоритет")))},new FieldSpec{Key="deadline",Label="Срок",Type="date",Value=Cell("Срок")??DateTime.Today.AddDays(14)},new FieldSpec{Key="description",Label="Описание",Type="memo",Value=Cell("Описание")},new FieldSpec{Key="result",Label="Результат",Type="memo",Value=Cell("Результат")}}; using var f=new RecordEditForm(id==0?"Новое корректирующее действие":"Редактирование действия",fields); if(f.ShowDialog(this)!=DialogResult.OK)return; string st=StatusName((int)f.Values["status"]); string pr=PriorityName((int)f.Values["priority"]); if(id==0)_crud.Execute("INSERT INTO corrective_actions(title,department_id,status,priority,deadline,description,result,responsible_user_id) VALUES(@t,@d,@s,@p,@dl,@desc,@r,@u)",P("@t",f.Values["title"]),P("@d",f.Values["dep"]),P("@s",st),P("@p",pr),P("@dl",f.Values["deadline"]),P("@desc",f.Values["description"]),P("@r",f.Values["result"]),P("@u",_user.Id)); else _crud.Execute("UPDATE corrective_actions SET title=@t,department_id=@d,status=@s,priority=@p,deadline=@dl,description=@desc,result=@r WHERE id=@id",P("@t",f.Values["title"]),P("@d",f.Values["dep"]),P("@s",st),P("@p",pr),P("@dl",f.Values["deadline"]),P("@desc",f.Values["description"]),P("@r",f.Values["result"]),P("@id",id)); _audit.Log(_user.Id,id==0?"insert":"update","corrective_actions",id.ToString()); LoadTab(); }
      private int StatusVal(string s)=>s=="in_progress"?2:s=="completed"?3:s=="overdue"?4:1; private string StatusName(int v)=>v==2?"in_progress":v==3?"completed":v==4?"overdue":"planned"; private int PriorityVal(string s)=>s=="high"?3:s=="medium"?2:1; private string PriorityName(int v)=>v==3?"high":v==2?"medium":"low"; private MySqlParameter P(string n, object v)=>new MySqlParameter(n,v??DBNull.Value);
    }
}
