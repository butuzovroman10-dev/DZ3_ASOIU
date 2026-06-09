using System.Windows.Forms;

namespace EmployeeApp.Forms;

public partial class MainForm : Form
{
    private Button btnPositions;
    private Button btnEmployees;
    private Button btnReport;

    public MainForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Учёт работников";
        this.Size = new System.Drawing.Size(400, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        btnPositions = new Button
        {
            Text = "Должности",
            Location = new System.Drawing.Point(100, 50),
            Size = new System.Drawing.Size(180, 40)
        };
        btnPositions.Click += (s, e) => { new PositionsForm().ShowDialog(); };

        btnEmployees = new Button
        {
            Text = "Работники",
            Location = new System.Drawing.Point(100, 120),
            Size = new System.Drawing.Size(180, 40)
        };
        btnEmployees.Click += (s, e) => { new EmployeesForm().ShowDialog(); };

        btnReport = new Button
        {
            Text = "Отчёт",
            Location = new System.Drawing.Point(100, 190),
            Size = new System.Drawing.Size(180, 40)
        };
        btnReport.Click += (s, e) => { new ReportForm().ShowDialog(); };

        Controls.Add(btnPositions);
        Controls.Add(btnEmployees);
        Controls.Add(btnReport);
    }
}