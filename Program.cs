using System;
using System.Windows.Forms;

namespace HizGostergesi
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new SpeedTrayContext());
        }
    }
}