using System.Windows.Forms;
using EmployeeApp.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApp.Forms;

public partial class ReportForm : Form
{
    private TabControl tabControl;
    private DataGridView dgvFullList;
    private DataGridView dgvCountByPosition;
    private DataGridView dgvAvgSalary;

    public ReportForm()
    {
        InitializeComponent();
        LoadReports();
    }

    private void InitializeComponent()
    {
        this.Text = "Отчёты";
        this.Size = new System.Drawing.Size(700, 500);
        this.StartPosition = FormStartPosition.CenterScreen;

        tabControl = new TabControl
        {
            Location = new System.Drawing.Point(10, 10),
            Size = new System.Drawing.Size(660, 440)
        };

        var tabFullList = new TabPage("Полный список");
        var tabCountByPosition = new TabPage("Количество по должностям");
        var tabAvgSalary = new TabPage("Средняя зарплата по должностям");

        dgvFullList = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgvCountByPosition = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        dgvAvgSalary = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        tabFullList.Controls.Add(dgvFullList);
        tabCountByPosition.Controls.Add(dgvCountByPosition);
        tabAvgSalary.Controls.Add(dgvAvgSalary);

        tabControl.TabPages.Add(tabFullList);
        tabControl.TabPages.Add(tabCountByPosition);
        tabControl.TabPages.Add(tabAvgSalary);

        Controls.Add(tabControl);
    }

    private void LoadReports()
    {
        using var ctx = new AppDbContext();

        // Раздел 1: Полный список записей основной таблицы с названием категории
        var report1 = ctx.Employees
            .Include(e => e.Position)
            .OrderBy(e => e.Name)
            .Select(e => new
            {
                e.Id,
                ФИО = e.Name,
                Должность = e.Position != null ? e.Position.Name : "",
                Зарплата = e.Salary
            })
            .ToList();

        dgvFullList.DataSource = null;
        dgvFullList.DataSource = report1;

        // Раздел 2: Количество записей по категориям
        var report2 = ctx.Employees
            .GroupBy(e => e.Position != null ? e.Position.Name : "Без должности")
            .Select(g => new
            {
                Должность = g.Key,
                Количество = g.Count()
            })
            .OrderBy(r => r.Должность)
            .ToList();

        dgvCountByPosition.DataSource = null;
        dgvCountByPosition.DataSource = report2;

        // Раздел 3: Среднее значение числового поля по категориям, сортировка по убыванию
        var report3 = ctx.Employees
            .Where(e => e.Position != null)
            .GroupBy(e => e.Position!.Name)
            .Select(g => new
            {
                Должность = g.Key,
                СредняяЗарплата = g.Average(e => e.Salary)
            })
            .OrderByDescending(r => r.СредняяЗарплата)
            .ToList();

        dgvAvgSalary.DataSource = null;
        dgvAvgSalary.DataSource = report3;
    }
}