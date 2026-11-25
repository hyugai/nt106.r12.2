namespace lab04.forms;

public partial class Bai02 : Form
{
    private readonly CancellationTokenSource lifetime = new();

    public Bai02()
    {
        InitializeComponent();
        Disposed += (_, _) =>
        {
            lifetime.Cancel();
            lifetime.Dispose();
        };
    }

    private async void BtnDownload_Click(object? sender, EventArgs e)
    {
        if (!WebAddress.TryParse(txtUrl.Text, out Uri? address))
        {
            lblStatus.Text = WebAddress.InvalidAddressMessage;
            txtUrl.Focus();
            return;
        }

        string? destination = HtmlFile.ChooseDestination(this);
        if (destination is null)
            return;

        CancellationToken cancellationToken = lifetime.Token;
        btnDownload.Enabled = false;
        lblStatus.Text = "Đang tải HTML…";
        try
        {
            HtmlResponse response = await HtmlClient.GetAsync(address, cancellationToken);
            await HtmlFile.SaveAsync(destination, response.Bytes, cancellationToken);
            if (!IsDisposed)
            {
                txtDestination.Text = destination;
                txtSource.Text = response.Source;
                lblStatus.Text = "Đã lưu tệp HTML.";
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException
            or IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            if (!IsDisposed)
                lblStatus.Text = ex is OperationCanceledException ? "Yêu cầu đã hết thời gian chờ." : ex.Message;
        }
        finally
        {
            if (!IsDisposed)
                btnDownload.Enabled = true;
        }
    }
}
