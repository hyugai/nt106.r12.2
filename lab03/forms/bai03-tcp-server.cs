using System.Net;
using System.Net.Sockets;
using System.Text;

namespace lab03.forms;

public partial class TcpServerForm : Form
{
    private readonly CancellationTokenSource shutdown = new();
    private TcpListener? listener;
    private TcpClient? client;

    public TcpServerForm()
    {
        InitializeComponent();
        lvwReceivedMessages.Columns.Clear();
        lvwReceivedMessages.Columns.Add("Messages", -2);
    }

    private async void btnListen_Click(object sender, EventArgs e)
    {
        btnListen.Enabled = false;
        var token = shutdown.Token;

        try
        {
            listener = new TcpListener(IPAddress.Any, 8080);
            listener.Start();
            lvwReceivedMessages.Items.Add($"Server running on {listener.LocalEndpoint}");

            client = await listener.AcceptTcpClientAsync(token);
            if (token.IsCancellationRequested || IsDisposed || Disposing)
                return;

            using var reader = new StreamReader(client.GetStream(), Encoding.UTF8);
            while (!token.IsCancellationRequested)
            {
                var message = await reader.ReadLineAsync(token);
                if (message == null || token.IsCancellationRequested || IsDisposed || Disposing)
                    break;

                lvwReceivedMessages.Items.Add(message);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException) when (token.IsCancellationRequested)
        {
        }
        catch (Exception ex) when (ex is SocketException or IOException)
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                MessageBox.Show($"Server error: {ex.Message}");
        }
        finally
        {
            client?.Dispose();
            client = null;
            listener?.Stop();
            listener = null;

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
        listener?.Stop();
        client?.Dispose();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        shutdown.Dispose();
        base.OnFormClosed(e);
    }
}
