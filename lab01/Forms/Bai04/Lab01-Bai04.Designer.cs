using System.Drawing;
using System.Windows.Forms;

namespace Lab01.Forms.Bai04;

partial class Lab01_Bai04
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblHeading = null!;
    private Label lblA = null!;
    private Label lblB = null!;
    private Label lblResults = null!;
    private TextBox txtA = null!;
    private TextBox txtB = null!;
    private TextBox txtResults = null!;
    private Button btnCalculate = null!;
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
        lblA = new Label();
        lblB = new Label();
        lblResults = new Label();
        txtA = new TextBox();
        txtB = new TextBox();
        txtResults = new TextBox();
        btnCalculate = new Button();
        btnClear = new Button();
        btnClose = new Button();
        SuspendLayout();
        // 
        // lblHeading
        // 
        lblHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblHeading.Location = new Point(25, 16);
        lblHeading.Name = "lblHeading";
        lblHeading.Size = new Size(650, 34);
        lblHeading.TabIndex = 0;
        lblHeading.Text = "Factorials, Sums, and Powers";
        // 
        // lblA
        // 
        lblA.Location = new Point(35, 77);
        lblA.Name = "lblA";
        lblA.Size = new Size(54, 28);
        lblA.TabIndex = 1;
        lblA.Text = "A:";
        // 
        // lblB
        // 
        lblB.Location = new Point(360, 77);
        lblB.Name = "lblB";
        lblB.Size = new Size(35, 28);
        lblB.TabIndex = 2;
        lblB.Text = "B:";
        // 
        // lblResults
        // 
        lblResults.Location = new Point(25, 171);
        lblResults.Name = "lblResults";
        lblResults.Size = new Size(650, 25);
        lblResults.TabIndex = 3;
        lblResults.Text = "RESULTS";
        // 
        // txtA
        // 
        txtA.Location = new Point(95, 76);
        txtA.Name = "txtA";
        txtA.Size = new Size(170, 23);
        txtA.TabIndex = 4;
        // 
        // txtB
        // 
        txtB.Location = new Point(414, 76);
        txtB.Name = "txtB";
        txtB.Size = new Size(170, 23);
        txtB.TabIndex = 5;
        // 
        // txtResults
        // 
        txtResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtResults.Font = new Font("Consolas", 10F);
        txtResults.Location = new Point(25, 201);
        txtResults.Multiline = true;
        txtResults.Name = "txtResults";
        txtResults.ReadOnly = true;
        txtResults.ScrollBars = ScrollBars.Both;
        txtResults.Size = new Size(700, 290);
        txtResults.TabIndex = 6;
        txtResults.WordWrap = false;
        // 
        // btnCalculate
        // 
        btnCalculate.Location = new Point(90, 122);
        btnCalculate.Name = "btnCalculate";
        btnCalculate.Size = new Size(145, 35);
        btnCalculate.TabIndex = 7;
        btnCalculate.Text = "Calculate";
        btnCalculate.Click += btnCalculate_Click;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(313, 122);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(145, 35);
        btnClear.TabIndex = 8;
        btnClear.Text = "Clear";
        btnClear.Click += btnClear_Click;
        // 
        // btnClose
        // 
        btnClose.Location = new Point(536, 122);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(145, 35);
        btnClose.TabIndex = 9;
        btnClose.Text = "Close";
        btnClose.Click += btnClose_Click;
        // 
        // Lab01_Bai04
        // 
        AcceptButton = btnCalculate;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(750, 514);
        Controls.Add(lblHeading);
        Controls.Add(lblA);
        Controls.Add(lblB);
        Controls.Add(lblResults);
        Controls.Add(txtA);
        Controls.Add(txtB);
        Controls.Add(txtResults);
        Controls.Add(btnCalculate);
        Controls.Add(btnClear);
        Controls.Add(btnClose);
        Name = "Lab01_Bai04";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lab01-Bai04";
        ResumeLayout(false);
        PerformLayout();
    }
}
