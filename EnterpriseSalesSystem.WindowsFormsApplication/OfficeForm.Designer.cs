namespace EnterpriseSalesSystem.WindowsFormsApplication;

partial class OfficeForm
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
        dgv_Office = new DataGridView();
        CountryTxt = new TextBox();
        Address2Txt = new TextBox();
        label9 = new Label();
        label4 = new Label();
        TerritoryTxt = new TextBox();
        label1 = new Label();
        PostalCodeTxt = new TextBox();
        Address1Txt = new TextBox();
        label8 = new Label();
        label5 = new Label();
        CityTxt = new TextBox();
        PhoneTxt = new TextBox();
        CustomerNameLbl = new Label();
        CodeTxt = new TextBox();
        label6 = new Label();
        SalesRepEmployeeNum = new Label();
        HomeBtn = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv_Office).BeginInit();
        SuspendLayout();
        // 
        // DeleteBtn
        // 
        DeleteBtn.Location = new Point(763, 324);
        DeleteBtn.Name = "DeleteBtn";
        DeleteBtn.Size = new Size(73, 29);
        DeleteBtn.TabIndex = 26;
        DeleteBtn.Text = "Delete";
        DeleteBtn.UseVisualStyleBackColor = true;
        DeleteBtn.Click += DeleteBtn_Click;
        // 
        // UpdateBtn
        // 
        UpdateBtn.Location = new Point(875, 324);
        UpdateBtn.Name = "UpdateBtn";
        UpdateBtn.Size = new Size(73, 29);
        UpdateBtn.TabIndex = 25;
        UpdateBtn.Text = "Update";
        UpdateBtn.UseVisualStyleBackColor = true;
        UpdateBtn.Click += UpdateBtn_Click;
        // 
        // AddBtn
        // 
        AddBtn.Location = new Point(988, 324);
        AddBtn.Name = "AddBtn";
        AddBtn.Size = new Size(73, 29);
        AddBtn.TabIndex = 24;
        AddBtn.Text = "Add";
        AddBtn.UseVisualStyleBackColor = true;
        AddBtn.Click += AddBtn_Click;
        // 
        // dgv_Office
        // 
        dgv_Office.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv_Office.Location = new Point(40, 369);
        dgv_Office.Name = "dgv_Office";
        dgv_Office.RowHeadersWidth = 51;
        dgv_Office.Size = new Size(1037, 338);
        dgv_Office.TabIndex = 23;
        dgv_Office.SelectionChanged += dgv_Office_SelectionChanged;
        // 
        // CountryTxt
        // 
        CountryTxt.Location = new Point(863, 181);
        CountryTxt.Name = "CountryTxt";
        CountryTxt.Size = new Size(201, 27);
        CountryTxt.TabIndex = 21;
        // 
        // Address2Txt
        // 
        Address2Txt.Location = new Point(493, 261);
        Address2Txt.Name = "Address2Txt";
        Address2Txt.Size = new Size(201, 27);
        Address2Txt.TabIndex = 20;
        // 
        // label9
        // 
        label9.AutoSize = true;
        label9.Location = new Point(772, 188);
        label9.Name = "label9";
        label9.Size = new Size(60, 20);
        label9.TabIndex = 8;
        label9.Text = "Country";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(402, 268);
        label4.Name = "label4";
        label4.Size = new Size(70, 20);
        label4.TabIndex = 9;
        label4.Text = "Address2";
        // 
        // TerritoryTxt
        // 
        TerritoryTxt.Location = new Point(118, 252);
        TerritoryTxt.Name = "TerritoryTxt";
        TerritoryTxt.Size = new Size(201, 27);
        TerritoryTxt.TabIndex = 19;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(27, 252);
        label1.Name = "label1";
        label1.Size = new Size(64, 20);
        label1.TabIndex = 11;
        label1.Text = "Territory";
        // 
        // PostalCodeTxt
        // 
        PostalCodeTxt.Location = new Point(861, 109);
        PostalCodeTxt.Name = "PostalCodeTxt";
        PostalCodeTxt.Size = new Size(201, 27);
        PostalCodeTxt.TabIndex = 17;
        // 
        // Address1Txt
        // 
        Address1Txt.Location = new Point(493, 185);
        Address1Txt.Name = "Address1Txt";
        Address1Txt.Size = new Size(201, 27);
        Address1Txt.TabIndex = 18;
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(772, 112);
        label8.Name = "label8";
        label8.Size = new Size(83, 20);
        label8.TabIndex = 13;
        label8.Text = "PostalCode";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(402, 192);
        label5.Name = "label5";
        label5.Size = new Size(70, 20);
        label5.TabIndex = 10;
        label5.Text = "Address1";
        // 
        // CityTxt
        // 
        CityTxt.Location = new Point(118, 181);
        CityTxt.Name = "CityTxt";
        CityTxt.Size = new Size(201, 27);
        CityTxt.TabIndex = 16;
        // 
        // PhoneTxt
        // 
        PhoneTxt.Location = new Point(493, 103);
        PhoneTxt.Name = "PhoneTxt";
        PhoneTxt.Size = new Size(201, 27);
        PhoneTxt.TabIndex = 15;
        // 
        // CustomerNameLbl
        // 
        CustomerNameLbl.AutoSize = true;
        CustomerNameLbl.Location = new Point(27, 176);
        CustomerNameLbl.Name = "CustomerNameLbl";
        CustomerNameLbl.Size = new Size(34, 20);
        CustomerNameLbl.TabIndex = 7;
        CustomerNameLbl.Text = "City";
        // 
        // CodeTxt
        // 
        CodeTxt.Location = new Point(118, 106);
        CodeTxt.Name = "CodeTxt";
        CodeTxt.Size = new Size(201, 27);
        CodeTxt.TabIndex = 14;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(402, 106);
        label6.Name = "label6";
        label6.Size = new Size(50, 20);
        label6.TabIndex = 12;
        label6.Text = "Phone";
        // 
        // SalesRepEmployeeNum
        // 
        SalesRepEmployeeNum.AutoSize = true;
        SalesRepEmployeeNum.Location = new Point(27, 109);
        SalesRepEmployeeNum.Name = "SalesRepEmployeeNum";
        SalesRepEmployeeNum.Size = new Size(44, 20);
        SalesRepEmployeeNum.TabIndex = 5;
        SalesRepEmployeeNum.Text = "Code";
        // 
        // HomeBtn
        // 
        HomeBtn.BackColor = SystemColors.ActiveCaption;
        HomeBtn.Location = new Point(27, 12);
        HomeBtn.Name = "HomeBtn";
        HomeBtn.Size = new Size(94, 29);
        HomeBtn.TabIndex = 27;
        HomeBtn.Text = "Home";
        HomeBtn.UseVisualStyleBackColor = false;
        HomeBtn.Click += HomeBtn_Click;
        // 
        // OfficeForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1133, 705);
        Controls.Add(HomeBtn);
        Controls.Add(DeleteBtn);
        Controls.Add(UpdateBtn);
        Controls.Add(AddBtn);
        Controls.Add(dgv_Office);
        Controls.Add(CountryTxt);
        Controls.Add(Address2Txt);
        Controls.Add(label9);
        Controls.Add(label4);
        Controls.Add(TerritoryTxt);
        Controls.Add(label1);
        Controls.Add(PostalCodeTxt);
        Controls.Add(Address1Txt);
        Controls.Add(label8);
        Controls.Add(label5);
        Controls.Add(CityTxt);
        Controls.Add(PhoneTxt);
        Controls.Add(CustomerNameLbl);
        Controls.Add(CodeTxt);
        Controls.Add(label6);
        Controls.Add(SalesRepEmployeeNum);
        Name = "OfficeForm";
        Text = "OfficeForm";
        ((System.ComponentModel.ISupportInitialize)dgv_Office).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button DeleteBtn;
    private Button UpdateBtn;
    private Button AddBtn;
    private DataGridView dgv_Office;
    private TextBox CountryTxt;
    private TextBox Address2Txt;
    private Label label9;
    private Label label4;
    private TextBox TerritoryTxt;
    private Label label1;
    private TextBox PostalCodeTxt;
    private TextBox Address1Txt;
    private Label label8;
    private Label label5;
    private TextBox CityTxt;
    private TextBox PhoneTxt;
    private Label CustomerNameLbl;
    private TextBox CodeTxt;
    private Label label6;
    private Label SalesRepEmployeeNum;
    private Button HomeBtn;
}