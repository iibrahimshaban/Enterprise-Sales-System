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

public partial class OfficeForm : Form
{
    private readonly OfficeService _service = new();

    public OfficeForm()
    {
        InitializeComponent();
        LoadGrid();
    }

    // ── HELPERS ─────────────────────────────────────

    private void LoadGrid()
    {
        dgv_Office.DataSource = _service.GetAll();
    }

    private Office BuildOfficeFromInputs()
    {
        return new Office
        {
            Code = int.Parse(CodeTxt.Text.Trim()),
            City = CityTxt.Text.Trim(),
            Territory = TerritoryTxt.Text.Trim(),
            Phone = PhoneTxt.Text.Trim(),
            Address1 = Address1Txt.Text.Trim(),
            Address2 = Address2Txt.Text.Trim(),
            PostalCode = int.Parse(PostalCodeTxt.Text.Trim()),
            Country = CountryTxt.Text.Trim(),
        };
    }

    private void FillInputsFromRow(Office office)
    {
        CodeTxt.Text = office.Code.ToString();
        CityTxt.Text = office.City;
        TerritoryTxt.Text = office.Territory;
        PhoneTxt.Text = office.Phone;
        Address1Txt.Text = office.Address1;
        Address2Txt.Text = office.Address2 ?? "";
        PostalCodeTxt.Text = office.PostalCode.ToString();
        CountryTxt.Text = office.Country;
    }

    private void ClearInputs()
    {
        foreach (Control c in Controls)
            if (c is TextBox tb) tb.Clear();
    }

    private bool ValidateInputs(bool requireCode = true)
    {
        if (requireCode && !int.TryParse(CodeTxt.Text.Trim(), out _))
        {
            MessageBox.Show("Code must be a valid number.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            CodeTxt.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(CityTxt.Text))
        {
            MessageBox.Show("City is required.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            CityTxt.Focus();
            return false;
        }

        return true;
    }

    private void DeleteBtn_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(CodeTxt.Text.Trim(), out int code))
        {
            MessageBox.Show("Select a valid office first.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Delete office {code}?", "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            _service.Delete(code);
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Delete Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateBtn_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;
        try
        {
            _service.Update(BuildOfficeFromInputs());
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Update Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddBtn_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;
        try
        {
            _service.Add(BuildOfficeFromInputs());
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Add Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgv_Office_SelectionChanged(object sender, EventArgs e)
    {
        if (dgv_Office.CurrentRow?.DataBoundItem is Office selected)
            FillInputsFromRow(selected);
    }

    private void HomeBtn_Click(object sender, EventArgs e)
    {
        Application.OpenForms["HomeForm"]?.Show();
        this.Close();
    }
}
