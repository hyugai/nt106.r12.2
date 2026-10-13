using System.Windows.Forms;
using System.Globalization;

namespace Lab01.Forms.Bai01;

public partial class Lab01_Bai01 : Form
{
    public Lab01_Bai01() => InitializeComponent();

    private void btnFind_Click(object? sender, EventArgs e)
    {
        var style = NumberStyles.Number;
        var culture = CultureInfo.CurrentCulture;

        if (!decimal.TryParse(txtNumber1.Text, style, culture, out decimal a) ||
            !decimal.TryParse(txtNumber2.Text, style, culture, out decimal b) ||
            !decimal.TryParse(txtNumber3.Text, style, culture, out decimal c))
        {
            txtLargest.Clear();
            txtSmallest.Clear();
            MessageBox.Show(this, "Enter three valid numbers.", "Invalid input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        txtLargest.Text = Math.Max(a, Math.Max(b, c)).ToString(culture);
        txtSmallest.Text = Math.Min(a, Math.Min(b, c)).ToString(culture);
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtNumber1.Clear();
        txtNumber2.Clear();
        txtNumber3.Clear();
        txtLargest.Clear();
        txtSmallest.Clear();
        txtNumber1.Focus();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
