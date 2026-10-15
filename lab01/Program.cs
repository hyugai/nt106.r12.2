using System.Windows.Forms;
using Lab01.Forms;

namespace Lab01;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
