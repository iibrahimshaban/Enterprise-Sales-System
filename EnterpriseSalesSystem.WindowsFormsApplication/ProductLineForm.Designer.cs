namespace EnterpriseSalesSystem.WindowsFormsApplication;

partial class ProductLineForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        DeleteBtn = new Button();
        UpdateBtn = new Button();
        AddBtn = new Button();
        dgv_productLine = new DataGridView();
        DescInHTMLTxt = new TextBox();
        label1 = new Label();
        DescInTextTxt = new TextBox();
        CustomerNameLbl = new Label();
        IdTxt = new TextBox();
        SalesRepEmployeeNum = new Label();
        HomeBtn = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv_productLine).BeginInit();
        SuspendLayout();
        // 
        // DeleteBtn
        // 
        DeleteBtn.Location = new Point(247, 244);
        DeleteBtn.Name = "DeleteBtn";
        DeleteBtn.Size = new Size(88, 29);
        DeleteBtn.TabIndex = 56;
        DeleteBtn.Text = "Delete";
        DeleteBtn.UseVisualStyleBackColor = true;
        DeleteBtn.Click += DeleteBtn_Click;
        // 
        // UpdateBtn
        // 
        UpdateBtn.Location = new Point(359, 244);
        UpdateBtn.Name = "UpdateBtn";
        UpdateBtn.Size = new Size(88, 29);
        UpdateBtn.TabIndex = 55;
        UpdateBtn.Text = "Update";
        UpdateBtn.UseVisualStyleBackColor = true;
        UpdateBtn.Click += UpdateBtn_Click;
        // 
        // AddBtn
        // 
        AddBtn.Location = new Point(472, 244);
        AddBtn.Name = "AddBtn";
        AddBtn.Size = new Size(88, 29);
        AddBtn.TabIndex = 54;
        AddBtn.Text = "Add";
        AddBtn.UseVisualStyleBackColor = true;
        AddBtn.Click += AddBtn_Click;
        // 
        // dgv_productLine
        // 
        dgv_productLine.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv_productLine.Location = new Point(72, 290);
        dgv_productLine.Name = "dgv_productLine";
        dgv_productLine.RowHeadersWidth = 51;
        dgv_productLine.Size = new Size(486, 378);
        dgv_productLine.TabIndex = 53;
        dgv_productLine.CellClick += dgv_productLine_CellClick;
        // 
        // DescInHTMLTxt
        // 
        DescInHTMLTxt.Location = new Point(161, 165);
        DescInHTMLTxt.Name = "DescInHTMLTxt";
        DescInHTMLTxt.Size = new Size(201, 27);
        DescInHTMLTxt.TabIndex = 52;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(58, 172);
        label1.Name = "label1";
        label1.Size = new Size(92, 20);
        label1.TabIndex = 49;
        label1.Text = "DescInHTML";
        // 
        // DescInTextTxt
        // 
        DescInTextTxt.Location = new Point(161, 88);
        DescInTextTxt.Name = "DescInTextTxt";
        DescInTextTxt.Size = new Size(201, 27);
        DescInTextTxt.TabIndex = 51;
        // 
        // CustomerNameLbl
        // 
        CustomerNameLbl.AutoSize = true;
        CustomerNameLbl.Location = new Point(58, 95);
        CustomerNameLbl.Name = "CustomerNameLbl";
        CustomerNameLbl.Size = new Size(80, 20);
        CustomerNameLbl.TabIndex = 48;
        CustomerNameLbl.Text = "DescInText";
        // 
        // IdTxt
        // 
        IdTxt.Location = new Point(163, 14);
        IdTxt.Name = "IdTxt";
        IdTxt.Size = new Size(201, 27);
        IdTxt.TabIndex = 50;
        // 
        // SalesRepEmployeeNum
        // 
        SalesRepEmployeeNum.AutoSize = true;
        SalesRepEmployeeNum.Location = new Point(58, 17);
        SalesRepEmployeeNum.Name = "SalesRepEmployeeNum";
        SalesRepEmployeeNum.Size = new Size(22, 20);
        SalesRepEmployeeNum.TabIndex = 47;
        SalesRepEmployeeNum.Text = "Id";
        // 
        // HomeBtn
        // 
        HomeBtn.BackColor = SystemColors.ActiveCaption;
        HomeBtn.Location = new Point(486, 8);
        HomeBtn.Name = "HomeBtn";
        HomeBtn.Size = new Size(94, 29);
        HomeBtn.TabIndex = 57;
        HomeBtn.Text = "Home";
        HomeBtn.UseVisualStyleBackColor = false;
        HomeBtn.Click += HomeBtn_Click;
        // 
        // ProductLineForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(592, 696);
        Controls.Add(HomeBtn);
        Controls.Add(DeleteBtn);
        Controls.Add(UpdateBtn);
        Controls.Add(AddBtn);
        Controls.Add(dgv_productLine);
        Controls.Add(DescInHTMLTxt);
        Controls.Add(label1);
        Controls.Add(DescInTextTxt);
        Controls.Add(CustomerNameLbl);
        Controls.Add(IdTxt);
        Controls.Add(SalesRepEmployeeNum);
        Name = "ProductLineForm";
        Text = "ProductLineForm";
        ((System.ComponentModel.ISupportInitialize)dgv_productLine).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button DeleteBtn;
    private Button UpdateBtn;
    private Button AddBtn;
    private DataGridView dgv_productLine;
    private TextBox DescInHTMLTxt;
    private Label label1;
    private TextBox DescInTextTxt;
    private Label CustomerNameLbl;
    private TextBox IdTxt;
    private Label SalesRepEmployeeNum;
    private Button HomeBtn;
}