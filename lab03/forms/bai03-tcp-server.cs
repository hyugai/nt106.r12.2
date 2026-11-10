using System.Net;
using System.Net.Sockets;
using System.Text;

namespace template.forms;

public partial class TcpServerForm : Form
{
    public TcpServerForm()
    {
        InitializeComponent();

        lvwReceivedMessages.Columns.Clear();
        lvwReceivedMessages.Columns.Add("Messages", -2);
    }

    private async void btnListen_Click(object sender, EventArgs e)
    {
        btnListen.Enabled = false;

        // endpoint
        var ip = IPAddress.Parse("127.0.0.1");
        var port = 8080;
        var localEndPoint = new IPEndPoint(ip, port);

        // listen on endpoint
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();

        try
        {
            // establish connection
            using var client = await listener.AcceptTcpClientAsync();

            lvwReceivedMessages.Items.Add($"Server running on {localEndPoint}");

            // continuously updated stream
            using var stream = client.GetStream();
            using var stReader = new StreamReader(stream, Encoding.ASCII);

            while (true)
            {
                var message = await stReader.ReadLineAsync();
                if (message == null)
                {
                    break;
                }

                lvwReceivedMessages.Items.Add(message);
            }
        }
        catch (SocketException ex)
        {
            MessageBox.Show(ex.Message);
        }
        catch (IOException ex)
        {
            MessageBox.Show(ex.Message);
        }
        finally
        {
            listener.Stop();
            btnListen.Enabled = true;
        }
    }
}

