using System;
using System.Windows.Forms;
using Quality.Data;
using Quality.Forms;

namespace Quality
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { DatabaseInitializer.Initialize(); }
            catch (Exception ex) { MessageBox.Show("Ошибка инициализации БД:\n" + ex.Message, "Quality", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            Application.Run(new LoginForm());
        }
    }
}
