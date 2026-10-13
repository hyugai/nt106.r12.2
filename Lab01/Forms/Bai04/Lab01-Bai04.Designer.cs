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

        lblHeading.Name = "lblHeading";
        lblHeading.Text = "Factorials, Sums, and Powers";
        lblHeading.Location = new Point(25, 16);
        lblHeading.Size = new Size(650, 34);
        lblHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

        lblA.Name = "lblA";
        lblA.Text = "A:";
        lblA.Location = new Point(35, 77);
        lblA.Size = new Size(75, 28);

        lblB.Name = "lblB";
        lblB.Text = "B:";
        lblB.Location = new Point(360, 77);
        lblB.Size = new Size(75, 28);

        lblResults.Name = "lblResults";
        lblResults.Text = "RESULTS";
        lblResults.Location = new Point(25, 171);
        lblResults.Size = new Size(650, 25);

        txtA.Name = "txtA";
        txtA.Location = new Point(95, 76);
        txtA.Size = new Size(170, 27);

        txtB.Name = "txtB";
        txtB.Location = new Point(414, 76);
        txtB.Size = new Size(170, 27);

        txtResults.Name = "txtResults";
        txtResults.Location = new Point(25, 201);
        txtResults.Size = new Size(700, 290);
        txtResults.Multiline = true;
        txtResults.ReadOnly = true;
        txtResults.ScrollBars = ScrollBars.Both;
        txtResults.WordWrap = false;
        txtResults.Font = new Font("Consolas", 10F);
        txtResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        btnCalculate.Name = "btnCalculate";
        btnCalculate.Text = "Calculate";
        btnCalculate.Location = new Point(90, 122);
        btnCalculate.Size = new Size(145, 35);
        btnCalculate.Click += btnCalculate_Click;

        btnClear.Name = "btnClear";
        btnClear.Text = "Clear";
        btnClear.Location = new Point(313, 122);
        btnClear.Size = new Size(145, 35);
        btnClear.Click += btnClear_Click;

        btnClose.Name = "btnClose";
        btnClose.Text = "Close";
        btnClose.Location = new Point(536, 122);
        btnClose.Size = new Size(145, 35);
        btnClose.Click += btnClose_Click;

        AcceptButton = btnCalculate;
        CancelButton = btnClose;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(750, 514);
        Text = "Lab01-Bai04";
        StartPosition = FormStartPosition.CenterParent;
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
        ResumeLayout(false);
        PerformLayout();
    }
}
