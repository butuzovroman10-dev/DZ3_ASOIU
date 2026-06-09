using EmployeeApp.Data;
using EmployeeApp.Forms;

namespace EmployeeApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        using (var context = new AppDbContext())
        {
            context.InitializeDatabase();
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}