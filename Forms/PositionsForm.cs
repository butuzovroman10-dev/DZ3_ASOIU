using System.Windows.Forms;
using EmployeeApp.Data;
using EmployeeApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApp.Forms;

public partial class PositionsForm : Form
{
    private DataGridView dgvPositions;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnRefresh;
    private AppDbContext? context;

    public PositionsForm()
    {
        InitializeComponent();
        LoadPositions();
    }

    private void InitializeComponent()
    {
        this.Text = "Справочник должностей";
        this.Size = new System.Drawing.Size(500, 450);
        this.StartPosition = FormStartPosition.CenterScreen;

        dgvPositions = new DataGridView
        {
            Location = new System.Drawing.Point(20, 20),
            Size = new System.Drawing.Size(440, 300),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        btnAdd = new Button { Text = "Добавить", Location = new System.Drawing.Point(20, 340), Size = new System.Drawing.Size(100, 35) };
        btnEdit = new Button { Text = "Редактировать", Location = new System.Drawing.Point(130, 340), Size = new System.Drawing.Size(100, 35) };
        btnDelete = new Button { Text = "Удалить", Location = new System.Drawing.Point(240, 340), Size = new System.Drawing.Size(100, 35) };
        btnRefresh = new Button { Text = "Обновить", Location = new System.Drawing.Point(350, 340), Size = new System.Drawing.Size(100, 35) };

        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;
        btnRefresh.Click += (s, e) => LoadPositions();

        Controls.Add(dgvPositions);
        Controls.Add(btnAdd);
        Controls.Add(btnEdit);
        Controls.Add(btnDelete);
        Controls.Add(btnRefresh);
    }

    private void LoadPositions()
    {
        using var ctx = new AppDbContext();
        var positions = ctx.Positions.OrderBy(p => p.Name).ToList();
        dgvPositions.DataSource = null;
        dgvPositions.DataSource = positions;
        if (dgvPositions.Columns["Employees"] != null)
            dgvPositions.Columns["Employees"].Visible = false;
        if (dgvPositions.Columns["Id"] != null)
            dgvPositions.Columns["Id"].HeaderText = "ID";
        if (dgvPositions.Columns["Name"] != null)
            dgvPositions.Columns["Name"].HeaderText = "Название должности";
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var ctx = new AppDbContext();
        var inputForm = new Form
        {
            Text = "Добавление должности",
            Size = new System.Drawing.Size(300, 150),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lbl = new Label { Text = "Название должности:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
        var txt = new TextBox { Location = new System.Drawing.Point(20, 45), Size = new System.Drawing.Size(240, 20) };
        var btnOk = new Button { Text = "OK", Location = new System.Drawing.Point(100, 80), Size = new System.Drawing.Size(75, 30), DialogResult = DialogResult.OK };

        inputForm.Controls.Add(lbl);
        inputForm.Controls.Add(txt);
        inputForm.Controls.Add(btnOk);

        if (inputForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txt.Text))
        {
            ctx.Positions.Add(new Position { Name = txt.Text.Trim() });
            ctx.SaveChanges();
            LoadPositions();
        }
        else if (string.IsNullOrWhiteSpace(txt.Text))
        {
            MessageBox.Show("Название должности не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (dgvPositions.CurrentRow == null)
        {
            MessageBox.Show("Выберите запись для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var id = (int)dgvPositions.CurrentRow.Cells["Id"].Value;
        using var ctx = new AppDbContext();
        var position = ctx.Positions.Find(id);
        if (position == null) return;

        var inputForm = new Form
        {
            Text = "Редактирование должности",
            Size = new System.Drawing.Size(300, 150),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lbl = new Label { Text = "Название должности:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
        var txt = new TextBox { Text = position.Name, Location = new System.Drawing.Point(20, 45), Size = new System.Drawing.Size(240, 20) };
        var btnOk = new Button { Text = "OK", Location = new System.Drawing.Point(100, 80), Size = new System.Drawing.Size(75, 30), DialogResult = DialogResult.OK };

        inputForm.Controls.Add(lbl);
        inputForm.Controls.Add(txt);
        inputForm.Controls.Add(btnOk);

        if (inputForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(txt.Text))
        {
            position.Name = txt.Text.Trim();
            ctx.SaveChanges();
            LoadPositions();
        }
        else if (string.IsNullOrWhiteSpace(txt.Text))
        {
            MessageBox.Show("Название должности не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvPositions.CurrentRow == null)
        {
            MessageBox.Show("Выберите запись для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var id = (int)dgvPositions.CurrentRow.Cells["Id"].Value;
        var name = dgvPositions.CurrentRow.Cells["Name"].Value.ToString();

        using var ctx = new AppDbContext();
        var hasRelated = ctx.Employees.Any(emp => emp.PositionId == id);
        if (hasRelated)
        {
            MessageBox.Show($"Невозможно удалить должность \"{name}\", так как с ней связаны работники!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Удалить должность \"{name}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            var position = ctx.Positions.Find(id);
            if (position != null)
            {
                ctx.Positions.Remove(position);
                ctx.SaveChanges();
                LoadPositions();
            }
        }
    }
}