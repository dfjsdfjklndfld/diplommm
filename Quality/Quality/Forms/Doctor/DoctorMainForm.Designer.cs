namespace Quality.Forms.Doctor
{
    partial class DoctorMainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSurvey;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabPatients;
        private System.Windows.Forms.TabPage tabApps;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.DataGridView grid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUser = new System.Windows.Forms.Label();
            btnExit = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            btnAdd = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnSurvey = new System.Windows.Forms.Button();
            lblFilter = new System.Windows.Forms.Label();
            txtFilter = new System.Windows.Forms.TextBox();
            tabs = new System.Windows.Forms.TabControl();
            tabPatients = new System.Windows.Forms.TabPage("Пациенты");
            tabApps = new System.Windows.Forms.TabPage("Приёмы");
            tabHistory = new System.Windows.Forms.TabPage("История");
            grid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();

            lblUser.Left = 20;
            lblUser.Top = 18;
            lblUser.Width = 620;
            lblUser.Height = 30;
            lblUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRefresh.Text = "Обновить";
            btnRefresh.Left = 900;
            btnRefresh.Top = 16;
            btnRefresh.Width = 120;
            btnRefresh.Height = 34;
            btnRefresh.Click += btnRefresh_Click;

            btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExit.Text = "Выход";
            btnExit.Left = 1030;
            btnExit.Top = 16;
            btnExit.Width = 110;
            btnExit.Height = 34;
            btnExit.Click += btnExit_Click;

            tabs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tabs.Left = 20;
            tabs.Top = 65;
            tabs.Width = 1120;
            tabs.Height = 38;
            tabs.Controls.Add(tabPatients);
            tabs.Controls.Add(tabApps);
            tabs.Controls.Add(tabHistory);

            btnAdd.Text = "Добавить";
            btnAdd.Left = 20;
            btnAdd.Top = 118;
            btnAdd.Width = 115;
            btnAdd.Height = 34;
            btnAdd.Click += btnAdd_Click;

            btnEdit.Text = "Редактировать";
            btnEdit.Left = 145;
            btnEdit.Top = 118;
            btnEdit.Width = 135;
            btnEdit.Height = 34;
            btnEdit.Click += btnEdit_Click;

            btnSurvey.Text = "Завершить + оценка";
            btnSurvey.Left = 290;
            btnSurvey.Top = 118;
            btnSurvey.Width = 170;
            btnSurvey.Height = 34;
            btnSurvey.Click += btnSurvey_Click;

            lblFilter.Text = "Фильтр:";
            lblFilter.Left = 485;
            lblFilter.Top = 125;
            lblFilter.Width = 65;
            lblFilter.Height = 22;

            txtFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtFilter.Left = 550;
            txtFilter.Top = 120;
            txtFilter.Width = 360;
            txtFilter.Height = 30;
            txtFilter.PlaceholderText = "Поиск по текущей таблице";
            txtFilter.TextChanged += txtFilter_TextChanged;

            grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grid.Left = 20;
            grid.Top = 165;
            grid.Width = 1120;
            grid.Height = 520;
            grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;

            Controls.Add(lblUser);
            Controls.Add(btnExit);
            Controls.Add(btnRefresh);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnSurvey);
            Controls.Add(lblFilter);
            Controls.Add(txtFilter);
            Controls.Add(tabs);
            Controls.Add(grid);

            Text = "Quality — врач";
            ClientSize = new System.Drawing.Size(1160, 720);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
