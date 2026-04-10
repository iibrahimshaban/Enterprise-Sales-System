namespace EnterpriseSalesSystem.WindowsFormsApplication;

partial class PaymentForm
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
        dgv_Payment = new DataGridView();
        AmountTxt = new TextBox();
        label5 = new Label();
        CustomerIdTxt = new TextBox();
        PaymentDateTxt = new TextBox();
        CustomerNameLbl = new Label();
        CheckNumTxt = new TextBox();
        label6 = new Label();
        SalesRepEmployeeNum = new Label();
        HomeBtn = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv_Payment).BeginInit();
        SuspendLayout();
        // 
        // DeleteBtn
        // 
        DeleteBtn.Location = new Point(458, 285);
        DeleteBtn.Name = "DeleteBtn";
        DeleteBtn.Size = new Size(73, 29);
        DeleteBtn.TabIndex = 64;
        DeleteBtn.Text = "Delete";
        DeleteBtn.UseVisualStyleBackColor = true;
        DeleteBtn.Click += DeleteBtn_Click;
        // 
        // UpdateBtn
        // 
        UpdateBtn.Location = new Point(570, 285);
        UpdateBtn.Name = "UpdateBtn";
        UpdateBtn.Size = new Size(73, 29);
        UpdateBtn.TabIndex = 63;
        UpdateBtn.Text = "Update";
        UpdateBtn.UseVisualStyleBackColor = true;
        UpdateBtn.Click += UpdateBtn_Click;
        // 
        // AddBtn
        // 
        AddBtn.Location = new Point(683, 285);
        AddBtn.Name = "AddBtn";
        AddBtn.Size = new Size(73, 29);
        AddBtn.TabIndex = 62;
        AddBtn.Text = "Add";
        AddBtn.UseVisualStyleBackColor = true;
        AddBtn.Click += AddBtn_Click;
        // 
        // dgv_Payment
        // 
        dgv_Payment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv_Payment.Location = new Point(76, 331);
        dgv_Payment.Name = "dgv_Payment";
        dgv_Payment.RowHeadersWidth = 51;
        dgv_Payment.Size = new Size(685, 378);
        dgv_Payment.TabIndex = 61;
        dgv_Payment.SelectionChanged += dgv_Payment_SelectionChanged;
        // 
        // AmountTxt
        // 
        AmountTxt.Location = new Point(564, 209);
        AmountTxt.Name = "AmountTxt";
        AmountTxt.Size = new Size(201, 27);
        AmountTxt.TabIndex = 58;
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(453, 216);
        label5.Name = "label5";
        label5.Size = new Size(62, 20);
        label5.TabIndex = 50;
        label5.Text = "Amount";
        // 
        // CustomerIdTxt
        // 
        CustomerIdTxt.Location = new Point(151, 206);
        CustomerIdTxt.Name = "CustomerIdTxt";
        CustomerIdTxt.Size = new Size(201, 27);
        CustomerIdTxt.TabIndex = 56;
        // 
        // PaymentDateTxt
        // 
        PaymentDateTxt.Location = new Point(564, 127);
        PaymentDateTxt.Name = "PaymentDateTxt";
        PaymentDateTxt.Size = new Size(201, 27);
        PaymentDateTxt.TabIndex = 55;
        // 
        // CustomerNameLbl
        // 
        CustomerNameLbl.AutoSize = true;
        CustomerNameLbl.Location = new Point(60, 212);
        CustomerNameLbl.Name = "CustomerNameLbl";
        CustomerNameLbl.Size = new Size(85, 20);
        CustomerNameLbl.TabIndex = 48;
        CustomerNameLbl.Text = "CustomerId";
        // 
        // CheckNumTxt
        // 
        CheckNumTxt.Location = new Point(151, 131);
        CheckNumTxt.Name = "CheckNumTxt";
        CheckNumTxt.Size = new Size(201, 27);
        CheckNumTxt.TabIndex = 54;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(442, 131);
        label6.Name = "label6";
        label6.Size = new Size(97, 20);
        label6.TabIndex = 52;
        label6.Text = "PaymentDate";
        // 
        // SalesRepEmployeeNum
        // 
        SalesRepEmployeeNum.AutoSize = true;
        SalesRepEmployeeNum.Location = new Point(60, 134);
        SalesRepEmployeeNum.Name = "SalesRepEmployeeNum";
        SalesRepEmployeeNum.Size = new Size(80, 20);
        SalesRepEmployeeNum.TabIndex = 47;
        SalesRepEmployeeNum.Text = "CheckNum";
        // 
        // HomeBtn
        // 
        HomeBtn.BackColor = SystemColors.ActiveCaption;
        HomeBtn.Location = new Point(22, 12);
        HomeBtn.Name = "HomeBtn";
        HomeBtn.Size = new Size(94, 41);
        HomeBtn.TabIndex = 65;
        HomeBtn.Text = "Home";
        HomeBtn.UseVisualStyleBackColor = false;
        HomeBtn.Click += HomeBtn_Click;
        // 
        // PaymentForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(813, 709);
        Controls.Add(HomeBtn);
        Controls.Add(DeleteBtn);
        Controls.Add(UpdateBtn);
        Controls.Add(AddBtn);
        Controls.Add(dgv_Payment);
        Controls.Add(AmountTxt);
        Controls.Add(label5);
        Controls.Add(CustomerIdTxt);
        Controls.Add(PaymentDateTxt);
        Controls.Add(CustomerNameLbl);
        Controls.Add(CheckNumTxt);
        Controls.Add(label6);
        Controls.Add(SalesRepEmployeeNum);
        Name = "PaymentForm";
        Text = "PaymentForm";
        ((System.ComponentModel.ISupportInitialize)dgv_Payment).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button DeleteBtn;
    private Button UpdateBtn;
    private Button AddBtn;
    private DataGridView dgv_Payment;
    private TextBox AmountTxt;
    private Label label5;
    private TextBox CustomerIdTxt;
    private TextBox PaymentDateTxt;
    private Label CustomerNameLbl;
    private TextBox CheckNumTxt;
    private Label label6;
    private Label SalesRepEmployeeNum;
    private Button HomeBtn;
}