using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace lab03.forms;

public partial class TcpClientFormBai04 : Form
{
    private readonly CancellationTokenSource shutdown = new();
    private TcpClient? client;
    private StreamReader? stReader;
    private StreamWriter? stWriter;

    public TcpClientFormBai04()
    {
        InitializeComponent();

        btnSend.Enabled = false;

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
        var token = shutdown.Token;

        try
        {
            await stWriter.WriteLineAsync(json.AsMemory(), token);

            if (token.IsCancellationRequested || IsDisposed || Disposing)
                return;

            txtMessage.Clear();
        }
        catch (IOException ex)
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                MessageBox.Show(ex.Message);

            CloseConnection();
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException)
        {
            CloseConnection();
        }
        finally
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                btnSend.Enabled = stWriter != null;
        }
    }

    private async void TcpClientFormBai04_Load(object? sender, EventArgs e)
    {
        var token = shutdown.Token;
        try
        {
            await ConnectServerAsync(token);

            if (token.IsCancellationRequested || IsDisposed || Disposing)
            {
                CloseConnection();
                return;
            }

            btnSend.Enabled = true;

            _ = ReceiveMessageAsync(token);
        }
        catch (SocketException ex)
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                MessageBox.Show(ex.Message);

            CloseConnection();
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException)
        {
            CloseConnection();
        }
    }

    private async Task ReceiveMessageAsync(CancellationToken token)
    {
        var reader = stReader;
        if (reader == null)
            return;

        try
        {
            while (!token.IsCancellationRequested)
            {
                var receivedMessage = await reader.ReadLineAsync(token);

                if (receivedMessage == null || token.IsCancellationRequested)
                    break;

                try
                {
                    var chatMessage =
                        JsonSerializer.Deserialize<ChatMessage>(receivedMessage);

                    if (chatMessage == null)
                        continue;

                    if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                    {
                        lvwMessages.Items.Add(
                            $"{chatMessage.Name}: {chatMessage.Message}"
                        );
                    }
                }
                catch (JsonException ex)
                {
                    if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                        MessageBox.Show(ex.Message);
                }
            }
        }
        catch (IOException ex)
        {
            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                MessageBox.Show(ex.Message);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (ObjectDisposedException)
        {
        }
        finally
        {
            CloseConnection();

            if (!token.IsCancellationRequested && !IsDisposed && !Disposing)
                btnSend.Enabled = false;
        }
    }

    private async Task ConnectServerAsync(CancellationToken token)
    {
        var ip = IPAddress.Parse("127.0.0.1");
        var port = 8080;
        var remoteEndPoint = new IPEndPoint(ip, port);

        var connection = new TcpClient();
        client = connection;

        await connection.ConnectAsync(remoteEndPoint, token);
        token.ThrowIfCancellationRequested();

        var stream = connection.GetStream();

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

    private void CloseConnection()
    {
        client?.Dispose();

        client = null;
        stReader = null;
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
