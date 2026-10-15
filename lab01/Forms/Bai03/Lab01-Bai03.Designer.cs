using System.Drawing;
using System.Windows.Forms;

namespace Lab01.Forms.Bai03;

partial class Lab01_Bai03
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblHeading = null!;
    private Label lblAmount = null!;
    private Label lblFrom = null!;
    private Label lblTo = null!;
    private Label lblConverted = null!;
    private Label lblRate = null!;
    private TextBox txtAmount = null!;
    private TextBox txtConverted = null!;
    private ComboBox cboFrom = null!;
    private ComboBox cboTo = null!;
    private Button btnConvert = null!;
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
        lblAmount = new Label();
        lblFrom = new Label();
        lblTo = new Label();
        lblConverted = new Label();
        lblRate = new Label();
        txtAmount = new TextBox();
        txtConverted = new TextBox();
        cboFrom = new ComboBox();
        cboTo = new ComboBox();
        btnConvert = new Button();
        btnClear = new Button();
        btnClose = new Button();
        SuspendLayout();

        lblHeading.Name = "lblHeading";
        lblHeading.Text = "Currency Converter";
        lblHeading.Location = new Point(20, 18);
        lblHeading.Size = new Size(500, 32);
        lblHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

        lblAmount.Name = "lblAmount";
        lblAmount.Text = "Amount:";
        lblAmount.Location = new Point(20, 80);
        lblAmount.Size = new Size(100, 26);

        lblFrom.Name = "lblFrom";
        lblFrom.Text = "From:";
        lblFrom.Location = new Point(285, 80);
        lblFrom.Size = new Size(65, 26);

        lblTo.Name = "lblTo";
        lblTo.Text = "To:";
        lblTo.Location = new Point(285, 132);
        lblTo.Size = new Size(65, 26);

        lblConverted.Name = "lblConverted";
        lblConverted.Text = "Converted:";
        lblConverted.Location = new Point(20, 133);
        lblConverted.Size = new Size(100, 26);

        lblRate.Name = "lblRate";
        lblRate.Text = "Rates from the assignment, not live market rates.";
        lblRate.Location = new Point(20, 230);
        lblRate.Size = new Size(580, 30);

        txtAmount.Name = "txtAmount";
        txtAmount.Location = new Point(120, 78);
        txtAmount.Size = new Size(135, 27);

        txtConverted.Name = "txtConverted";
        txtConverted.Location = new Point(120, 131);
        txtConverted.Size = new Size(135, 27);
        txtConverted.ReadOnly = true;

        cboFrom.Name = "cboFrom";
        cboFrom.Location = new Point(351, 77);
        cboFrom.Size = new Size(175, 30);
        cboFrom.DropDownStyle = ComboBoxStyle.DropDownList;

        cboFrom.Items.AddRange(new object[] { "USD", "EUR", "GBP", "SGD", "JPY", "VND" });

        cboTo.Name = "cboTo";
        cboTo.Location = new Point(351, 129);
        cboTo.Size = new Size(175, 30);
        cboTo.DropDownStyle = ComboBoxStyle.DropDownList;

        cboTo.Items.AddRange(new object[] { "USD", "EUR", "GBP", "SGD", "JPY", "VND" });

        btnConvert.Name = "btnConvert";
        btnConvert.Text = "Convert";
        btnConvert.Location = new Point(65, 182);
        btnConvert.Size = new Size(135, 35);
        btnConvert.Click += btnConvert_Click;

        btnClear.Name = "btnClear";
        btnClear.Text = "Clear";
        btnClear.Location = new Point(245, 182);
        btnClear.Size = new Size(135, 35);
        btnClear.Click += btnClear_Click;

        btnClose.Name = "btnClose";
        btnClose.Text = "Close";
        btnClose.Location = new Point(425, 182);
        btnClose.Size = new Size(135, 35);
        btnClose.Click += btnClose_Click;

        AcceptButton = btnConvert;
        CancelButton = btnClose;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(615, 278);
        Text = "Lab01-Bai03";
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(lblHeading);
        Controls.Add(lblAmount);
        Controls.Add(lblFrom);
        Controls.Add(lblTo);
        Controls.Add(lblConverted);
        Controls.Add(lblRate);
        Controls.Add(txtAmount);
        Controls.Add(txtConverted);
        Controls.Add(cboFrom);
        Controls.Add(cboTo);
        Controls.Add(btnConvert);
        Controls.Add(btnClear);
        Controls.Add(btnClose);
        ResumeLayout(false);
        PerformLayout();
    }
}
