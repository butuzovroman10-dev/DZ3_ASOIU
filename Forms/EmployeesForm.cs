using System.Windows.Forms;
using EmployeeApp.Data;
using EmployeeApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApp.Forms;

public partial class EmployeesForm : Form
{
    private DataGridView dgvEmployees;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnRefresh;

    public EmployeesForm()
    {
        InitializeComponent();
        LoadEmployees();
    }

    private void InitializeComponent()
    {
        this.Text = "Список работников";
        this.Size = new System.Drawing.Size(650, 500);
        this.StartPosition = FormStartPosition.CenterScreen;

        dgvEmployees = new DataGridView
        {
            Location = new System.Drawing.Point(20, 20),
            Size = new System.Drawing.Size(590, 350),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        btnAdd = new Button { Text = "Добавить", Location = new System.Drawing.Point(20, 390), Size = new System.Drawing.Size(100, 35) };
        btnEdit = new Button { Text = "Редактировать", Location = new System.Drawing.Point(130, 390), Size = new System.Drawing.Size(100, 35) };
        btnDelete = new Button { Text = "Удалить", Location = new System.Drawing.Point(240, 390), Size = new System.Drawing.Size(100, 35) };
        btnRefresh = new Button { Text = "Обновить", Location = new System.Drawing.Point(350, 390), Size = new System.Drawing.Size(100, 35) };

        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnRefresh.Click += (s, e) => LoadEmployees();

        Controls.Add(dgvEmployees);
        Controls.Add(btnAdd);
        Controls.Add(btnEdit);
        Controls.Add(btnDelete);
        Controls.Add(btnRefresh);
    }

    private void LoadEmployees()
    {
        using var ctx = new AppDbContext();
        var employees = ctx.Employees
            .Include(e => e.Position)
            .OrderBy(e => e.Name)
            .Select(e => new
            {
                e.Id,
                e.Name,
                Должность = e.Position != null ? e.Position.Name : "",
                e.Salary
            })
            .ToList();

        dgvEmployees.DataSource = null;
        dgvEmployees.DataSource = employees;
        if (dgvEmployees.Columns["Id"] != null)
            dgvEmployees.Columns["Id"].HeaderText = "ID";
        if (dgvEmployees.Columns["Name"] != null)
            dgvEmployees.Columns["Name"].HeaderText = "ФИО";
        if (dgvEmployees.Columns["Salary"] != null)
            dgvEmployees.Columns["Salary"].HeaderText = "Зарплата (тыс. руб.)";
    }

    private ComboBox CreatePositionComboBox(AppDbContext ctx, int? selectedId = null)
    {
        var positions = ctx.Positions.OrderBy(p => p.Name).ToList();
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = positions,
            DisplayMember = "Name",
            ValueMember = "Id"
        };
        if (selectedId.HasValue)
            combo.SelectedValue = selectedId.Value;
        return combo;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var ctx = new AppDbContext();
        var inputForm = new Form
        {
            Text = "Добавление работника",
            Size = new System.Drawing.Size(350, 250),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lblName = new Label { Text = "ФИО:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
        var txtName = new TextBox { Location = new System.Drawing.Point(20, 45), Size = new System.Drawing.Size(290, 20) };

        var lblPosition = new Label { Text = "Должность:", Location = new System.Drawing.Point(20, 75), AutoSize = true };
        var cmbPosition = CreatePositionComboBox(ctx);

        var lblSalary = new Label { Text = "Зарплата (тыс. руб.):", Location = new System.Drawing.Point(20, 130), AutoSize = true };
        var txtSalary = new TextBox { Location = new System.Drawing.Point(20, 155), Size = new System.Drawing.Size(290, 20) };

        var btnOk = new Button { Text = "OK", Location = new System.Drawing.Point(120, 190), Size = new System.Drawing.Size(75, 30), DialogResult = DialogResult.OK };

        inputForm.Controls.Add(lblName);
        inputForm.Controls.Add(txtName);
        inputForm.Controls.Add(lblPosition);
        inputForm.Controls.Add(cmbPosition);
        inputForm.Controls.Add(lblSalary);
        inputForm.Controls.Add(txtSalary);
        inputForm.Controls.Add(btnOk);

        cmbPosition.Location = new System.Drawing.Point(20, 100);
        cmbPosition.Size = new System.Drawing.Size(290, 25);

        if (inputForm.ShowDialog() == DialogResult.OK)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("ФИО не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary < 0)
            {
                MessageBox.Show("Зарплата должна быть неотрицательным числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ctx.Employees.Add(new Employee
            {
                Name = txtName.Text.Trim(),
                PositionId = (int)cmbPosition.SelectedValue,
                Salary = salary
            });
            ctx.SaveChanges();
            LoadEmployees();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgvEmployees.CurrentRow == null)
        {
            MessageBox.Show("Выберите запись для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var id = (int)dgvEmployees.CurrentRow.Cells["Id"].Value;
        using var ctx = new AppDbContext();
        var employee = ctx.Employees.Find(id);
        if (employee == null) return;

        var inputForm = new Form
        {
            Text = "Редактирование работника",
            Size = new System.Drawing.Size(350, 250),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lblName = new Label { Text = "ФИО:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
        var txtName = new TextBox { Text = employee.Name, Location = new System.Drawing.Point(20, 45), Size = new System.Drawing.Size(290, 20) };

        var lblPosition = new Label { Text = "Должность:", Location = new System.Drawing.Point(20, 75), AutoSize = true };
        var cmbPosition = CreatePositionComboBox(ctx, employee.PositionId);

        var lblSalary = new Label { Text = "Зарплата (тыс. руб.):", Location = new System.Drawing.Point(20, 130), AutoSize = true };
        var txtSalary = new TextBox { Text = employee.Salary.ToString(), Location = new System.Drawing.Point(20, 155), Size = new System.Drawing.Size(290, 20) };

        var btnOk = new Button { Text = "OK", Location = new System.Drawing.Point(120, 190), Size = new System.Drawing.Size(75, 30), DialogResult = DialogResult.OK };

        inputForm.Controls.Add(lblName);
        inputForm.Controls.Add(txtName);
        inputForm.Controls.Add(lblPosition);
        inputForm.Controls.Add(cmbPosition);
        inputForm.Controls.Add(lblSalary);
        inputForm.Controls.Add(txtSalary);
        inputForm.Controls.Add(btnOk);

        cmbPosition.Location = new System.Drawing.Point(20, 100);
        cmbPosition.Size = new System.Drawing.Size(290, 25);

        if (inputForm.ShowDialog() == DialogResult.OK)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("ФИО не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSalary.Text, out decimal salary) || salary < 0)
            {
                MessageBox.Show("Зарплата должна быть неотрицательным числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            employee.Name = txtName.Text.Trim();
            employee.PositionId = (int)cmbPosition.SelectedValue;
            employee.Salary = salary;
            ctx.SaveChanges();
            LoadEmployees();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvEmployees.CurrentRow == null)
        {
            MessageBox.Show("Выберите запись для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var id = (int)dgvEmployees.CurrentRow.Cells["Id"].Value;
        var name = dgvEmployees.CurrentRow.Cells["Name"].Value.ToString();

        if (MessageBox.Show($"Удалить работника \"{name}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            using var ctx = new AppDbContext();
            var employee = ctx.Employees.Find(id);
            if (employee != null)
            {
                ctx.Employees.Remove(employee);
                ctx.SaveChanges();
                LoadEmployees();
            }
        }
    }
}