using System;
using System.Windows.Forms;

namespace QuanLySeagame33
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormBangXepHang());
        }
    }
}
