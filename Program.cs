using System;
using System.Windows.Forms;

namespace Iyde.Attendance.Admin.WinForms.Variant3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}