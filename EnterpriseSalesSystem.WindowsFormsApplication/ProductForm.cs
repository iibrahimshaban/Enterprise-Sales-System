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

public partial class ProductForm : Form
{
    private readonly ProductService _service = new();

    public ProductForm()
    {
        InitializeComponent();
        LoadGrid();
    }

    private void LoadGrid()
    {
        dgv_product.DataSource = _service.GetAll();
    }

    private void ClearInputs()
    {
        CodeTxt.Clear();
        ProductLineIDTxt.Clear();
        NameTxt.Clear();
        ScaleTxt.Clear();
        VendorTxt.Clear();
        PdtDescriptionTxt.Clear();
        QtyInStockTxt.Clear();
        BuyPriceTxt.Clear();
        MSRPTxt.Clear();
    }

    private Product? ReadInputs()
    {
        if (!int.TryParse(ProductLineIDTxt.Text, out int plId))
        { MessageBox.Show("ProductLineID must be a number."); return null; }

        if (!int.TryParse(ScaleTxt.Text, out int scale))
        { MessageBox.Show("Scale must be a number."); return null; }

        if (!int.TryParse(QtyInStockTxt.Text, out int qty))
        { MessageBox.Show("QtyInStock must be a number."); return null; }

        if (!decimal.TryParse(BuyPriceTxt.Text, out decimal buyPrice))
        { MessageBox.Show("BuyPrice must be a valid decimal."); return null; }

        return new Product
        {
            Code = CodeTxt.Text.Trim(),
            ProductLineID = plId,
            Name = NameTxt.Text.Trim(),
            Scale = scale,
            Vendor = VendorTxt.Text.Trim(),
            PdtDescription = PdtDescriptionTxt.Text.Trim(),
            QtyInStock = qty,
            BuyPrice = buyPrice,
            MSRP = MSRPTxt.Text.Trim()
        };
    }

    private void dgv_product_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgv_product.Rows[e.RowIndex];
        CodeTxt.Text = row.Cells["Code"].Value?.ToString();
        ProductLineIDTxt.Text = row.Cells["ProductLineID"].Value?.ToString();
        NameTxt.Text = row.Cells["Name"].Value?.ToString();
        ScaleTxt.Text = row.Cells["Scale"].Value?.ToString();
        VendorTxt.Text = row.Cells["Vendor"].Value?.ToString();
        PdtDescriptionTxt.Text = row.Cells["PdtDescription"].Value?.ToString();
        QtyInStockTxt.Text = row.Cells["QtyInStock"].Value?.ToString();
        BuyPriceTxt.Text = row.Cells["BuyPrice"].Value?.ToString();
        MSRPTxt.Text = row.Cells["MSRP"].Value?.ToString();
    }

    private void DeleteBtn_Click(object sender, EventArgs e)
    {
        try
        {
            string code = CodeTxt.Text.Trim();
            if (string.IsNullOrWhiteSpace(code)) { MessageBox.Show("Select a row first."); return; }
            var confirm = MessageBox.Show($"Delete Product '{code}'?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;
            _service.Delete(code);
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Delete Failed"); }
    }

    private void UpdateBtn_Click(object sender, EventArgs e)
    {
        try
        {
            var p = ReadInputs();
            if (p is null) return;
            if (string.IsNullOrWhiteSpace(p.Code)) { MessageBox.Show("Select a row first."); return; }
            _service.Update(p);
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Update Failed"); }
    }

    private void AddBtn_Click(object sender, EventArgs e)
    {
        try
        {
            var p = ReadInputs();
            if (p is null) return;
            _service.Add(p);
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Add Failed"); }
    }

    private void HomeBtn_Click(object sender, EventArgs e)
    {
        Application.OpenForms["HomeForm"]?.Show();
        this.Close();
    }
}
