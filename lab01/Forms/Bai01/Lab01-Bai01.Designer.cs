using System.Drawing;
using System.Windows.Forms;

namespace Lab01.Forms.Bai01;

partial class Lab01_Bai01
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblHeading = null!;
    private Label lblNumber1 = null!;
    private Label lblNumber2 = null!;
    private Label lblNumber3 = null!;
    private Label lblLargest = null!;
    private Label lblSmallest = null!;
    private TextBox txtNumber1 = null!;
    private TextBox txtNumber2 = null!;
    private TextBox txtNumber3 = null!;
    private TextBox txtLargest = null!;
    private TextBox txtSmallest = null!;
    private Button btnFind = null!;
    private Button btnClear = null!;
    private Button btnClose = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHeading = new Label();
        lblNumber1 = new Label();
        lblNumber2 = new Label();
        lblNumber3 = new Label();
        lblLargest = new Label();
        lblSmallest = new Label();
        txtNumber1 = new TextBox();
        txtNumber2 = new TextBox();
        txtNumber3 = new TextBox();
        txtLargest = new TextBox();
        txtSmallest = new TextBox();
        btnFind = new Button();
        btnClear = new Button();
        btnClose = new Button();
        SuspendLayout();
        // 
        // lblHeading
        // 
        lblHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblHeading.Location = new Point(24, 20);
        lblHeading.Name = "lblHeading";
        lblHeading.Size = new Size(620, 35);
        lblHeading.TabIndex = 0;
        lblHeading.Text = "Find Largest and Smallest";
        // 
        // lblNumber1
        // 
        lblNumber1.Location = new Point(24, 78);
        lblNumber1.Name = "lblNumber1";
        lblNumber1.Size = new Size(66, 25);
        lblNumber1.TabIndex = 1;
        lblNumber1.Text = "Number 1:";
        // 
        // lblNumber2
        // 
        lblNumber2.Location = new Point(232, 80);
        lblNumber2.Name = "lblNumber2";
        lblNumber2.Size = new Size(66, 25);
        lblNumber2.TabIndex = 2;
        lblNumber2.Text = "Number 2:";
        // 
        // lblNumber3
        // 
        lblNumber3.Location = new Point(440, 80);
        lblNumber3.Name = "lblNumber3";
        lblNumber3.Size = new Size(78, 25);
        lblNumber3.TabIndex = 3;
        lblNumber3.Text = "Number 3:";
        // 
        // lblLargest
        // 
        lblLargest.Location = new Point(57, 223);
        lblLargest.Name = "lblLargest";
        lblLargest.Size = new Size(100, 25);
        lblLargest.TabIndex = 4;
        lblLargest.Text = "Largest:";
        // 
        // lblSmallest
        // 
        lblSmallest.Location = new Point(354, 221);
        lblSmallest.Name = "lblSmallest";
        lblSmallest.Size = new Size(100, 25);
        lblSmallest.TabIndex = 5;
        lblSmallest.Text = "Smallest:";
        // 
        // txtNumber1
        // 
        txtNumber1.Location = new Point(108, 78);
        txtNumber1.Name = "txtNumber1";
        txtNumber1.Size = new Size(115, 23);
        txtNumber1.TabIndex = 6;
        // 
        // txtNumber2
        // 
        txtNumber2.Location = new Point(316, 78);
        txtNumber2.Name = "txtNumber2";
        txtNumber2.Size = new Size(115, 23);
        txtNumber2.TabIndex = 7;
        // 
        // txtNumber3
        // 
        txtNumber3.Location = new Point(524, 78);
        txtNumber3.Name = "txtNumber3";
        txtNumber3.Size = new Size(115, 23);
        txtNumber3.TabIndex = 8;
        // 
        // txtLargest
        // 
        txtLargest.Location = new Point(163, 223);
        txtLargest.Name = "txtLargest";
        txtLargest.ReadOnly = true;
        txtLargest.Size = new Size(160, 23);
        txtLargest.TabIndex = 9;
        // 
        // txtSmallest
        // 
        txtSmallest.Location = new Point(460, 223);
        txtSmallest.Name = "txtSmallest";
        txtSmallest.ReadOnly = true;
        txtSmallest.Size = new Size(160, 23);
        txtSmallest.TabIndex = 10;
        // 
        // btnFind
        // 
        btnFind.Location = new Point(65, 144);
        btnFind.Name = "btnFind";
        btnFind.Size = new Size(140, 38);
        btnFind.TabIndex = 11;
        btnFind.Text = "Find";
        btnFind.Click += btnFind_Click;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(270, 144);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(140, 38);
        btnClear.TabIndex = 12;
        btnClear.Text = "Clear";
        btnClear.Click += btnClear_Click;
        // 
        // btnClose
        // 
        btnClose.Location = new Point(475, 144);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(140, 38);
        btnClose.TabIndex = 13;
        btnClose.Text = "Close";
        btnClose.Click += btnClose_Click;
        // 
        // Lab01_Bai01
        // 
        AcceptButton = btnFind;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(680, 285);
        Controls.Add(lblHeading);
        Controls.Add(lblNumber1);
        Controls.Add(lblNumber2);
        Controls.Add(lblNumber3);
        Controls.Add(lblLargest);
        Controls.Add(lblSmallest);
        Controls.Add(txtNumber1);
        Controls.Add(txtNumber2);
        Controls.Add(txtNumber3);
        Controls.Add(txtLargest);
        Controls.Add(txtSmallest);
        Controls.Add(btnFind);
        Controls.Add(btnClear);
        Controls.Add(btnClose);
        Name = "Lab01_Bai01";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lab01-Bai01";
        ResumeLayout(false);
        PerformLayout();
    }
}
