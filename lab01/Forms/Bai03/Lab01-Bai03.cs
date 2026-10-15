using System.Windows.Forms;
using System.Globalization;

namespace Lab01.Forms.Bai03;

public partial class Lab01_Bai03 : Form
{
    // Historical fixed exchange rates specified in the 2018-2019 lab handout.
    // Each amount represents VND per one unit of the named currency.
    private static readonly Dictionary<string, decimal> VndPerUnit = new()
    {
        ["USD"] = 22_772m,
        ["EUR"] = 28_132m,
        ["GBP"] = 31_538m,
        ["SGD"] = 17_286m,
        ["JPY"] = 214m,
        ["VND"] = 1m,
    };

    public Lab01_Bai03()
    {
        InitializeComponent();
        cboFrom.SelectedItem = "USD";
        cboTo.SelectedItem = "VND";
    }

    private void btnConvert_Click(object? sender, EventArgs e)
    {
        if (!decimal.TryParse(txtAmount.Text, NumberStyles.Number,
            CultureInfo.CurrentCulture, out decimal amount) || amount < 0)
        {
            txtConverted.Clear();
            MessageBox.Show(this, "Enter a valid non-negative amount.", "Invalid input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string? from = cboFrom.SelectedItem as string;
        string? to = cboTo.SelectedItem as string;
        if (from is null || to is null) return;

        try
        {
            decimal converted = amount * VndPerUnit[from] / VndPerUnit[to];
            decimal oneUnit = VndPerUnit[from] / VndPerUnit[to];
            txtConverted.Text = converted.ToString(to == "VND" ? "N0" : "N4",
                                                   CultureInfo.CurrentCulture);
            lblRate.Text = $"1 {from} = {oneUnit:N4} {to} (lab's fixed rates)";
        }
        catch (OverflowException)
        {
            MessageBox.Show(this, "The amount is too large.", "Overflow",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtAmount.Clear();
        txtConverted.Clear();
        lblRate.Text = "Rates from the assignment, not live market rates.";
        cboFrom.SelectedItem = "USD";
        cboTo.SelectedItem = "VND";
        txtAmount.Focus();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
