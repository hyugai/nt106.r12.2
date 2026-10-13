using System.Drawing;
using System.Windows.Forms;

namespace Lab01.Forms.Bai02;

partial class Lab01_Bai02
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblHeading = null!;
    private Label lblInput = null!;
    private Label lblOutput = null!;
    private TextBox txtNumber = null!;
    private TextBox txtResult = null!;
    private Button btnRead = null!;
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
        lblInput = new Label();
        lblOutput = new Label();
        txtNumber = new TextBox();
        txtResult = new TextBox();
        btnRead = new Button();
        btnClear = new Button();
        btnClose = new Button();
        SuspendLayout();

        lblHeading.Name = "lblHeading";
        lblHeading.Text = "Read a number in Vietnamese (0-9; bonus: up to 10 digits)";
        lblHeading.Location = new Point(20, 18);
        lblHeading.Size = new Size(550, 32);
        lblHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

        lblInput.Name = "lblInput";
        lblInput.Text = "Number:";
        lblInput.Location = new Point(20, 82);
        lblInput.Size = new Size(100, 25);

        lblOutput.Name = "lblOutput";
        lblOutput.Text = "In words:";
        lblOutput.Location = new Point(20, 137);
        lblOutput.Size = new Size(100, 25);

        txtNumber.Name = "txtNumber";
        txtNumber.Location = new Point(120, 80);
        txtNumber.Size = new Size(425, 27);
        txtNumber.MaxLength = 10;

        txtResult.Name = "txtResult";
        txtResult.Location = new Point(120, 135);
        txtResult.Size = new Size(425, 70);
        txtResult.ReadOnly = true;
        txtResult.Multiline = true;
        txtResult.ScrollBars = ScrollBars.Vertical;

        btnRead.Name = "btnRead";
        btnRead.Text = "Read";
        btnRead.Location = new Point(85, 228);
        btnRead.Size = new Size(120, 34);
        btnRead.Click += btnRead_Click;

        btnClear.Name = "btnClear";
        btnClear.Text = "Clear";
        btnClear.Location = new Point(235, 228);
        btnClear.Size = new Size(120, 34);
        btnClear.Click += btnClear_Click;

        btnClose.Name = "btnClose";
        btnClose.Text = "Close";
        btnClose.Location = new Point(385, 228);
        btnClose.Size = new Size(120, 34);
        btnClose.Click += btnClose_Click;

        AcceptButton = btnRead;
        CancelButton = btnClose;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(575, 285);
        Text = "Lab01-Bai02";
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(lblHeading);
        Controls.Add(lblInput);
        Controls.Add(lblOutput);
        Controls.Add(txtNumber);
        Controls.Add(txtResult);
        Controls.Add(btnRead);
        Controls.Add(btnClear);
        Controls.Add(btnClose);
        ResumeLayout(false);
        PerformLayout();
    }
}
