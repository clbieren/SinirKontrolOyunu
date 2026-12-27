using System;
using System.Windows.Forms;
using SinirKontrolOyunu.Database;
using SinirKontrolOyunu.Forms;

namespace SinirKontrolOyunu
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DbHelper.VeritabaniHazirla();
            Application.Run(new FrmLogin());
        }
    }
}
