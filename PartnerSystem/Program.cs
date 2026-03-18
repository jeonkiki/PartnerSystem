using PartnerSystem.Forms;
using System;
using System.Windows.Forms;

namespace PartnerSystem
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