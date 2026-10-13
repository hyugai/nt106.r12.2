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

        lblHeading.Name = "lblHeading";
        lblHeading.Text = "Find Largest and Smallest";
        lblHeading.Location = new Point(24, 20);
        lblHeading.Size = new Size(620, 35);
        lblHeading.AutoSize = false;
        lblHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

        lblNumber1.Name = "lblNumber1";
        lblNumber1.Text = "Number 1:";
        lblNumber1.Location = new Point(24, 80);
        lblNumber1.Size = new Size(85, 25);
        lblNumber1.AutoSize = false;

        lblNumber2.Name = "lblNumber2";
        lblNumber2.Text = "Number 2:";
        lblNumber2.Location = new Point(232, 80);
        lblNumber2.Size = new Size(85, 25);
        lblNumber2.AutoSize = false;

        lblNumber3.Name = "lblNumber3";
        lblNumber3.Text = "Number 3:";
        lblNumber3.Location = new Point(440, 80);
        lblNumber3.Size = new Size(85, 25);
        lblNumber3.AutoSize = false;

        lblLargest.Name = "lblLargest";
        lblLargest.Text = "Largest:";
        lblLargest.Location = new Point(78, 225);
        lblLargest.Size = new Size(100, 25);
        lblLargest.AutoSize = false;

        lblSmallest.Name = "lblSmallest";
        lblSmallest.Text = "Smallest:";
        lblSmallest.Location = new Point(376, 225);
        lblSmallest.Size = new Size(100, 25);
        lblSmallest.AutoSize = false;

        txtNumber1.Name = "txtNumber1";
        txtNumber1.Location = new Point(108, 78);
        txtNumber1.Size = new Size(115, 27);
        txtNumber1.ReadOnly = false;

        txtNumber2.Name = "txtNumber2";
        txtNumber2.Location = new Point(316, 78);
        txtNumber2.Size = new Size(115, 27);
        txtNumber2.ReadOnly = false;

        txtNumber3.Name = "txtNumber3";
        txtNumber3.Location = new Point(524, 78);
        txtNumber3.Size = new Size(115, 27);
        txtNumber3.ReadOnly = false;

        txtLargest.Name = "txtLargest";
        txtLargest.Location = new Point(163, 223);
        txtLargest.Size = new Size(160, 27);
        txtLargest.ReadOnly = true;

        txtSmallest.Name = "txtSmallest";
        txtSmallest.Location = new Point(460, 223);
        txtSmallest.Size = new Size(160, 27);
        txtSmallest.ReadOnly = true;

        btnFind.Name = "btnFind";
        btnFind.Text = "Find";
        btnFind.Location = new Point(65, 144);
        btnFind.Size = new Size(140, 38);
        btnFind.Click += btnFind_Click;

        btnClear.Name = "btnClear";
        btnClear.Text = "Clear";
        btnClear.Location = new Point(270, 144);
        btnClear.Size = new Size(140, 38);
        btnClear.Click += btnClear_Click;

        btnClose.Name = "btnClose";
        btnClose.Text = "Close";
        btnClose.Location = new Point(475, 144);
        btnClose.Size = new Size(140, 38);
        btnClose.Click += btnClose_Click;

        AcceptButton = btnFind;
        CancelButton = btnClose;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 285);
        Text = "Lab01-Bai01";
        StartPosition = FormStartPosition.CenterParent;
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
        ResumeLayout(false);
        PerformLayout();
    }
}
