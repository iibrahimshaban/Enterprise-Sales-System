namespace EnterpriseSalesSystem.WindowsFormsApplication;

partial class ProductForm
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
        dgv_product = new DataGridView();
        QtyInStockTxt = new TextBox();
        label9 = new Label();
        NameTxt = new TextBox();
        label1 = new Label();
        PdtDescriptionTxt = new TextBox();
        VendorTxt = new TextBox();
        label8 = new Label();
        label5 = new Label();
        ProductLineIDTxt = new TextBox();
        ScaleTxt = new TextBox();
        CustomerNameLbl = new Label();
        CodeTxt = new TextBox();
        label6 = new Label();
        SalesRepEmployeeNum = new Label();
        label2 = new Label();
        BuyPriceTxt = new TextBox();
        label3 = new Label();
        MSRPTxt = new TextBox();
        HomeBtn = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv_product).BeginInit();
        SuspendLayout();
        // 
        // DeleteBtn
        // 
        DeleteBtn.Location = new Point(900, 260);
        DeleteBtn.Name = "DeleteBtn";
        DeleteBtn.Size = new Size(73, 29);
        DeleteBtn.TabIndex = 118;
        DeleteBtn.Text = "Delete";
        DeleteBtn.UseVisualStyleBackColor = true;
        DeleteBtn.Click += DeleteBtn_Click;
        // 
        // UpdateBtn
        // 
        UpdateBtn.Location = new Point(1012, 260);
        UpdateBtn.Name = "UpdateBtn";
        UpdateBtn.Size = new Size(73, 29);
        UpdateBtn.TabIndex = 117;
        UpdateBtn.Text = "Update";
        UpdateBtn.UseVisualStyleBackColor = true;
        UpdateBtn.Click += UpdateBtn_Click;
        // 
        // AddBtn
        // 
        AddBtn.Location = new Point(1125, 260);
        AddBtn.Name = "AddBtn";
        AddBtn.Size = new Size(73, 29);
        AddBtn.TabIndex = 116;
        AddBtn.Text = "Add";
        AddBtn.UseVisualStyleBackColor = true;
        AddBtn.Click += AddBtn_Click;
        // 
        // dgv_product
        // 
        dgv_product.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv_product.Location = new Point(39, 296);
        dgv_product.Name = "dgv_product";
        dgv_product.RowHeadersWidth = 51;
        dgv_product.Size = new Size(1146, 378);
        dgv_product.TabIndex = 115;
        dgv_product.CellClick += dgv_product_CellClick;
        // 
        // QtyInStockTxt
        // 
        QtyInStockTxt.Location = new Point(943, 137);
        QtyInStockTxt.Name = "QtyInStockTxt";
        QtyInStockTxt.Size = new Size(201, 27);
        QtyInStockTxt.TabIndex = 114;
        // 
        // label9
        // 
        label9.AutoSize = true;
        label9.Location = new Point(852, 144);
        label9.Name = "label9";
        label9.Size = new Size(80, 20);
        label9.TabIndex = 103;
        label9.Text = "QtyInStock";
        // 
        // NameTxt
        // 
        NameTxt.Location = new Point(130, 212);
        NameTxt.Name = "NameTxt";
        NameTxt.Size = new Size(201, 27);
        NameTxt.TabIndex = 113;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(39, 212);
        label1.Name = "label1";
        label1.Size = new Size(49, 20);
        label1.TabIndex = 105;
        label1.Text = "Name";
        // 
        // PdtDescriptionTxt
        // 
        PdtDescriptionTxt.Location = new Point(941, 65);
        PdtDescriptionTxt.Name = "PdtDescriptionTxt";
        PdtDescriptionTxt.Size = new Size(201, 27);
        PdtDescriptionTxt.TabIndex = 111;
        // 
        // VendorTxt
        // 
        VendorTxt.Location = new Point(543, 144);
        VendorTxt.Name = "VendorTxt";
        VendorTxt.Size = new Size(201, 27);
        VendorTxt.TabIndex = 112;
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(817, 69);
        label8.Name = "label8";
        label8.Size = new Size(106, 20);
        label8.TabIndex = 107;
        label8.Text = "PdtDescription";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(432, 151);
        label5.Name = "label5";
        label5.Size = new Size(56, 20);
        label5.TabIndex = 104;
        label5.Text = "Vendor";
        // 
        // ProductLineIDTxt
        // 
        ProductLineIDTxt.Location = new Point(130, 141);
        ProductLineIDTxt.Name = "ProductLineIDTxt";
        ProductLineIDTxt.Size = new Size(201, 27);
        ProductLineIDTxt.TabIndex = 110;
        // 
        // ScaleTxt
        // 
        ScaleTxt.Location = new Point(543, 62);
        ScaleTxt.Name = "ScaleTxt";
        ScaleTxt.Size = new Size(201, 27);
        ScaleTxt.TabIndex = 109;
        // 
        // CustomerNameLbl
        // 
        CustomerNameLbl.AutoSize = true;
        CustomerNameLbl.Location = new Point(16, 144);
        CustomerNameLbl.Name = "CustomerNameLbl";
        CustomerNameLbl.Size = new Size(102, 20);
        CustomerNameLbl.TabIndex = 102;
        CustomerNameLbl.Text = "ProductLineID";
        // 
        // CodeTxt
        // 
        CodeTxt.Location = new Point(130, 66);
        CodeTxt.Name = "CodeTxt";
        CodeTxt.Size = new Size(201, 27);
        CodeTxt.TabIndex = 108;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(421, 66);
        label6.Name = "label6";
        label6.Size = new Size(44, 20);
        label6.TabIndex = 106;
        label6.Text = "Scale";
        // 
        // SalesRepEmployeeNum
        // 
        SalesRepEmployeeNum.AutoSize = true;
        SalesRepEmployeeNum.Location = new Point(39, 69);
        SalesRepEmployeeNum.Name = "SalesRepEmployeeNum";
        SalesRepEmployeeNum.Size = new Size(44, 20);
        SalesRepEmployeeNum.TabIndex = 101;
        SalesRepEmployeeNum.Text = "Code";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(432, 212);
        label2.Name = "label2";
        label2.Size = new Size(65, 20);
        label2.TabIndex = 104;
        label2.Text = "BuyPrice";
        // 
        // BuyPriceTxt
        // 
        BuyPriceTxt.Location = new Point(543, 205);
        BuyPriceTxt.Name = "BuyPriceTxt";
        BuyPriceTxt.Size = new Size(201, 27);
        BuyPriceTxt.TabIndex = 112;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(852, 205);
        label3.Name = "label3";
        label3.Size = new Size(47, 20);
        label3.TabIndex = 103;
        label3.Text = "MSRP";
        // 
        // MSRPTxt
        // 
        MSRPTxt.Location = new Point(943, 198);
        MSRPTxt.Name = "MSRPTxt";
        MSRPTxt.Size = new Size(201, 27);
        MSRPTxt.TabIndex = 114;
        // 
        // HomeBtn
        // 
        HomeBtn.BackColor = SystemColors.ActiveCaption;
        HomeBtn.Location = new Point(16, 12);
        HomeBtn.Name = "HomeBtn";
        HomeBtn.Size = new Size(94, 29);
        HomeBtn.TabIndex = 119;
        HomeBtn.Text = "Home";
        HomeBtn.UseVisualStyleBackColor = false;
        HomeBtn.Click += HomeBtn_Click;
        // 
        // ProductForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1238, 673);
        Controls.Add(HomeBtn);
        Controls.Add(DeleteBtn);
        Controls.Add(UpdateBtn);
        Controls.Add(AddBtn);
        Controls.Add(dgv_product);
        Controls.Add(MSRPTxt);
        Controls.Add(QtyInStockTxt);
        Controls.Add(label3);
        Controls.Add(label9);
        Controls.Add(NameTxt);
        Controls.Add(label1);
        Controls.Add(PdtDescriptionTxt);
        Controls.Add(BuyPriceTxt);
        Controls.Add(VendorTxt);
        Controls.Add(label2);
        Controls.Add(label8);
        Controls.Add(label5);
        Controls.Add(ProductLineIDTxt);
        Controls.Add(ScaleTxt);
        Controls.Add(CustomerNameLbl);
        Controls.Add(CodeTxt);
        Controls.Add(label6);
        Controls.Add(SalesRepEmployeeNum);
        Name = "ProductForm";
        Text = "ProductForm";
        ((System.ComponentModel.ISupportInitialize)dgv_product).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button DeleteBtn;
    private Button UpdateBtn;
    private Button AddBtn;
    private DataGridView dgv_product;
    private TextBox QtyInStockTxt;
    private Label label9;
    private TextBox NameTxt;
    private Label label1;
    private TextBox PdtDescriptionTxt;
    private TextBox VendorTxt;
    private Label label8;
    private Label label5;
    private TextBox ProductLineIDTxt;
    private TextBox ScaleTxt;
    private Label CustomerNameLbl;
    private TextBox CodeTxt;
    private Label label6;
    private Label SalesRepEmployeeNum;
    private Label label2;
    private TextBox BuyPriceTxt;
    private Label label3;
    private TextBox MSRPTxt;
    private Button HomeBtn;
}