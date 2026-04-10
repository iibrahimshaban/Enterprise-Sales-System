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

public partial class OrderForm : Form
{
    private readonly OrderService _service = new();

    public OrderForm()
    {
        InitializeComponent();
        LoadGrid();
    }

    // ── HELPERS ─────────────────────────────────────

    private void LoadGrid()
    {
        dgv_order.DataSource = _service.GetAll();
    }

    private Order BuildOrderFromInputs()
    {
        return new Order
        {
            ID = int.TryParse(IdTxt.Text.Trim(), out int id) ? id : 0,
            CustomerID = int.Parse(CustomerIdTxt.Text.Trim()),
            OrderDate = DateTime.Parse(OrderDateTxt.Text.Trim()),
            RequiredDate = DateTime.Parse(RequiredDateTxt.Text.Trim()),
            ShippedDate = string.IsNullOrWhiteSpace(ShippedDateTxt.Text)
                               ? null
                               : DateTime.Parse(ShippedDateTxt.Text.Trim()),
            Status = int.Parse(StatusTxt.Text.Trim()),
            Comments = CommentsTxt.Text.Trim(),
        };
    }

    private void FillInputsFromRow(Order order)
    {
        IdTxt.Text = order.ID.ToString();
        CustomerIdTxt.Text = order.CustomerID.ToString();
        OrderDateTxt.Text = order.OrderDate.ToString("yyyy-MM-dd");
        RequiredDateTxt.Text = order.RequiredDate.ToString("yyyy-MM-dd");
        ShippedDateTxt.Text = order.ShippedDate?.ToString("yyyy-MM-dd") ?? "";
        StatusTxt.Text = order.Status.ToString();
        CommentsTxt.Text = order.Comments ?? "";
    }

    private void ClearInputs()
    {
        foreach (Control c in Controls)
            if (c is TextBox tb) tb.Clear();
    }

    private bool ValidateInputs(bool requireId = false)
    {
        if (requireId && !int.TryParse(IdTxt.Text.Trim(), out _))
        {
            MessageBox.Show("Select a valid order first.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            IdTxt.Focus();
            return false;
        }

        if (!int.TryParse(CustomerIdTxt.Text.Trim(), out _))
        {
            MessageBox.Show("Customer ID must be a valid number.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            CustomerIdTxt.Focus();
            return false;
        }

        if (!DateTime.TryParse(OrderDateTxt.Text.Trim(), out _))
        {
            MessageBox.Show("Order Date must be a valid date (yyyy-MM-dd).", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            OrderDateTxt.Focus();
            return false;
        }

        if (!DateTime.TryParse(RequiredDateTxt.Text.Trim(), out _))
        {
            MessageBox.Show("Required Date must be a valid date (yyyy-MM-dd).", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            RequiredDateTxt.Focus();
            return false;
        }

        if (!string.IsNullOrWhiteSpace(ShippedDateTxt.Text) &&
            !DateTime.TryParse(ShippedDateTxt.Text.Trim(), out _))
        {
            MessageBox.Show("Shipped Date must be a valid date (yyyy-MM-dd) or empty.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ShippedDateTxt.Focus();
            return false;
        }

        if (!int.TryParse(StatusTxt.Text.Trim(), out int status) || status < 1 || status > 5)
        {
            MessageBox.Show("Status must be a number between 1 and 5.\n" +
                            "1=Pending, 2=Shipped, 3=Cancelled, 4=On Hold, 5=Disputed",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            StatusTxt.Focus();
            return false;
        }

        return true;
    }

    private void dgv_order_SelectionChanged(object sender, EventArgs e)
    {
        if (dgv_order.CurrentRow?.DataBoundItem is Order selected)
            FillInputsFromRow(selected);
    }

    private void DeleteBtn_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(IdTxt.Text.Trim(), out int id))
        {
            MessageBox.Show("Select a valid order first.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Delete order #{id}? Stock will be restored.", "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            _service.Delete(id);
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
        if (!ValidateInputs(requireId: true)) return;
        try
        {
            _service.UpdateHeader(BuildOrderFromInputs());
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
            var order = BuildOrderFromInputs();
            // Add with no items — items managed separately via OrderProduct form
            _service.Add(order, new List<OrderProduct>
            {
                // placeholder: open an OrderProductForm to add items after saving
            });
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Add Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HomeBtn_Click(object sender, EventArgs e)
    {
        Application.OpenForms["HomeForm"]?.Show();
        this.Close();
    }
}
