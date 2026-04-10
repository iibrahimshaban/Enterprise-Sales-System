namespace EnterpriseSalesSystem.WindowsFormsApplication;

partial class HomeForm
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
        label1 = new Label();
        CustomerBtn = new Button();
        OrderBtn = new Button();
        ProductBtn = new Button();
        EmployeeBtn = new Button();
        ProductLineBtn = new Button();
        PaymentBtn = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
        label1.Location = new Point(241, 26);
        label1.Name = "label1";
        label1.Size = new Size(323, 41);
        label1.TabIndex = 0;
        label1.Text = "Enterprise Sales System";
        // 
        // CustomerBtn
        // 
        CustomerBtn.Location = new Point(149, 102);
        CustomerBtn.Name = "CustomerBtn";
        CustomerBtn.Size = new Size(145, 50);
        CustomerBtn.TabIndex = 1;
        CustomerBtn.Text = "Customer Page";
        CustomerBtn.UseVisualStyleBackColor = true;
        CustomerBtn.Click += CustomerBtn_Click;
        // 
        // OrderBtn
        // 
        OrderBtn.Location = new Point(149, 178);
        OrderBtn.Name = "OrderBtn";
        OrderBtn.Size = new Size(145, 50);
        OrderBtn.TabIndex = 1;
        OrderBtn.Text = "Orders Page";
        OrderBtn.UseVisualStyleBackColor = true;
        OrderBtn.Click += OrderBtn_Click;
        // 
        // ProductBtn
        // 
        ProductBtn.Location = new Point(149, 285);
        ProductBtn.Name = "ProductBtn";
        ProductBtn.Size = new Size(145, 50);
        ProductBtn.TabIndex = 1;
        ProductBtn.Text = "Products page";
        ProductBtn.UseVisualStyleBackColor = true;
        ProductBtn.Click += ProductBtn_Click;
        // 
        // EmployeeBtn
        // 
        EmployeeBtn.Location = new Point(478, 102);
        EmployeeBtn.Name = "EmployeeBtn";
        EmployeeBtn.Size = new Size(138, 50);
        EmployeeBtn.TabIndex = 1;
        EmployeeBtn.Text = "Employees Page";
        EmployeeBtn.UseVisualStyleBackColor = true;
        EmployeeBtn.Click += EmployeeBtn_Click;
        // 
        // ProductLineBtn
        // 
        ProductLineBtn.Location = new Point(478, 285);
        ProductLineBtn.Name = "ProductLineBtn";
        ProductLineBtn.Size = new Size(144, 50);
        ProductLineBtn.TabIndex = 1;
        ProductLineBtn.Text = "Product Line ";
        ProductLineBtn.UseVisualStyleBackColor = true;
        ProductLineBtn.Click += ProductLineBtn_Click;
        // 
        // PaymentBtn
        // 
        PaymentBtn.Location = new Point(478, 178);
        PaymentBtn.Name = "PaymentBtn";
        PaymentBtn.Size = new Size(138, 50);
        PaymentBtn.TabIndex = 1;
        PaymentBtn.Text = "Payment Page";
        PaymentBtn.UseVisualStyleBackColor = true;
        PaymentBtn.Click += PaymentBtn_Click;
        // 
        // HomeForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(ProductLineBtn);
        Controls.Add(ProductBtn);
        Controls.Add(EmployeeBtn);
        Controls.Add(PaymentBtn);
        Controls.Add(OrderBtn);
        Controls.Add(CustomerBtn);
        Controls.Add(label1);
        Name = "HomeForm";
        Text = "HomeForm";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private Button CustomerBtn;
    private Button OrderBtn;
    private Button ProductBtn;
    private Button EmployeeBtn;
    private Button ProductLineBtn;
    private Button PaymentBtn;
}