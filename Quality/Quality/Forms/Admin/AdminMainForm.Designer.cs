namespace Quality.Forms.Admin
{
    partial class AdminMainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabDash;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabDeps;
        private System.Windows.Forms.TabPage tabServices;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.FlowLayoutPanel chartHost;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUser = new System.Windows.Forms.Label();
            btnExit = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            btnAdd = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnExport = new System.Windows.Forms.Button();
            lblFilter = new System.Windows.Forms.Label();
            txtFilter = new System.Windows.Forms.TextBox();
            tabs = new System.Windows.Forms.TabControl();
            tabDash = new System.Windows.Forms.TabPage("Дашборд");
            tabUsers = new System.Windows.Forms.TabPage("Пользователи");
            tabDeps = new System.Windows.Forms.TabPage("Отделения");
            tabServices = new System.Windows.Forms.TabPage("Услуги");
            grid = new System.Windows.Forms.DataGridView();
            chartHost = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();

            lblUser.Left = 20;
            lblUser.Top = 18;
            lblUser.Width = 610;
            lblUser.Height = 30;
            lblUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRefresh.Text = "Обновить";
            btnRefresh.Left = 895;
            btnRefresh.Top = 16;
            btnRefresh.Width = 120;
            btnRefresh.Height = 34;
            btnRefresh.Click += btnRefresh_Click;

            btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExit.Text = "Выход";
            btnExit.Left = 1025;
            btnExit.Top = 16;
            btnExit.Width = 115;
            btnExit.Height = 34;
            btnExit.Click += btnExit_Click;

            tabs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tabs.Left = 20;
            tabs.Top = 65;
            tabs.Width = 1120;
            tabs.Height = 38;
            tabs.Controls.Add(tabDash);
            tabs.Controls.Add(tabUsers);
            tabs.Controls.Add(tabDeps);
            tabs.Controls.Add(tabServices);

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

            btnDelete.Text = "Удалить";
            btnDelete.Left = 290;
            btnDelete.Top = 118;
            btnDelete.Width = 115;
            btnDelete.Height = 34;
            btnDelete.Click += btnDelete_Click;

            btnExport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnExport.Text = "Отчёт Excel";
            btnExport.Left = 1000;
            btnExport.Top = 118;
            btnExport.Width = 140;
            btnExport.Height = 34;
            btnExport.Click += btnExport_Click;

            lblFilter.Text = "Фильтр:";
            lblFilter.Left = 425;
            lblFilter.Top = 125;
            lblFilter.Width = 65;
            lblFilter.Height = 22;

            txtFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtFilter.Left = 490;
            txtFilter.Top = 120;
            txtFilter.Width = 330;
            txtFilter.Height = 30;
            txtFilter.PlaceholderText = "Введите текст для поиска по таблице";
            txtFilter.TextChanged += txtFilter_TextChanged;

            grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            grid.Left = 20;
            grid.Top = 165;
            grid.Width = 1120;
            grid.Height = 520;
            grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;

            chartHost.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            chartHost.Left = 20;
            chartHost.Top = 375;
            chartHost.Width = 1120;
            chartHost.Height = 315;
            chartHost.Visible = false;
            chartHost.AutoScroll = true;
            chartHost.WrapContents = true;
            chartHost.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;

            Controls.Add(lblUser);
            Controls.Add(btnRefresh);
            Controls.Add(btnExit);
            Controls.Add(tabs);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnExport);
            Controls.Add(lblFilter);
            Controls.Add(txtFilter);
            Controls.Add(grid);
            Controls.Add(chartHost);

            Text = "Quality — администратор";
            ClientSize = new System.Drawing.Size(1160, 720);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
