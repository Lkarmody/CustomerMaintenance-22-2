namespace CustomerMaintenance;

partial class frmCustomerMaintenance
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
        dgvCustomers = new DataGridView();
        btnExit = new Button();
        btnAdd = new Button();
        btnFirst = new Button();
        btnPrevious = new Button();
        btnNext = new Button();
        btnLast = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        SuspendLayout();
        // 
        // dgvCustomers
        // 
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCustomers.Location = new Point(23, 27);
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.RowHeadersWidth = 62;
        dgvCustomers.RowTemplate.Height = 25;
        dgvCustomers.Size = new Size(1244, 452);
        dgvCustomers.TabIndex = 0;
        dgvCustomers.TabStop = false;
        dgvCustomers.CellClick += dgvCustomers_CellClick;
        // 
        // btnExit
        // 
        btnExit.Location = new Point(1160, 505);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(107, 38);
        btnExit.TabIndex = 1;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += btnExit_Click;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(23, 505);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(107, 38);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnFirst
        // 
        btnFirst.Location = new Point(369, 509);
        btnFirst.Name = "btnFirst";
        btnFirst.Size = new Size(112, 34);
        btnFirst.TabIndex = 2;
        btnFirst.Text = "<<";
        btnFirst.UseVisualStyleBackColor = true;
        btnFirst.Click += btnFirst_Click;
        // 
        // btnPrevious
        // 
        btnPrevious.Location = new Point(487, 507);
        btnPrevious.Name = "btnPrevious";
        btnPrevious.Size = new Size(112, 34);
        btnPrevious.TabIndex = 3;
        btnPrevious.Text = "<";
        btnPrevious.UseVisualStyleBackColor = true;
        btnPrevious.Click += btnPrevious_Click;
        // 
        // btnNext
        // 
        btnNext.Location = new Point(605, 505);
        btnNext.Name = "btnNext";
        btnNext.Size = new Size(112, 34);
        btnNext.TabIndex = 4;
        btnNext.Text = ">";
        btnNext.UseVisualStyleBackColor = true;
        btnNext.Click += btnNext_Click;
        // 
        // btnLast
        // 
        btnLast.Location = new Point(723, 505);
        btnLast.Name = "btnLast";
        btnLast.Size = new Size(112, 34);
        btnLast.TabIndex = 5;
        btnLast.Text = ">>";
        btnLast.UseVisualStyleBackColor = true;
        btnLast.Click += btnLast_Click;
        // 
        // frmCustomerMaintenance
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnExit;
        ClientSize = new Size(1293, 568);
        Controls.Add(btnLast);
        Controls.Add(btnNext);
        Controls.Add(btnPrevious);
        Controls.Add(btnFirst);
        Controls.Add(btnAdd);
        Controls.Add(btnExit);
        Controls.Add(dgvCustomers);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Name = "frmCustomerMaintenance";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Customer Maintenance";
        Load += frmCustomerDisplay_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        ResumeLayout(false);

    }

    #endregion

    private DataGridView dgvCustomers;
    private Button btnExit;
    private Button btnAdd;
    private Button btnFirst;
    private Button btnPrevious;
    private Button btnNext;
    private Button btnLast;
}