using System;
using System.Windows.Forms;

namespace UserSistemPenjualanDiecase
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormUser()); 
        }
    }
}