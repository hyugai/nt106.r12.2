using System.Windows.Forms;
namespace Lab01.Forms.Bai02;

public partial class Lab01_Bai02 : Form
{
    public Lab01_Bai02() => InitializeComponent();

    private void btnRead_Click(object? sender, EventArgs e)
    {
        string input = txtNumber.Text.Trim();
        if (input.Length is < 1 or > 10 ||
            !input.All(c => c >= '0' && c <= '9') ||
            !long.TryParse(input, out long number))
        {
            txtResult.Clear();
            MessageBox.Show(this, "Enter an integer with 1 to 10 digits (0-9 only).",
                            "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        txtResult.Text = VietnameseNumberReader.Read(number);
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtNumber.Clear();
        txtResult.Clear();
        txtNumber.Focus();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
