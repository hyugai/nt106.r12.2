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

        btnSend.Enabled = false;

        // ListView settings
        lvwMessages.View = View.Details;
        lvwMessages.HeaderStyle = ColumnHeaderStyle.None;
        lvwMessages.FullRowSelect = true;
        lvwMessages.Columns.Clear();
        lvwMessages.Columns.Add("Messages", lvwMessages.ClientSize.Width);

        // Connect automatically when Form loads
        Load += TcpClientFormBai04_Load;
    }

    // Send message
    private async void btnSend_Click(object sender, EventArgs e)
    {
        if (stWriter == null)
            return;

        var name = txtName.Text.Trim();
        var message = txtMessage.Text.Trim();

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(message))
            return;

        var chatMessage = new ChatMessage
        {
            Name = name,
            Message = message
        };
        var json = JsonSerializer.Serialize(chatMessage);

        btnSend.Enabled = false;

        try
        {
            await stWriter.WriteLineAsync(json);

            if (IsDisposed || Disposing)
                return;

            txtMessage.Clear();
        }
        catch (IOException ex)
        {
            if (!IsDisposed && !Disposing)
                MessageBox.Show(ex.Message);

            CloseConnection();
        }
        catch (ObjectDisposedException)
        {
            CloseConnection();
        }
        finally
        {
            if (!IsDisposed && !Disposing)
                btnSend.Enabled = stWriter != null;
        }
    }
    //
    private async void TcpClientFormBai04_Load(object? sender, EventArgs e)
    {
        try
        {
            await ConnectServerAsync();

            if (IsDisposed || Disposing)
            {
                CloseConnection();
                return;
            }

            btnSend.Enabled = true;

            // Start receiving messages
            _ = ReceiveMessageAsync();
        }
        catch (SocketException ex)
        {
            if (!IsDisposed && !Disposing)
                MessageBox.Show(ex.Message);

            CloseConnection();
        }
        catch (ObjectDisposedException)
        {
            CloseConnection();
        }
    }

    // Receive messages from server
    private async Task ReceiveMessageAsync()
    {
        if (stReader == null)
            return;

        try
        {
            while (true)
            {
                var receivedMessage = await stReader.ReadLineAsync();

                if (receivedMessage == null)
                    break;

                try
                {
                    var chatMessage =
                        JsonSerializer.Deserialize<ChatMessage>(receivedMessage);

                    if (chatMessage == null)
                        continue;

                    if (!IsDisposed && !Disposing)
                    {
                        lvwMessages.Items.Add(
                            $"{chatMessage.Name}: {chatMessage.Message}"
                        );
                    }
                }
                catch (JsonException ex)
                {
                    if (!IsDisposed && !Disposing)
                        MessageBox.Show(ex.Message);
                }
            }
        }
        catch (IOException ex)
        {
            if (!IsDisposed && !Disposing)
                MessageBox.Show(ex.Message);
        }
        catch (ObjectDisposedException)
        {
            // Connection closed
        }
        finally
        {
            CloseConnection();

            if (!IsDisposed && !Disposing)
                btnSend.Enabled = false;
        }
    }
    // 
    private async Task ConnectServerAsync()
    {
        var ip = IPAddress.Parse("127.0.0.1");
        var port = 8080;
        var remoteEndPoint = new IPEndPoint(ip, port);

        client = new TcpClient();

        await client.ConnectAsync(remoteEndPoint);

        var stream = client.GetStream();

        stReader = new StreamReader(stream, Encoding.UTF8);
        stWriter = new StreamWriter(
            stream,
            new UTF8Encoding(false),
            leaveOpen: true
        )
        {
            AutoFlush = true
        };
    }
    //
    private void CloseConnection()
    {
        client?.Dispose();

        client = null;
        stReader = null;
        stWriter = null;
    }
    //
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        CloseConnection();

        base.OnFormClosing(e);
    }
}

