using System.Windows.Forms;
using System.Globalization;

namespace Lab01.Forms.Bai05;

public partial class Lab01_Bai05 : Form
{
    private decimal _accumulator;
    private string? _pendingOperator;
    private bool _beginNewNumber = true;
    private bool _hasError;

    private static string DecimalSeparator =>
        CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

    public Lab01_Bai05()
    {
        InitializeComponent();
        btnDecimal.Text = DecimalSeparator;
    }

    private void Digit_Click(object? sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (_hasError) ResetAll();

        string digit = button.Text;
        if (_beginNewNumber || txtDisplay.Text == "0")
        {
            txtDisplay.Text = digit;
            _beginNewNumber = false;
        }
        else if (txtDisplay.Text.Length < 28)
        {
            txtDisplay.Text += digit;
        }
    }

    private void btnDecimal_Click(object? sender, EventArgs e)
    {
        if (_hasError) ResetAll();
        if (_beginNewNumber)
        {
            txtDisplay.Text = "0" + DecimalSeparator;
            _beginNewNumber = false;
        }
        else if (!txtDisplay.Text.Contains(DecimalSeparator))
        {
            txtDisplay.Text += DecimalSeparator;
        }
    }

    private void Operator_Click(object? sender, EventArgs e)
    {
        if (_hasError || sender is not Button button || !TryDisplayedValue(out decimal value)) return;

        if (_pendingOperator is not null && !_beginNewNumber)
        {
            if (!TryCalculate(_accumulator, value, _pendingOperator, out decimal result)) return;
            _accumulator = result;
            ShowValue(result);
        }
        else if (_pendingOperator is null)
        {
            _accumulator = value;
        }

        _pendingOperator = button.Text;
        _beginNewNumber = true;
        lblExpression.Text = $"{Format(_accumulator)} {_pendingOperator}";
    }

    private void btnEquals_Click(object? sender, EventArgs e)
    {
        if (_hasError || _pendingOperator is null || _beginNewNumber ||
            !TryDisplayedValue(out decimal right)) return;

        string operation = _pendingOperator;
        decimal left = _accumulator;
        if (!TryCalculate(left, right, operation, out decimal result)) return;

        lblExpression.Text = $"{Format(left)} {operation} {Format(right)} =";
        _pendingOperator = null;
        ShowValue(result);
        _beginNewNumber = true;
    }

    private void btnClear_Click(object? sender, EventArgs e) => ResetAll();

    private void btnClearEntry_Click(object? sender, EventArgs e)
    {
        if (_hasError) { ResetAll(); return; }
        txtDisplay.Text = "0";
        _beginNewNumber = true;
    }

    private void btnBackspace_Click(object? sender, EventArgs e)
    {
        if (_hasError) { ResetAll(); return; }
        if (_beginNewNumber) return;

        string old = txtDisplay.Text;
        txtDisplay.Text = old.Length <= 1 ? "0" : old[..^1];
        if (txtDisplay.Text is "" or "-") txtDisplay.Text = "0";
    }

    private void Unary_Click(object? sender, EventArgs e)
    {
        if (_hasError || sender is not Button button ||
            !TryDisplayedValue(out decimal value)) return;

        try
        {
            decimal result = button.Text switch
            {
                "±" => -value,
                "%" => value / 100m,
                "x²" => value * value,
                "√" when value >= 0 => (decimal)Math.Sqrt((double)value),
                "1/x" when value != 0 => 1m / value,
                _ => throw new ArithmeticException("Invalid operation (or division by zero).")
            };
            ShowValue(result);
            // A unary operation on the second operand still permits pressing =.
            _beginNewNumber = _pendingOperator is null;
        }
        catch (Exception ex) when (ex is OverflowException or ArithmeticException)
        {
            ShowError("Invalid calculation");
        }
    }

    private bool TryCalculate(decimal left, decimal right, string operation, out decimal result)
    {
        try
        {
            result = operation switch
            {
                "+" => left + right,
                "−" => left - right,
                "×" => left * right,
                "÷" when right != 0 => left / right,
                _ => throw new ArithmeticException("Invalid operation or division by zero.")
            };
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or ArithmeticException)
        {
            result = 0;
            ShowError("Cannot divide by zero or result is too large");
            return false;
        }
    }

    private bool TryDisplayedValue(out decimal value) =>
        decimal.TryParse(txtDisplay.Text, NumberStyles.Number,
            CultureInfo.CurrentCulture, out value);

    private static string Format(decimal value) =>
        value.ToString("G29", CultureInfo.CurrentCulture);

    private void ShowValue(decimal value) => txtDisplay.Text = Format(value);

    private void ShowError(string message)
    {
        txtDisplay.Text = "Error";
        lblExpression.Text = message;
        _pendingOperator = null;
        _beginNewNumber = true;
        _hasError = true;
    }

    private void ResetAll()
    {
        _accumulator = 0;
        _pendingOperator = null;
        _beginNewNumber = true;
        _hasError = false;
        txtDisplay.Text = "0";
        lblExpression.Text = "";
    }
}
