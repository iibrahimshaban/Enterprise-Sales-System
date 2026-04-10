using EnterpriseSalesSystem.DataLayer.Models;
using EnterpriseSalesSystem.ServiceLayer.Services;

namespace EnterpriseSalesSystem.WindowsFormsApplication;

public partial class CustomerForm : Form
{
    private readonly CustomerService _customerService = new();
    private List<Customer> _customers = new();
    private Customer? _selected;

    public CustomerForm()
    {
        InitializeComponent();
        LoadGrid();
    }

    // ── LOAD ────────────────────────────────────────
    private void LoadGrid()
    {
        _customers = _customerService.GetAll();
        dgv_customer.DataSource = null;
        dgv_customer.DataSource = _customers;
        ClearInputs();
        _selected = null;
    }

    private void PopulateInputs(Customer c)
    {
        SalesRepTxt.Text = c.SalesRepEmployeeNum?.ToString() ?? "";
        NameTxt.Text = c.Name ?? "";
        CreditLimitTxt.Text = c.CreditLimit.ToString();
        PhoneTxt.Text = c.Phone ?? "";
        Address1Txt.Text = c.Address1 ?? "";
        Address2Txt.Text = c.Address2 ?? "";
        CityTxt.Text = c.City ?? "";
        PostalCodeTxt.Text = c.PostalCode.ToString();
        CountryTxt.Text = c.Country ?? "";
    }

    private void ClearInputs()
    {
        foreach (Control ctrl in Controls)
            if (ctrl is TextBox tb) tb.Clear();
    }

    private Customer BuildFromInputs()
    {
        return new Customer
        {
            ID = _selected?.ID ?? 0,
            SalesRepEmployeeNum = int.TryParse(SalesRepTxt.Text, out int rep) ? rep : null,
            Name = NameTxt.Text.Trim(),
            Phone = PhoneTxt.Text.Trim(),
            Address1 = Address1Txt.Text.Trim(),
            Address2 = Address2Txt.Text.Trim(),
            City = CityTxt.Text.Trim(),
            PostalCode = int.Parse(PostalCodeTxt.Text.Trim()),
            Country = CountryTxt.Text.Trim(),
            CreditLimit = decimal.TryParse(CreditLimitTxt.Text, out decimal cl) ? cl : 0,
        };
    }

    private void gbv_customer_SelectionChanged(object sender, EventArgs e)
    {
        if (dgv_customer.CurrentRow?.DataBoundItem is Customer c)
        {
            _selected = c;
            PopulateInputs(c);
        }
    }

    private void DeleteBtn_Click(object sender, EventArgs e)
    {
        if (_selected is null) { MessageBox.Show("Select a customer first."); return; }

        var confirm = MessageBox.Show(
            $"Delete customer '{_selected.Name}'?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        try
        {
            _customerService.Delete(_selected.ID);
            LoadGrid();
            MessageBox.Show("Customer deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateBtn_Click(object sender, EventArgs e)
    {
        if (_selected is null) { MessageBox.Show("Select a customer first."); return; }
        try
        {
            _customerService.Update(BuildFromInputs());
            LoadGrid();
            MessageBox.Show("Customer updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddBtn_Click(object sender, EventArgs e)
    {
        try
        {
            _customerService.Add(BuildFromInputs());
            LoadGrid();
            MessageBox.Show("Customer added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HomeBtn_Click(object sender, EventArgs e)
    {
        Application.OpenForms["HomeForm"]?.Show();
        this.Close();
    }
}
