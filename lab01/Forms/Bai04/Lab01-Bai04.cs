using System.Windows.Forms;
using System.Numerics;
using System.Text;

namespace Lab01.Forms.Bai04;

public partial class Lab01_Bai04 : Form
{
    // Practical input limit keeps large results manageable in a WinForms TextBox.
    private const int MaxInput = 500;

    public Lab01_Bai04() => InitializeComponent();

    private void btnCalculate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtA.Text, out int a) ||
            !int.TryParse(txtB.Text, out int b) ||
            a < 0 || b < 0 || a > MaxInput || b > MaxInput)
        {
            txtResults.Clear();
            MessageBox.Show(this, $"Enter integers A and B between 0 and {MaxInput}.",
                            "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        BigInteger factorialA = Factorial(a);
        BigInteger factorialB = Factorial(b);
        BigInteger sumA = (BigInteger)a * (a + 1) / 2;
        BigInteger sumB = (BigInteger)b * (b + 1) / 2;

        BigInteger power = BigInteger.One;
        BigInteger sumPowers = BigInteger.Zero;
        for (int exponent = 1; exponent <= b; exponent++)
        {
            power *= a;
            sumPowers += power;
        }

        var result = new StringBuilder();
        result.AppendLine($"A! = {factorialA}");
        result.AppendLine();
        result.AppendLine($"B! = {factorialB}");
        result.AppendLine();
        result.AppendLine($"S1 = 1 + ... + A = {sumA}");
        result.AppendLine($"S2 = 1 + ... + B = {sumB}");
        result.AppendLine($"S3 = A^1 + A^2 + ... + A^B = {sumPowers}");
        txtResults.Text = result.ToString();
    }

    private static BigInteger Factorial(int value)
    {
        BigInteger result = BigInteger.One;
        for (int i = 2; i <= value; i++) result *= i;
        return result;
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtA.Clear();
        txtB.Clear();
        txtResults.Clear();
        txtA.Focus();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
