using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace lab03.forms;

public partial class TcpServerFormBai04 : Form
{
    private readonly CancellationTokenSource shutdown = new();
    private TcpListener? listener;
    private readonly List<ClientSession> connectedClients = [];

    public TcpServerFormBai04()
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
            listener = new TcpListener(IPAddress.Loopback, 8080);
            listener.Start();

            while (!token.IsCancellationRequested)
            {
                var client = await listener.AcceptTcpClientAsync(token);
                if (token.IsCancellationRequested || IsDisposed || Disposing)
                {
                    client.Dispose();
                    break;
                }

                var session = new ClientSession(client);
                connectedClients.Add(session);
                lvwReceivedMessages.Items.Add($"New client connected from {client.Client.RemoteEndPoint}");
                _ = HandleClientAsync(session, token);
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
                MessageBox.Show($"Server error: {ex.Message}");
        }
        finally
        {
            listener?.Stop();
            listener = null;

            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                btnListen.Enabled = true;
        }
    }

    private async Task BroadcastMessageAsync(string message, CancellationToken token)
    {
        foreach (var session in connectedClients.ToArray())
        {
            token.ThrowIfCancellationRequested();
            try
            {
                await session.SendAsync(message, token);
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException)
            {
                session.Close();
            }
        }
    }

    private async Task HandleClientAsync(ClientSession session, CancellationToken token)
    {
        var remoteEndPoint = session.Client.Client.RemoteEndPoint;

        try
        {
            using var reader = new StreamReader(session.Client.GetStream(), Encoding.UTF8, leaveOpen: true);
            while (!token.IsCancellationRequested)
            {
                var receivedMessage = await reader.ReadLineAsync(token);
                if (receivedMessage == null || token.IsCancellationRequested || IsDisposed || Disposing)
                    break;

                ChatMessage? chatMessage;
                try
                {
                    chatMessage = JsonSerializer.Deserialize<ChatMessage>(receivedMessage);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (chatMessage == null || string.IsNullOrWhiteSpace(chatMessage.Name) ||
                    string.IsNullOrWhiteSpace(chatMessage.Message))
                    continue;

                lvwReceivedMessages.Items.Add(
                    $"{remoteEndPoint}: {chatMessage.Name}: {chatMessage.Message}");
                await BroadcastMessageAsync(receivedMessage, token);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException)
        {
        }
        catch (IOException ex)
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                lvwReceivedMessages.Items.Add($"Client error: {ex.Message}");
        }
        finally
        {
            connectedClients.Remove(session);
            await session.DisposeAsync();

            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                lvwReceivedMessages.Items.Add($"Client disconnected: {remoteEndPoint}");
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel)
            return;

        shutdown.Cancel();
        listener?.Stop();
        foreach (var session in connectedClients.ToArray())
            session.Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        shutdown.Dispose();
        base.OnFormClosed(e);
    }
}
