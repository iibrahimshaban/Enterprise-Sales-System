namespace EnterpriseSalesSystem.WindowsFormsApplication;

partial class CustomerForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        SalesRepEmployeeNum = new Label();
        SalesRepTxt = new TextBox();
        CustomerNameLbl = new Label();
        NameTxt = new TextBox();
        PhoneTxt = new TextBox();
        label4 = new Label();
        Address2Txt = new TextBox();
        label5 = new Label();
        Address1Txt = new TextBox();
        label6 = new Label();
        label7 = new Label();
        CityTxt = new TextBox();
        label8 = new Label();
        PostalCodeTxt = new TextBox();
        label9 = new Label();
        CountryTxt = new TextBox();
        label1 = new Label();
        CreditLimitTxt = new TextBox();
        dgv_customer = new DataGridView();
        AddBtn = new Button();
        UpdateBtn = new Button();
        DeleteBtn = new Button();
        HomeBtn = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv_customer).BeginInit();
        SuspendLayout();
        // 
        // SalesRepEmployeeNum
        // 
        SalesRepEmployeeNum.AutoSize = true;
        SalesRepEmployeeNum.Location = new Point(9, 91);
        SalesRepEmployeeNum.Name = "SalesRepEmployeeNum";
        SalesRepEmployeeNum.Size = new Size(167, 20);
        SalesRepEmployeeNum.TabIndex = 1;
        SalesRepEmployeeNum.Text = "SalesRepEmployeeNum";
        // 
        // SalesRepTxt
        // 
        SalesRepTxt.Location = new Point(103, 114);
        SalesRepTxt.Name = "SalesRepTxt";
        SalesRepTxt.Size = new Size(222, 27);
        SalesRepTxt.TabIndex = 2;
        // 
        // CustomerNameLbl
        // 
        CustomerNameLbl.AutoSize = true;
        CustomerNameLbl.Location = new Point(12, 184);
        CustomerNameLbl.Name = "CustomerNameLbl";
        CustomerNameLbl.Size = new Size(49, 20);
        CustomerNameLbl.TabIndex = 1;
        CustomerNameLbl.Text = "Name";
        // 
        // NameTxt
        // 
        NameTxt.Location = new Point(103, 184);
        NameTxt.Name = "NameTxt";
        NameTxt.Size = new Size(222, 27);
        NameTxt.TabIndex = 2;
        // 
        // PhoneTxt
        // 
        PhoneTxt.Location = new Point(477, 95);
        PhoneTxt.Name = "PhoneTxt";
        PhoneTxt.Size = new Size(222, 27);
        PhoneTxt.TabIndex = 2;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(386, 260);
        label4.Name = "label4";
        label4.Size = new Size(70, 20);
        label4.TabIndex = 1;
        label4.Text = "Address2";
        // 
        // Address2Txt
        // 
        Address2Txt.Location = new Point(477, 253);
        Address2Txt.Name = "Address2Txt";
        Address2Txt.Size = new Size(222, 27);
        Address2Txt.TabIndex = 2;
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(386, 184);
        label5.Name = "label5";
        label5.Size = new Size(70, 20);
        label5.TabIndex = 1;
        label5.Text = "Address1";
        // 
        // Address1Txt
        // 
        Address1Txt.Location = new Point(477, 177);
        Address1Txt.Name = "Address1Txt";
        Address1Txt.Size = new Size(222, 27);
        Address1Txt.TabIndex = 2;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(386, 98);
        label6.Name = "label6";
        label6.Size = new Size(50, 20);
        label6.TabIndex = 1;
        label6.Text = "Phone";
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.Location = new Point(748, 94);
        label7.Name = "label7";
        label7.Size = new Size(34, 20);
        label7.TabIndex = 1;
        label7.Text = "City";
        // 
        // CityTxt
        // 
        CityTxt.Location = new Point(839, 91);
        CityTxt.Name = "CityTxt";
        CityTxt.Size = new Size(222, 27);
        CityTxt.TabIndex = 2;
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(748, 180);
        label8.Name = "label8";
        label8.Size = new Size(83, 20);
        label8.TabIndex = 1;
        label8.Text = "PostalCode";
        // 
        // PostalCodeTxt
        // 
        PostalCodeTxt.Location = new Point(839, 173);
        PostalCodeTxt.Name = "PostalCodeTxt";
        PostalCodeTxt.Size = new Size(222, 27);
        PostalCodeTxt.TabIndex = 2;
        // 
        // label9
        // 
        label9.AutoSize = true;
        label9.Location = new Point(748, 256);
        label9.Name = "label9";
        label9.Size = new Size(60, 20);
        label9.TabIndex = 1;
        label9.Text = "Country";
        // 
        // CountryTxt
        // 
        CountryTxt.Location = new Point(839, 249);
        CountryTxt.Name = "CountryTxt";
        CountryTxt.Size = new Size(222, 27);
        CountryTxt.TabIndex = 2;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(12, 260);
        label1.Name = "label1";
        label1.Size = new Size(82, 20);
        label1.TabIndex = 1;
        label1.Text = "CreditLimit";
        // 
        // CreditLimitTxt
        // 
        CreditLimitTxt.Location = new Point(103, 260);
        CreditLimitTxt.Name = "CreditLimitTxt";
        CreditLimitTxt.Size = new Size(222, 27);
        CreditLimitTxt.TabIndex = 2;
        // 
        // dgv_customer
        // 
        dgv_customer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv_customer.Location = new Point(25, 386);
        dgv_customer.Name = "dgv_customer";
        dgv_customer.RowHeadersWidth = 51;
        dgv_customer.Size = new Size(1058, 267);
        dgv_customer.TabIndex = 3;
        dgv_customer.SelectionChanged += gbv_customer_SelectionChanged;
        // 
        // AddBtn
        // 
        AddBtn.Location = new Point(973, 341);
        AddBtn.Name = "AddBtn";
        AddBtn.Size = new Size(94, 29);
        AddBtn.TabIndex = 4;
        AddBtn.Text = "Add";
        AddBtn.UseVisualStyleBackColor = true;
        AddBtn.Click += AddBtn_Click;
        // 
        // UpdateBtn
        // 
        UpdateBtn.Location = new Point(860, 341);
        UpdateBtn.Name = "UpdateBtn";
        UpdateBtn.Size = new Size(94, 29);
        UpdateBtn.TabIndex = 4;
        UpdateBtn.Text = "Update";
        UpdateBtn.UseVisualStyleBackColor = true;
        UpdateBtn.Click += UpdateBtn_Click;
        // 
        // DeleteBtn
        // 
        DeleteBtn.Location = new Point(748, 341);
        DeleteBtn.Name = "DeleteBtn";
        DeleteBtn.Size = new Size(94, 29);
        DeleteBtn.TabIndex = 4;
        DeleteBtn.Text = "Delete";
        DeleteBtn.UseVisualStyleBackColor = true;
        DeleteBtn.Click += DeleteBtn_Click;
        // 
        // HomeBtn
        // 
        HomeBtn.BackColor = SystemColors.ActiveCaption;
        HomeBtn.Location = new Point(12, 12);
        HomeBtn.Name = "HomeBtn";
        HomeBtn.Size = new Size(94, 29);
        HomeBtn.TabIndex = 5;
        HomeBtn.Text = "Home";
        HomeBtn.UseVisualStyleBackColor = false;
        HomeBtn.Click += HomeBtn_Click;
        // 
        // CustomerForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1098, 668);
        Controls.Add(HomeBtn);
        Controls.Add(DeleteBtn);
        Controls.Add(UpdateBtn);
        Controls.Add(AddBtn);
        Controls.Add(dgv_customer);
        Controls.Add(CountryTxt);
        Controls.Add(Address2Txt);
        Controls.Add(label9);
        Controls.Add(label4);
        Controls.Add(CreditLimitTxt);
        Controls.Add(label1);
        Controls.Add(PostalCodeTxt);
        Controls.Add(Address1Txt);
        Controls.Add(NameTxt);
        Controls.Add(label8);
        Controls.Add(label5);
        Controls.Add(CityTxt);
        Controls.Add(PhoneTxt);
        Controls.Add(CustomerNameLbl);
        Controls.Add(label7);
        Controls.Add(SalesRepTxt);
        Controls.Add(label6);
        Controls.Add(SalesRepEmployeeNum);
        Name = "CustomerForm";
        Text = "CustomerForm";
        ((System.ComponentModel.ISupportInitialize)dgv_customer).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
    private Label SalesRepEmployeeNum;
    private TextBox SalesRepTxt;
    private Label CustomerNameLbl;
    private TextBox NameTxt;
    private TextBox PhoneTxt;
    private Label label4;
    private TextBox Address2Txt;
    private Label label5;
    private TextBox Address1Txt;
    private Label label6;
    private Label label7;
    private TextBox CityTxt;
    private Label label8;
    private TextBox PostalCodeTxt;
    private Label label9;
    private TextBox CountryTxt;
    private Label label1;
    private TextBox CreditLimitTxt;
    private DataGridView dgv_customer;
    private Button AddBtn;
    private Button UpdateBtn;
    private Button DeleteBtn;
    private Button HomeBtn;
}