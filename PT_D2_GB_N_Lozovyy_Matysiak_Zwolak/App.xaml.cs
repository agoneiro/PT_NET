using System;
using System.Runtime.InteropServices;
using System.Windows;

namespace PT_D2_GB_N_Lozovyy_Matysiak_Zwolak
{
    public partial class App : Application
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            AllocConsole(); // <- to dołącza konsolę na starcie aplikacji
        }
    }
}