using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace lab03.forms;

public partial class TcpServerFormBai04 : Form
{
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
        //
        StartListener();
        if (listener == null)
        {
            return;
        }

        //
        try
        {
            while (true)
            {
                // can continue to next iteration without disposing the connection
                var client = await listener.AcceptTcpClientAsync();
                var session = new ClientSession(client);
                connectedClients.Add(session);

                lvwReceivedMessages.Items.Add($"New client connected from {client.Client.RemoteEndPoint}");

                // fire-and-forget ~ can continue to next iteration
                _ = HandleClientAsync(session);
            }
        }
        catch (SocketException ex)
        {
            MessageBox.Show(ex.Message);
        }
        finally
        {
            btnListen.Enabled = true;
        }
    }
    //
    private async Task BroadcastMessageAsync(string message)
    {
        foreach (var session in connectedClients.ToArray())
        {
            try
            {
                await session.SendAsync(message);
            }
            catch (IOException)
            {
                // Client may have disconnected
            }
            catch (ObjectDisposedException)
            {
                // Client already closed
            }
        }
    }
    //
    private async Task HandleClientAsync(ClientSession session)
    {
        var client = session.Client;
        var remoteEndPoint = client.Client.RemoteEndPoint;

        try
        {
            using var stReader = new StreamReader(
                client.GetStream(),
                Encoding.UTF8,
                leaveOpen: true
            );

            while (true)
            {
                var receivedMessage = await stReader.ReadLineAsync();

                if (receivedMessage == null)
                    break;

                ChatMessage? chatMessage;

                try
                {
                    chatMessage =
                        JsonSerializer.Deserialize<ChatMessage>(receivedMessage);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (chatMessage == null)
                    continue;

                lvwReceivedMessages.Items.Add(
                    $"{remoteEndPoint}: {chatMessage.Name}: {chatMessage.Message}"
                );

                await BroadcastMessageAsync(receivedMessage);
            }
        }
        catch (IOException ex)
        {
            if (!IsDisposed && !Disposing)
            {
                lvwReceivedMessages.Items.Add(
                    $"Client error: {ex.Message}"
                );
            }
        }
        catch (ObjectDisposedException)
        {
            // Connection closed
        }
        finally
        {
            connectedClients.Remove(session);

            session.Client.Dispose();
            session.Writer.Dispose();
            session.WriteLock.Dispose();

            if (!IsDisposed && !Disposing)
            {
                lvwReceivedMessages.Items.Add(
                    $"Client disconnected: {remoteEndPoint}"
                );
            }
        }
    }
    //
    private void StartListener()
    {
        btnListen.Enabled = false;

        var ip = IPAddress.Parse("127.0.0.1");
        var port = 8080;
        var localEndPoint = new IPEndPoint(ip, port);

        listener = new TcpListener(localEndPoint);
        listener.Start();
    }
}
