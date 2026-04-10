namespace EnterpriseSalesSystem.WindowsFormsApplication;

partial class EmployeeForm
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
        ReportToCmb = new ComboBox();
        label1 = new Label();
        DeleteBtn = new Button();
        UpdateBtn = new Button();
        AddBtn = new Button();
        dgv_Employee = new DataGridView();
        EmailTxt = new TextBox();
        OfficeCodeTxt = new TextBox();
        label9 = new Label();
        label4 = new Label();
        LastNameTxt = new TextBox();
        label2 = new Label();
        ExtensionTxt = new TextBox();
        IdTxt = new TextBox();
        FirstNameTxt = new TextBox();
        label8 = new Label();
        label5 = new Label();
        CustomerNameLbl = new Label();
        label3 = new Label();
        JobTitleTxt = new TextBox();
        HomeBtn = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv_Employee).BeginInit();
        SuspendLayout();
        // 
        // ReportToCmb
        // 
        ReportToCmb.FormattingEnabled = true;
        ReportToCmb.Location = new Point(563, 269);
        ReportToCmb.Name = "ReportToCmb";
        ReportToCmb.Size = new Size(151, 28);
        ReportToCmb.TabIndex = 0;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(454, 272);
        label1.Name = "label1";
        label1.Size = new Size(70, 20);
        label1.TabIndex = 1;
        label1.Text = "ReportTo";
        // 
        // DeleteBtn
        // 
        DeleteBtn.Location = new Point(802, 356);
        DeleteBtn.Name = "DeleteBtn";
        DeleteBtn.Size = new Size(94, 29);
        DeleteBtn.TabIndex = 18;
        DeleteBtn.Text = "Delete";
        DeleteBtn.UseVisualStyleBackColor = true;
        DeleteBtn.Click += DeleteBtn_Click;
        // 
        // UpdateBtn
        // 
        UpdateBtn.Location = new Point(914, 356);
        UpdateBtn.Name = "UpdateBtn";
        UpdateBtn.Size = new Size(94, 29);
        UpdateBtn.TabIndex = 19;
        UpdateBtn.Text = "Update";
        UpdateBtn.UseVisualStyleBackColor = true;
        UpdateBtn.Click += UpdateBtn_Click;
        // 
        // AddBtn
        // 
        AddBtn.Location = new Point(1027, 356);
        AddBtn.Name = "AddBtn";
        AddBtn.Size = new Size(94, 29);
        AddBtn.TabIndex = 20;
        AddBtn.Text = "Add";
        AddBtn.UseVisualStyleBackColor = true;
        AddBtn.Click += AddBtn_Click;
        // 
        // dgv_Employee
        // 
        dgv_Employee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv_Employee.Location = new Point(77, 413);
        dgv_Employee.Name = "dgv_Employee";
        dgv_Employee.RowHeadersWidth = 51;
        dgv_Employee.Size = new Size(1058, 267);
        dgv_Employee.TabIndex = 17;
        dgv_Employee.SelectionChanged += dgv_Employee_SelectionChanged;
        // 
        // EmailTxt
        // 
        EmailTxt.Location = new Point(913, 194);
        EmailTxt.Name = "EmailTxt";
        EmailTxt.Size = new Size(222, 27);
        EmailTxt.TabIndex = 11;
        // 
        // OfficeCodeTxt
        // 
        OfficeCodeTxt.Location = new Point(172, 194);
        OfficeCodeTxt.Name = "OfficeCodeTxt";
        OfficeCodeTxt.Size = new Size(222, 27);
        OfficeCodeTxt.TabIndex = 12;
        // 
        // label9
        // 
        label9.AutoSize = true;
        label9.Location = new Point(822, 201);
        label9.Name = "label9";
        label9.Size = new Size(46, 20);
        label9.TabIndex = 5;
        label9.Text = "Email";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(71, 201);
        label4.Name = "label4";
        label4.Size = new Size(84, 20);
        label4.TabIndex = 6;
        label4.Text = "OfficeCode";
        // 
        // LastNameTxt
        // 
        LastNameTxt.Location = new Point(550, 194);
        LastNameTxt.Name = "LastNameTxt";
        LastNameTxt.Size = new Size(222, 27);
        LastNameTxt.TabIndex = 13;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(459, 194);
        label2.Name = "label2";
        label2.Size = new Size(75, 20);
        label2.TabIndex = 7;
        label2.Text = "LastName";
        // 
        // ExtensionTxt
        // 
        ExtensionTxt.Location = new Point(913, 118);
        ExtensionTxt.Name = "ExtensionTxt";
        ExtensionTxt.Size = new Size(222, 27);
        ExtensionTxt.TabIndex = 14;
        // 
        // IdTxt
        // 
        IdTxt.Location = new Point(172, 118);
        IdTxt.Name = "IdTxt";
        IdTxt.Size = new Size(222, 27);
        IdTxt.TabIndex = 15;
        // 
        // FirstNameTxt
        // 
        FirstNameTxt.Location = new Point(550, 118);
        FirstNameTxt.Name = "FirstNameTxt";
        FirstNameTxt.Size = new Size(222, 27);
        FirstNameTxt.TabIndex = 16;
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Location = new Point(822, 125);
        label8.Name = "label8";
        label8.Size = new Size(72, 20);
        label8.TabIndex = 8;
        label8.Text = "Extension";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(81, 125);
        label5.Name = "label5";
        label5.Size = new Size(22, 20);
        label5.TabIndex = 9;
        label5.Text = "Id";
        // 
        // CustomerNameLbl
        // 
        CustomerNameLbl.AutoSize = true;
        CustomerNameLbl.Location = new Point(459, 118);
        CustomerNameLbl.Name = "CustomerNameLbl";
        CustomerNameLbl.Size = new Size(76, 20);
        CustomerNameLbl.TabIndex = 10;
        CustomerNameLbl.Text = "FirstName";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(71, 269);
        label3.Name = "label3";
        label3.Size = new Size(61, 20);
        label3.TabIndex = 6;
        label3.Text = "JobTitle";
        // 
        // JobTitleTxt
        // 
        JobTitleTxt.Location = new Point(172, 266);
        JobTitleTxt.Name = "JobTitleTxt";
        JobTitleTxt.Size = new Size(222, 27);
        JobTitleTxt.TabIndex = 12;
        // 
        // HomeBtn
        // 
        HomeBtn.BackColor = SystemColors.ActiveCaption;
        HomeBtn.Location = new Point(27, 21);
        HomeBtn.Name = "HomeBtn";
        HomeBtn.Size = new Size(94, 29);
        HomeBtn.TabIndex = 21;
        HomeBtn.Text = "Home";
        HomeBtn.UseVisualStyleBackColor = false;
        HomeBtn.Click += HomeBtn_Click;
        // 
        // EmployeeForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1207, 681);
        Controls.Add(HomeBtn);
        Controls.Add(DeleteBtn);
        Controls.Add(UpdateBtn);
        Controls.Add(AddBtn);
        Controls.Add(dgv_Employee);
        Controls.Add(EmailTxt);
        Controls.Add(JobTitleTxt);
        Controls.Add(OfficeCodeTxt);
        Controls.Add(label3);
        Controls.Add(label9);
        Controls.Add(label4);
        Controls.Add(LastNameTxt);
        Controls.Add(label2);
        Controls.Add(ExtensionTxt);
        Controls.Add(IdTxt);
        Controls.Add(FirstNameTxt);
        Controls.Add(label8);
        Controls.Add(label5);
        Controls.Add(CustomerNameLbl);
        Controls.Add(label1);
        Controls.Add(ReportToCmb);
        Name = "EmployeeForm";
        Text = "EmployeeForm";
        ((System.ComponentModel.ISupportInitialize)dgv_Employee).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ComboBox ReportToCmb;
    private Label label1;
    private Button DeleteBtn;
    private Button UpdateBtn;
    private Button AddBtn;
    private DataGridView dgv_Employee;
    private TextBox EmailTxt;
    private TextBox OfficeCodeTxt;
    private Label label9;
    private Label label4;
    private TextBox LastNameTxt;
    private Label label2;
    private TextBox ExtensionTxt;
    private TextBox IdTxt;
    private TextBox FirstNameTxt;
    private Label label8;
    private Label label5;
    private Label CustomerNameLbl;
    private Label label3;
    private TextBox JobTitleTxt;
    private Button HomeBtn;
}