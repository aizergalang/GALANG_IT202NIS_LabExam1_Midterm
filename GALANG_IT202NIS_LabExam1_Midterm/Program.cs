using System;
using System.Windows.Forms;

namespace GALANG_IT202NIS_LabExam1_Midterm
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
