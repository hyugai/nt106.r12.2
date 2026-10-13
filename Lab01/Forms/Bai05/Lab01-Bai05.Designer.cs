using System.Drawing;
using System.Windows.Forms;

namespace Lab01.Forms.Bai05;

partial class Lab01_Bai05
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblExpression = null!;
    private TextBox txtDisplay = null!;
    private TableLayoutPanel tlpKeys = null!;
    private Button btnClear = null!;
    private Button btnClearEntry = null!;
    private Button btnBackspace = null!;
    private Button btnDivide = null!;
    private Button btn7 = null!;
    private Button btn8 = null!;
    private Button btn9 = null!;
    private Button btnMultiply = null!;
    private Button btn4 = null!;
    private Button btn5 = null!;
    private Button btn6 = null!;
    private Button btnSubtract = null!;
    private Button btn1 = null!;
    private Button btn2 = null!;
    private Button btn3 = null!;
    private Button btnAdd = null!;
    private Button btnSign = null!;
    private Button btn0 = null!;
    private Button btnDecimal = null!;
    private Button btnEquals = null!;
    private Button btnPercent = null!;
    private Button btnSquareRoot = null!;
    private Button btnSquare = null!;
    private Button btnReciprocal = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblExpression = new Label();
        txtDisplay = new TextBox();
        tlpKeys = new TableLayoutPanel();
        btnClear = new Button();
        btnClearEntry = new Button();
        btnBackspace = new Button();
        btnDivide = new Button();
        btn7 = new Button();
        btn8 = new Button();
        btn9 = new Button();
        btnMultiply = new Button();
        btn4 = new Button();
        btn5 = new Button();
        btn6 = new Button();
        btnSubtract = new Button();
        btn1 = new Button();
        btn2 = new Button();
        btn3 = new Button();
        btnAdd = new Button();
        btnSign = new Button();
        btn0 = new Button();
        btnDecimal = new Button();
        btnEquals = new Button();
        btnPercent = new Button();
        btnSquareRoot = new Button();
        btnSquare = new Button();
        btnReciprocal = new Button();
        SuspendLayout();

        lblExpression.Name = "lblExpression";
        lblExpression.Location = new Point(15, 9);
        lblExpression.Size = new Size(322, 26);
        lblExpression.TextAlign = ContentAlignment.MiddleRight;

        txtDisplay.Name = "txtDisplay";
        txtDisplay.Location = new Point(15, 39);
        txtDisplay.Size = new Size(322, 53);
        txtDisplay.Text = "0";
        txtDisplay.Font = new Font("Segoe UI", 22F);
        txtDisplay.TextAlign = HorizontalAlignment.Right;
        txtDisplay.ReadOnly = true;
        txtDisplay.TabStop = false;

        tlpKeys.Name = "tlpKeys";
        tlpKeys.Location = new Point(15, 110);
        tlpKeys.Size = new Size(322, 357);
        tlpKeys.ColumnCount = 4;
        tlpKeys.RowCount = 6;
        tlpKeys.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        tlpKeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKeys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
        tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
        tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
        tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
        tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
        tlpKeys.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
        btnClear.Name = "btnClear";
        btnClear.Text = "C";
        btnClear.Dock = DockStyle.Fill;
        btnClear.Margin = new Padding(3);
        btnClear.Font = new Font("Segoe UI", 12F);
        btnClear.Click += btnClear_Click;

        tlpKeys.Controls.Add(btnClear, 0, 0);
        btnClearEntry.Name = "btnClearEntry";
        btnClearEntry.Text = "CE";
        btnClearEntry.Dock = DockStyle.Fill;
        btnClearEntry.Margin = new Padding(3);
        btnClearEntry.Font = new Font("Segoe UI", 12F);
        btnClearEntry.Click += btnClearEntry_Click;

        tlpKeys.Controls.Add(btnClearEntry, 1, 0);
        btnBackspace.Name = "btnBackspace";
        btnBackspace.Text = "←";
        btnBackspace.Dock = DockStyle.Fill;
        btnBackspace.Margin = new Padding(3);
        btnBackspace.Font = new Font("Segoe UI", 12F);
        btnBackspace.Click += btnBackspace_Click;

        tlpKeys.Controls.Add(btnBackspace, 2, 0);
        btnDivide.Name = "btnDivide";
        btnDivide.Text = "÷";
        btnDivide.Dock = DockStyle.Fill;
        btnDivide.Margin = new Padding(3);
        btnDivide.Font = new Font("Segoe UI", 12F);
        btnDivide.Click += Operator_Click;

        tlpKeys.Controls.Add(btnDivide, 3, 0);
        btn7.Name = "btn7";
        btn7.Text = "7";
        btn7.Dock = DockStyle.Fill;
        btn7.Margin = new Padding(3);
        btn7.Font = new Font("Segoe UI", 12F);
        btn7.Click += Digit_Click;

        tlpKeys.Controls.Add(btn7, 0, 1);
        btn8.Name = "btn8";
        btn8.Text = "8";
        btn8.Dock = DockStyle.Fill;
        btn8.Margin = new Padding(3);
        btn8.Font = new Font("Segoe UI", 12F);
        btn8.Click += Digit_Click;

        tlpKeys.Controls.Add(btn8, 1, 1);
        btn9.Name = "btn9";
        btn9.Text = "9";
        btn9.Dock = DockStyle.Fill;
        btn9.Margin = new Padding(3);
        btn9.Font = new Font("Segoe UI", 12F);
        btn9.Click += Digit_Click;

        tlpKeys.Controls.Add(btn9, 2, 1);
        btnMultiply.Name = "btnMultiply";
        btnMultiply.Text = "×";
        btnMultiply.Dock = DockStyle.Fill;
        btnMultiply.Margin = new Padding(3);
        btnMultiply.Font = new Font("Segoe UI", 12F);
        btnMultiply.Click += Operator_Click;

        tlpKeys.Controls.Add(btnMultiply, 3, 1);
        btn4.Name = "btn4";
        btn4.Text = "4";
        btn4.Dock = DockStyle.Fill;
        btn4.Margin = new Padding(3);
        btn4.Font = new Font("Segoe UI", 12F);
        btn4.Click += Digit_Click;

        tlpKeys.Controls.Add(btn4, 0, 2);
        btn5.Name = "btn5";
        btn5.Text = "5";
        btn5.Dock = DockStyle.Fill;
        btn5.Margin = new Padding(3);
        btn5.Font = new Font("Segoe UI", 12F);
        btn5.Click += Digit_Click;

        tlpKeys.Controls.Add(btn5, 1, 2);
        btn6.Name = "btn6";
        btn6.Text = "6";
        btn6.Dock = DockStyle.Fill;
        btn6.Margin = new Padding(3);
        btn6.Font = new Font("Segoe UI", 12F);
        btn6.Click += Digit_Click;

        tlpKeys.Controls.Add(btn6, 2, 2);
        btnSubtract.Name = "btnSubtract";
        btnSubtract.Text = "−";
        btnSubtract.Dock = DockStyle.Fill;
        btnSubtract.Margin = new Padding(3);
        btnSubtract.Font = new Font("Segoe UI", 12F);
        btnSubtract.Click += Operator_Click;

        tlpKeys.Controls.Add(btnSubtract, 3, 2);
        btn1.Name = "btn1";
        btn1.Text = "1";
        btn1.Dock = DockStyle.Fill;
        btn1.Margin = new Padding(3);
        btn1.Font = new Font("Segoe UI", 12F);
        btn1.Click += Digit_Click;

        tlpKeys.Controls.Add(btn1, 0, 3);
        btn2.Name = "btn2";
        btn2.Text = "2";
        btn2.Dock = DockStyle.Fill;
        btn2.Margin = new Padding(3);
        btn2.Font = new Font("Segoe UI", 12F);
        btn2.Click += Digit_Click;

        tlpKeys.Controls.Add(btn2, 1, 3);
        btn3.Name = "btn3";
        btn3.Text = "3";
        btn3.Dock = DockStyle.Fill;
        btn3.Margin = new Padding(3);
        btn3.Font = new Font("Segoe UI", 12F);
        btn3.Click += Digit_Click;

        tlpKeys.Controls.Add(btn3, 2, 3);
        btnAdd.Name = "btnAdd";
        btnAdd.Text = "+";
        btnAdd.Dock = DockStyle.Fill;
        btnAdd.Margin = new Padding(3);
        btnAdd.Font = new Font("Segoe UI", 12F);
        btnAdd.Click += Operator_Click;

        tlpKeys.Controls.Add(btnAdd, 3, 3);
        btnSign.Name = "btnSign";
        btnSign.Text = "±";
        btnSign.Dock = DockStyle.Fill;
        btnSign.Margin = new Padding(3);
        btnSign.Font = new Font("Segoe UI", 12F);
        btnSign.Click += Unary_Click;

        tlpKeys.Controls.Add(btnSign, 0, 4);
        btn0.Name = "btn0";
        btn0.Text = "0";
        btn0.Dock = DockStyle.Fill;
        btn0.Margin = new Padding(3);
        btn0.Font = new Font("Segoe UI", 12F);
        btn0.Click += Digit_Click;

        tlpKeys.Controls.Add(btn0, 1, 4);
        btnDecimal.Name = "btnDecimal";
        btnDecimal.Text = ".";
        btnDecimal.Dock = DockStyle.Fill;
        btnDecimal.Margin = new Padding(3);
        btnDecimal.Font = new Font("Segoe UI", 12F);
        btnDecimal.Click += btnDecimal_Click;

        tlpKeys.Controls.Add(btnDecimal, 2, 4);
        btnEquals.Name = "btnEquals";
        btnEquals.Text = "=";
        btnEquals.Dock = DockStyle.Fill;
        btnEquals.Margin = new Padding(3);
        btnEquals.Font = new Font("Segoe UI", 12F);
        btnEquals.Click += btnEquals_Click;

        tlpKeys.Controls.Add(btnEquals, 3, 4);
        btnPercent.Name = "btnPercent";
        btnPercent.Text = "%";
        btnPercent.Dock = DockStyle.Fill;
        btnPercent.Margin = new Padding(3);
        btnPercent.Font = new Font("Segoe UI", 12F);
        btnPercent.Click += Unary_Click;

        tlpKeys.Controls.Add(btnPercent, 0, 5);
        btnSquareRoot.Name = "btnSquareRoot";
        btnSquareRoot.Text = "√";
        btnSquareRoot.Dock = DockStyle.Fill;
        btnSquareRoot.Margin = new Padding(3);
        btnSquareRoot.Font = new Font("Segoe UI", 12F);
        btnSquareRoot.Click += Unary_Click;

        tlpKeys.Controls.Add(btnSquareRoot, 1, 5);
        btnSquare.Name = "btnSquare";
        btnSquare.Text = "x²";
        btnSquare.Dock = DockStyle.Fill;
        btnSquare.Margin = new Padding(3);
        btnSquare.Font = new Font("Segoe UI", 12F);
        btnSquare.Click += Unary_Click;

        tlpKeys.Controls.Add(btnSquare, 2, 5);
        btnReciprocal.Name = "btnReciprocal";
        btnReciprocal.Text = "1/x";
        btnReciprocal.Dock = DockStyle.Fill;
        btnReciprocal.Margin = new Padding(3);
        btnReciprocal.Font = new Font("Segoe UI", 12F);
        btnReciprocal.Click += Unary_Click;

        tlpKeys.Controls.Add(btnReciprocal, 3, 5);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(353, 484);
        Text = "Lab01-Bai05 - Calculator";
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(lblExpression);
        Controls.Add(txtDisplay);
        Controls.Add(tlpKeys);
        Controls.Add(btnClear);
        Controls.Add(btnClearEntry);
        Controls.Add(btnBackspace);
        Controls.Add(btnDivide);
        Controls.Add(btn7);
        Controls.Add(btn8);
        Controls.Add(btn9);
        Controls.Add(btnMultiply);
        Controls.Add(btn4);
        Controls.Add(btn5);
        Controls.Add(btn6);
        Controls.Add(btnSubtract);
        Controls.Add(btn1);
        Controls.Add(btn2);
        Controls.Add(btn3);
        Controls.Add(btnAdd);
        Controls.Add(btnSign);
        Controls.Add(btn0);
        Controls.Add(btnDecimal);
        Controls.Add(btnEquals);
        Controls.Add(btnPercent);
        Controls.Add(btnSquareRoot);
        Controls.Add(btnSquare);
        Controls.Add(btnReciprocal);
        ResumeLayout(false);
        PerformLayout();
    }
}
