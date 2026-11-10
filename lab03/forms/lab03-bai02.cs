using System.Net;
using System.Net.Sockets;
using System.Text;

namespace lab03.forms;

public partial class Bai02 : Form
{
    private readonly CancellationTokenSource shutdown = new();
    private Socket? serverSocket;
    private Socket? handler;

    public Bai02()
    {
        InitializeComponent();

        lvwReceivedMessages.Columns.Clear();
        lvwReceivedMessages.Columns.Add("Messages", -2);
    }

    private async void btnListen_Click(object sender, EventArgs e)
    {
        btnListen.Enabled = false;

        var token = shutdown.Token;
        var ipAddress = IPAddress.Parse("127.0.0.1");
        var port = 8080;
        var ipEndPoint = new IPEndPoint(ipAddress, port);

        try
        {
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            serverSocket.Bind(ipEndPoint);
            serverSocket.Listen(-1);

            lvwReceivedMessages.Items.Add($"Telnet running on {ipEndPoint}");

            handler = await serverSocket.AcceptAsync(token);
            if (token.IsCancellationRequested || IsDisposed || Disposing)
                return;

            var buffer = new byte[1024];
            var message = new StringBuilder();

            while (!token.IsCancellationRequested)
            {
                var numBytesReceived = await handler.ReceiveAsync(buffer.AsMemory(), SocketFlags.None, token);
                if (numBytesReceived == 0 || token.IsCancellationRequested || IsDisposed || Disposing)
                {
                    break;
                }

                var receivedMessages = Encoding.ASCII.GetString(buffer, 0, numBytesReceived);

                foreach (var c in receivedMessages)
                {
                    if (c == '\n')
                    {
                        var completeMessage = message.ToString().TrimEnd('\r');
                        message.Clear();
                        if (!string.IsNullOrWhiteSpace(completeMessage))
                        {
                            lvwReceivedMessages.Items.Add(completeMessage);

                            if (completeMessage.Equals("exit", StringComparison.OrdinalIgnoreCase))
                            {
                                return;
                            }
                        }
                    }
                    else
                    {
                        message.Append(c);
                    }
                }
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
                MessageBox.Show(ex.Message);
        }
        finally
        {
            handler?.Dispose();
            handler = null;
            serverSocket?.Dispose();
            serverSocket = null;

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
        handler?.Dispose();
        serverSocket?.Dispose();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        shutdown.Dispose();
        base.OnFormClosed(e);
    }
}
