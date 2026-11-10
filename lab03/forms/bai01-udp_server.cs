using System.Net.Sockets;
using System.Text;

namespace lab03.forms;

public partial class UdpServerForm : Form
{
    private readonly CancellationTokenSource shutdown = new();
    private UdpClient? server;

    public UdpServerForm()
    {
        InitializeComponent();
    }

    private async void btnListen_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out var port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Enter a port between 1 and 65535.");
            return;
        }

        btnListen.Enabled = false;
        var token = shutdown.Token;

        try
        {
            server = new UdpClient(port);

            while (!token.IsCancellationRequested)
            {
                var result = await server.ReceiveAsync(token);
                if (token.IsCancellationRequested || IsDisposed || Disposing)
                    break;

                var message = Encoding.UTF8.GetString(result.Buffer);
                txtReceivedMessages.Text += $"{result.RemoteEndPoint.Address}: {message}" + Environment.NewLine;
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException) when (token.IsCancellationRequested)
        {
        }
        catch (SocketException ex)
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                MessageBox.Show($"Could not receive messages: {ex.Message}");
        }
        finally
        {
            server?.Dispose();
            server = null;

            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                btnListen.Enabled = true;
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel)
            return;

        shutdown.Cancel();
        server?.Dispose();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        shutdown.Dispose();
        base.OnFormClosed(e);
    }
}
