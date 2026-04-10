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

public partial class PaymentForm : Form
{
    private readonly PaymentService _service = new();

    public PaymentForm()
    {
        InitializeComponent();
        LoadGrid();
    }

    // ── HELPERS ─────────────────────────────────────

    private void LoadGrid()
    {
        dgv_Payment.DataSource = _service.GetAll();
    }

    private Payment BuildFromInputs() => new Payment
    {
        CheckNum = CheckNumTxt.Text.Trim(),
        CustomerID = int.Parse(CustomerIdTxt.Text.Trim()),
        PaymentDate = DateTime.Parse(PaymentDateTxt.Text.Trim()),
        Amount = decimal.Parse(AmountTxt.Text.Trim()),
    };

    private void FillInputsFromRow(Payment p)
    {
        CheckNumTxt.Text = p.CheckNum;
        CustomerIdTxt.Text = p.CustomerID.ToString();
        PaymentDateTxt.Text = p.PaymentDate.ToString("yyyy-MM-dd");
        AmountTxt.Text = p.Amount.ToString();
    }

    private void ClearInputs()
    {
        foreach (Control c in Controls)
            if (c is TextBox tb) tb.Clear();
    }

    private bool ValidateInputs(bool requireCheckNum = true)
    {
        if (requireCheckNum && string.IsNullOrWhiteSpace(CheckNumTxt.Text))
        {
            MessageBox.Show(
                text: "Check number is required.",
                caption: "Validation",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Warning);
            CheckNumTxt.Focus();
            return false;
        }

        if (!int.TryParse(CustomerIdTxt.Text.Trim(), out _))
        {
            MessageBox.Show(
                text: "Customer ID must be a valid number.",
                caption: "Validation",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Warning);
            CustomerIdTxt.Focus();
            return false;
        }

        if (!DateTime.TryParse(PaymentDateTxt.Text.Trim(), out _))
        {
            MessageBox.Show(
                text: "Payment Date must be a valid date (yyyy-MM-dd).",
                caption: "Validation",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Warning);
            PaymentDateTxt.Focus();
            return false;
        }

        if (!decimal.TryParse(AmountTxt.Text.Trim(), out decimal amount) || amount <= 0)
        {
            MessageBox.Show(
                text: "Amount must be a positive number.",
                caption: "Validation",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Warning);
            AmountTxt.Focus();
            return false;
        }

        return true;
    }

    private void dgv_Payment_SelectionChanged(object sender, EventArgs e)
    {
        if (dgv_Payment.CurrentRow?.DataBoundItem is Payment selected)
            FillInputsFromRow(selected);
    }

    private void DeleteBtn_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CheckNumTxt.Text))
        {
            MessageBox.Show(
                text: "Select a valid payment first.",
                caption: "Validation",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            text: $"Delete payment '{CheckNumTxt.Text.Trim()}'?",
            caption: "Confirm Delete",
            buttons: MessageBoxButtons.YesNo,
            icon: MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            _service.Delete(CheckNumTxt.Text.Trim());
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                text: ex.Message,
                caption: "Delete Failed",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Error);
        }
    }

    private void UpdateBtn_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;
        try
        {
            _service.Update(BuildFromInputs());
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                text: ex.Message,
                caption: "Update Failed",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Error);
        }
    }

    private void AddBtn_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;
        try
        {
            _service.Add(BuildFromInputs());
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                text: ex.Message,
                caption: "Add Failed",
                buttons: MessageBoxButtons.OK,
                icon: MessageBoxIcon.Error);
        }
    }

    private void HomeBtn_Click(object sender, EventArgs e)
    {
        Application.OpenForms["HomeForm"]?.Show();
        this.Close();
    }
}
