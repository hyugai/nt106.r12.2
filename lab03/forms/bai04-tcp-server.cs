using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace lab03.forms;

public partial class TcpServerFormBai04 : Form
{
    private TcpListener? listener;
    readonly List<TcpClient> connectedClients = [];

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
                connectedClients.Add(client);

                lvwReceivedMessages.Items.Add($"New client connected from {client.Client.RemoteEndPoint}");

                // fire-and-forget ~ can continue to next iteration
                _ = HandleClientAsync(client);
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
        foreach (var client in connectedClients)
        {
            using var stWriter = new StreamWriter(client.GetStream(), new UTF8Encoding(false), leaveOpen: true)
            {
                AutoFlush = true
            };

            await stWriter.WriteLineAsync(message);
        }
    }
    //
    private async Task HandleClientAsync(TcpClient client)
    {
        try
        {
            using (client)
            using (var stReader = new StreamReader(client.GetStream(), Encoding.UTF8))
            {
                while (true)
                {
                    var receivedMessage = await stReader.ReadLineAsync();
                    if (receivedMessage == null)
                    {
                        break;
                    }

                    var chatMessage = JsonSerializer.Deserialize<ChatMessage>(receivedMessage);

                    lvwReceivedMessages.Items.Add($"{client.Client.RemoteEndPoint}: {chatMessage.Name}: {chatMessage.Message}");

                    await BroadcastMessageAsync(receivedMessage);
                }
            }
        }
        finally
        {
            connectedClients.Remove(client);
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
