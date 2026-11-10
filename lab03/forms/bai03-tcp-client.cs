using System.Net;
using System.Net.Sockets;
using System.Text;

namespace lab03.forms;

public partial class TcpClientForm : Form
{
    private readonly CancellationTokenSource shutdown = new();
    private TcpClient? client;
    private StreamWriter? stWriter;

    public TcpClientForm()
    {
        InitializeComponent();
        btnSendMessage.Enabled = false;
    }

    private async void btnSendMessage_Click(object sender, EventArgs e)
    {
        if (stWriter == null)
            return;

        btnSendMessage.Enabled = false;
        var token = shutdown.Token;

        try
        {
            await stWriter.WriteLineAsync(txtMessage.Text.AsMemory(), token);

            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                txtMessage.Clear();
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException) when (token.IsCancellationRequested)
        {
        }
        catch (IOException ex)
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                MessageBox.Show($"Connection lost: {ex.Message}");

            CloseConnection();
        }
        finally
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
            {
                btnSendMessage.Enabled = stWriter != null;
                btnConnect.Enabled = client == null;
            }
        }
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        btnConnect.Enabled = false;
        var token = shutdown.Token;
        var connection = new TcpClient();
        client = connection;

        try
        {
            await connection.ConnectAsync(IPAddress.Loopback, 8080, token);
            if (token.IsCancellationRequested || IsDisposed || Disposing)
                return;

            stWriter = new StreamWriter(connection.GetStream(), new UTF8Encoding(false))
            {
                AutoFlush = true
            };
            btnSendMessage.Enabled = true;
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
                MessageBox.Show($"Could not connect: {ex.Message}");

            CloseConnection();
        }
        finally
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                btnConnect.Enabled = client == null;
        }
    }

    private void CloseConnection()
    {
        client?.Dispose();
        client = null;
        stWriter = null;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel)
            return;

        shutdown.Cancel();
        CloseConnection();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        shutdown.Dispose();
        base.OnFormClosed(e);
    }
}
