using System.Net;
using System.Net.Sockets;
using System.Text;

namespace template.forms;

public partial class TcpClientForm : Form
{
    private TcpClient? client;
    private StreamWriter? stWriter;

    public TcpClientForm()
    {
        InitializeComponent();
    }

    private async void btnSendMessage_Click(object sender, EventArgs e)
    {
        btnSendMessage.Enabled = false;

        if (stWriter == null)
        {
            return;
        }

        try
        {
            await stWriter.WriteLineAsync(txtMessage.Text);

            txtMessage.Clear();

            btnSendMessage.Enabled = true;
        }
        catch (SocketException ex)
        {
            MessageBox.Show(ex.Message);
        }
        catch (IOException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        btnConnect.Enabled = false;

        var ip = IPAddress.Parse("127.0.0.1");
        var port = 8080;
        var localEndPoint = new IPEndPoint(ip, port);

        client = new TcpClient();

        try
        {
            await client.ConnectAsync(localEndPoint);

            var st = client.GetStream();

            stWriter = new StreamWriter(st, Encoding.ASCII)
            {
                AutoFlush = true
            };
        }
        catch (SocketException ex)
        {
            MessageBox.Show(ex.Message);

            client?.Dispose();
            client = null;

            btnConnect.Enabled = true;
        }
    }
}

