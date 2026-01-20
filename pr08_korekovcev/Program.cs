using System;
using System.Windows.Forms;

namespace FormsProject
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GuestForm()); // Запускаем форму гостя
        }
    }
}