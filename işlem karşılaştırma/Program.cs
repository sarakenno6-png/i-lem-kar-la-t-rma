using System;
using System.Windows.Forms;

namespace işlem_karşılaştırma
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            VeriTabani.Baslat();
            Application.Run(new FormGiris());
        }
    }
}