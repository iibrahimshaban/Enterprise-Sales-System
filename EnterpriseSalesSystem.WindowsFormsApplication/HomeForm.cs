namespace EnterpriseSalesSystem.WindowsFormsApplication;

public partial class HomeForm : Form
{
    public HomeForm()
    {
        InitializeComponent();
    }

    private void CustomerBtn_Click(object sender, EventArgs e)
    {
        new CustomerForm().Show();
        this.Hide();
    }

    private void OrderBtn_Click(object sender, EventArgs e)
    {
        new OrderForm().Show();
        this.Hide();
    }

    private void ProductBtn_Click(object sender, EventArgs e)
    {
        new ProductForm().Show();
        this.Hide();
    }

    private void EmployeeBtn_Click(object sender, EventArgs e)
    {
        new EmployeeForm().Show();
        this.Hide();
    }

    private void PaymentBtn_Click(object sender, EventArgs e)
    {
        new PaymentForm().Show();
        this.Hide();
    }

    private void ProductLineBtn_Click(object sender, EventArgs e)
    {
        new ProductLineForm().Show();
        this.Hide();
    }
}
