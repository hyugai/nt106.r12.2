using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace lab03.forms;

public partial class TcpClientFormBai04 : Form
{
    private TcpClient? client;
    private StreamReader? stReader;
    private StreamWriter? stWriter;

    public TcpClientFormBai04()
    {
        InitializeComponent();

        lvwMessages.View = View.Details;
        lvwMessages.HeaderStyle = ColumnHeaderStyle.None;
        lvwMessages.FullRowSelect = true;

        lvwMessages.Columns.Clear();
        lvwMessages.Columns.Add("Messages", lvwMessages.ClientSize.Width);

        Load += TcpClientFormBai04_Load;
    }

    private async void btnSend_Click(object sender, EventArgs e)
    {
        if (stWriter == null)
        {
            return;
        }

        var chatMessage = new ChatMessage { Name = txtName.Text.Trim(), Message = txtMessage.Text.Trim() };
        var json = JsonSerializer.Serialize(chatMessage);

        try
        {
            await stWriter.WriteLineAsync(json);
            txtMessage.Clear();
        }
        catch (SocketException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
    //
    private async void TcpClientFormBai04_Load(object? sender, EventArgs e)
    {
        try
        {
            await ConnectServerAsync();
            _ = ReceiveMessageAsync();
        }
        catch (SocketException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
    //
    private async Task ReceiveMessageAsync()
    {
        if (stReader == null)
        {
            return;
        }

        while (true)
        {
            var receivedMessage = await stReader.ReadLineAsync();
            if (receivedMessage == null)
            {
                break;
            }

            var chatMessage = JsonSerializer.Deserialize<ChatMessage>(receivedMessage);

            lvwMessages.Items.Add($"{chatMessage.Name}: {chatMessage.Message}");
        }
    }
    //
    private async Task ConnectServerAsync()
    {
        var ip = IPAddress.Parse("127.0.0.1");
        var port = 8080;
        var localEndPoint = new IPEndPoint(ip, port);

        client = new TcpClient();

        await client.ConnectAsync(localEndPoint);

        stReader = new StreamReader(client.GetStream(), Encoding.UTF8);
        stWriter = new StreamWriter(client.GetStream(), Encoding.UTF8)
        {
            AutoFlush = true
        };
    }
}
