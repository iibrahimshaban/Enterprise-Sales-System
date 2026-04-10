namespace EnterpriseSalesSystem.WindowsFormsApplication;

partial class OrderForm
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
        dgv_order = new DataGridView();
        CommentsTxt = new TextBox();
        label9 = new Label();
        OrderDateTxt = new TextBox();
        label1 = new Label();
        StatusTxt = new TextBox();
        ShippedDateTxt = new TextBox();
        label8 = new Label();
        label5 = new Label();
        CustomerIdTxt = new TextBox();
        RequiredDateTxt = new TextBox();
        CustomerNameLbl = new Label();
        IdTxt = new TextBox();
        label6 = new Label();
        SalesRepEmployeeNum = new Label();
        HomeBtn = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv_order).BeginInit();
        SuspendLayout();
        // 
        // DeleteBtn
        // 
        DeleteBtn.Location = new Point(873, 317);
        DeleteBtn.Name = "DeleteBtn";
        DeleteBtn.Size = new Size(73, 29);
        DeleteBtn.TabIndex = 100;
        DeleteBtn.Text = "Delete";
        DeleteBtn.UseVisualStyleBackColor = true;
        // 
        // UpdateBtn
        // 
        UpdateBtn.Location = new Point(985, 317);
        UpdateBtn.Name = "UpdateBtn";
        UpdateBtn.Size = new Size(73, 29);
        UpdateBtn.TabIndex = 99;
        UpdateBtn.Text = "Update";
        UpdateBtn.UseVisualStyleBackColor = true;
        // 
        // AddBtn
        // 
        AddBtn.Location = new Point(1098, 317);
        AddBtn.Name = "AddBtn";
        AddBtn.Size = new Size(73, 29);
        AddBtn.TabIndex = 98;
        AddBtn.Text = "Add";
        AddBtn.UseVisualStyleBackColor = true;
        // 
        // dgv_order
        // 
        dgv_order.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv_order.Location = new Point(12, 353);
        dgv_order.Name = "dgv_order";
        dgv_order.RowHeadersWidth = 51;
        dgv_order.Size = new Size(1146, 378);
        dgv_order.TabIndex = 97;
        // 
        // CommentsTxt
        // 
        CommentsTxt.Location = new Point(951, 175);
        CommentsTxt.Name = "CommentsTxt";
        CommentsTxt.Size = new Size(201, 27);
        CommentsTxt.TabIndex = 96;
        // 
        // label9
        // 
        label9.AutoSize = true;
        label9.Location = new Point(860, 182);
        label9.Name = "label9";
        label9.Size = new Size(80, 20);
        label9.TabIndex = 85;
        label9.Text = "Comments";
        // 
        // OrderDateTxt
        // 
        OrderDateTxt.Location = new Point(138, 250);
        OrderDateTxt.Name = "OrderDateTxt";
        OrderDateTxt.Size = new Size(201, 27);
        OrderDateTxt.TabIndex = 95;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(47, 250);
        label1.Name = "label1";
        label1.Size = new Size(79, 20);
        label1.TabIndex = 87;
        label1.Text = "OrderDate";
        // 
        // StatusTxt
        // 
        StatusTxt.Location = new Point(949, 103);
        StatusTxt.Name = "StatusTxt";
        StatusTxt.Size = new Size(201, 27);
        StatusTxt.TabIndex = 93;
        // 
        // ShippedDateTxt
        // 
        ShippedDateTxt.Location = new Point(551, 182);
        ShippedDateTxt.Name = "ShippedDateTxt";
        ShippedDateTxt.Size = new Size(201, 27);
        ShippedDateTxt.TabIndex = 94;
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(860, 106);
        label8.Name = "label8";
        label8.Size = new Size(49, 20);
        label8.TabIndex = 89;
        label8.Text = "Status";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(440, 189);
        label5.Name = "label5";
        label5.Size = new Size(96, 20);
        label5.TabIndex = 86;
        label5.Text = "ShippedDate";
        // 
        // CustomerIdTxt
        // 
        CustomerIdTxt.Location = new Point(138, 179);
        CustomerIdTxt.Name = "CustomerIdTxt";
        CustomerIdTxt.Size = new Size(201, 27);
        CustomerIdTxt.TabIndex = 92;
        // 
        // RequiredDateTxt
        // 
        RequiredDateTxt.Location = new Point(551, 100);
        RequiredDateTxt.Name = "RequiredDateTxt";
        RequiredDateTxt.Size = new Size(201, 27);
        RequiredDateTxt.TabIndex = 91;
        // 
        // CustomerNameLbl
        // 
        CustomerNameLbl.AutoSize = true;
        CustomerNameLbl.Location = new Point(47, 185);
        CustomerNameLbl.Name = "CustomerNameLbl";
        CustomerNameLbl.Size = new Size(85, 20);
        CustomerNameLbl.TabIndex = 84;
        CustomerNameLbl.Text = "CustomerId";
        // 
        // IdTxt
        // 
        IdTxt.Location = new Point(138, 104);
        IdTxt.Name = "IdTxt";
        IdTxt.Size = new Size(201, 27);
        IdTxt.TabIndex = 90;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(429, 104);
        label6.Name = "label6";
        label6.Size = new Size(101, 20);
        label6.TabIndex = 88;
        label6.Text = "RequiredDate";
        // 
        // SalesRepEmployeeNum
        // 
        SalesRepEmployeeNum.AutoSize = true;
        SalesRepEmployeeNum.Location = new Point(47, 107);
        SalesRepEmployeeNum.Name = "SalesRepEmployeeNum";
        SalesRepEmployeeNum.Size = new Size(22, 20);
        SalesRepEmployeeNum.TabIndex = 83;
        SalesRepEmployeeNum.Text = "Id";
        // 
        // HomeBtn
        // 
        HomeBtn.BackColor = SystemColors.ActiveCaption;
        HomeBtn.Location = new Point(32, 12);
        HomeBtn.Name = "HomeBtn";
        HomeBtn.Size = new Size(94, 29);
        HomeBtn.TabIndex = 101;
        HomeBtn.Text = "Home";
        HomeBtn.UseVisualStyleBackColor = false;
        HomeBtn.Click += HomeBtn_Click;
        // 
        // OrderForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1194, 732);
        Controls.Add(HomeBtn);
        Controls.Add(DeleteBtn);
        Controls.Add(UpdateBtn);
        Controls.Add(AddBtn);
        Controls.Add(dgv_order);
        Controls.Add(CommentsTxt);
        Controls.Add(label9);
        Controls.Add(OrderDateTxt);
        Controls.Add(label1);
        Controls.Add(StatusTxt);
        Controls.Add(ShippedDateTxt);
        Controls.Add(label8);
        Controls.Add(label5);
        Controls.Add(CustomerIdTxt);
        Controls.Add(RequiredDateTxt);
        Controls.Add(CustomerNameLbl);
        Controls.Add(IdTxt);
        Controls.Add(label6);
        Controls.Add(SalesRepEmployeeNum);
        Name = "OrderForm";
        Text = "OrderForm";
        ((System.ComponentModel.ISupportInitialize)dgv_order).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button DeleteBtn;
    private Button UpdateBtn;
    private Button AddBtn;
    private DataGridView dgv_order;
    private TextBox CommentsTxt;
    private Label label9;
    private TextBox OrderDateTxt;
    private Label label1;
    private TextBox StatusTxt;
    private TextBox ShippedDateTxt;
    private Label label8;
    private Label label5;
    private TextBox CustomerIdTxt;
    private TextBox RequiredDateTxt;
    private Label CustomerNameLbl;
    private TextBox IdTxt;
    private Label label6;
    private Label SalesRepEmployeeNum;
    private Button HomeBtn;
}