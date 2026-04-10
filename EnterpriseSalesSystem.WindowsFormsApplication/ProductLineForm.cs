using EnterpriseSalesSystem.DataLayer.Models;
using EnterpriseSalesSystem.ServiceLayer.Services;

namespace EnterpriseSalesSystem.WindowsFormsApplication;

public partial class ProductLineForm : Form
{
    private readonly ProductLineService _service = new();

    public ProductLineForm()
    {
        InitializeComponent();
        LoadGrid();
    }

    private void LoadGrid()
    {
        var data = _service.GetAll();
        dgv_productLine.DataSource = data;
    }

    private void ClearInputs()
    {
        IdTxt.Clear();
        DescInTextTxt.Clear();
        DescInHTMLTxt.Clear();
    }

    private ProductLine ReadInputs() => new()
    {
        ID = int.TryParse(IdTxt.Text, out int id) ? id : 0,
        DescInText = DescInTextTxt.Text.Trim(),
        DescInHTML = DescInHTMLTxt.Text.Trim()
    };

    private void dgv_productLine_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgv_productLine.Rows[e.RowIndex];
        IdTxt.Text = row.Cells["ID"].Value?.ToString();
        DescInTextTxt.Text = row.Cells["DescInText"].Value?.ToString();
        DescInHTMLTxt.Text = row.Cells["DescInHTML"].Value?.ToString();
    }

    private void DeleteBtn_Click(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdTxt.Text, out int id)) { MessageBox.Show("Select a row first."); return; }
            var confirm = MessageBox.Show($"Delete Product Line {id}?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;
            _service.Delete(id);
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Delete Failed"); }
    }

    private void UpdateBtn_Click(object sender, EventArgs e)
    {
        try
        {
            var pl = ReadInputs();
            if (pl.ID == 0) { MessageBox.Show("Select a row first."); return; }
            _service.Update(pl);
            LoadGrid();
            ClearInputs();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Update Failed"); }
    }

    private void AddBtn_Click(object sender, EventArgs e)
    {
        try
        {
            var pl = ReadInputs();
            pl.ID = 0; // let DB generate it
            _service.Add(pl);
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
