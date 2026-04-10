using EnterpriseSalesSystem.DataLayer.Models;
using EnterpriseSalesSystem.ServiceLayer.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EnterpriseSalesSystem.WindowsFormsApplication;

public partial class EmployeeForm : Form
{

    private readonly EmployeeService _employeeService = new();
    private List<Employee> _employees = new();
    private Employee? _selected;

    public EmployeeForm()
    {
        InitializeComponent();
        IdTxt.ReadOnly = true;
        LoadGrid();
    }

    // ── LOAD ────────────────────────────────────────
    private void LoadGrid()
    {
        _employees = _employeeService.GetAll();
        dgv_Employee.DataSource = null;
        dgv_Employee.DataSource = _employees;
        ClearInputs();
        _selected = null;
        LoadManagerCombo();
    }

    private void LoadManagerCombo(int? excludeId = null)
    {
        var managers = _employeeService.GetAllForComboBox(excludeId);
        ReportToCmb.DataSource = null;
        ReportToCmb.DataSource = managers;
        ReportToCmb.DisplayMember = "LastName";   // or "FullName" if you have that property
        ReportToCmb.ValueMember = "ID";
        ReportToCmb.SelectedIndex = -1;
    }

    private void PopulateInputs(Employee e)
    {
        IdTxt.Text = e.ID.ToString();
        OfficeCodeTxt.Text = e.OfficeCode.ToString() ?? "";
        JobTitleTxt.Text = e.JobTitle ?? "";
        FirstNameTxt.Text = e.FirstName ?? "";
        LastNameTxt.Text = e.LastName ?? "";
        ExtensionTxt.Text = e.Extension ?? "";
        EmailTxt.Text = e.Email ?? "";

        // Reload combo excluding self, then select their current manager
        LoadManagerCombo(e.ID);
        ReportToCmb.SelectedValue = e.ReportsTo ?? (object)DBNull.Value;
    }

    private void ClearInputs()
    {
        IdTxt.Clear(); OfficeCodeTxt.Clear(); JobTitleTxt.Clear();
        FirstNameTxt.Clear(); LastNameTxt.Clear();
        ExtensionTxt.Clear(); EmailTxt.Clear();
        ReportToCmb.SelectedIndex = -1;
    }

    private Employee BuildFromInputs()
    {
        return new Employee
        {
            ID = _selected?.ID ?? 0,
            FirstName = FirstNameTxt.Text.Trim(),
            LastName = LastNameTxt.Text.Trim(),
            Email = EmailTxt.Text.Trim(),
            Extension = ExtensionTxt.Text.Trim(),
            OfficeCode = int.TryParse(OfficeCodeTxt.Text.Trim(), out int officeCode) ? officeCode : 0,
            JobTitle = JobTitleTxt.Text.Trim(),
            ReportsTo = ReportToCmb.SelectedValue is int id ? id : null,
        };
    }

    private void dgv_Employee_SelectionChanged(object sender, EventArgs e)
    {
        if (dgv_Employee.CurrentRow?.DataBoundItem is Employee emp)
        {
            _selected = emp;
            PopulateInputs(emp);
        }
    }

    private void DeleteBtn_Click(object sender, EventArgs e)
    {
        if (_selected is null) { MessageBox.Show("Select an employee first."); return; }

        var confirm = MessageBox.Show(
            $"Delete '{_selected.FirstName} {_selected.LastName}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        try
        {
            _employeeService.Delete(_selected.ID);
            LoadGrid();
            MessageBox.Show("Employee deleted.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateBtn_Click(object sender, EventArgs e)
    {
        if (_selected is null) { MessageBox.Show("Select an employee first."); return; }
        try
        {
            _employeeService.Update(BuildFromInputs());
            LoadGrid();
            MessageBox.Show("Employee updated.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddBtn_Click(object sender, EventArgs e)
    {
        try
        {
            _employeeService.Add(BuildFromInputs());
            LoadGrid();
            MessageBox.Show("Employee added.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HomeBtn_Click(object sender, EventArgs e)
    {
        Application.OpenForms["HomeForm"]?.Show();
        this.Close();
    }
}
