namespace lab04.forms;

public partial class Bai01 : Form
{
    private readonly CancellationTokenSource lifetime = new();

    public Bai01()
    {
        InitializeComponent();
        Disposed += (_, _) =>
        {
            lifetime.Cancel();
            lifetime.Dispose();
        };
    }

    private async void BtnGet_Click(object? sender, EventArgs e)
    {
        if (!WebAddress.TryParse(txtUrl.Text, out Uri? address))
        {
            lblStatus.Text = WebAddress.InvalidAddressMessage;
            txtUrl.Focus();
            return;
        }

        CancellationToken cancellationToken = lifetime.Token;
        btnGet.Enabled = false;
        txtSource.Clear();
        lblStatus.Text = "Đang tải HTML…";
        try
        {
            HtmlResponse response = await HtmlClient.GetAsync(address, cancellationToken);
            if (!IsDisposed)
            {
                txtSource.Text = response.Source;
                lblStatus.Text = "Đã tải HTML.";
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or InvalidOperationException)
        {
            if (!IsDisposed)
                lblStatus.Text = ex is OperationCanceledException ? "Yêu cầu đã hết thời gian chờ." : ex.Message;
        }
        finally
        {
            if (!IsDisposed)
                btnGet.Enabled = true;
        }
    }
}
