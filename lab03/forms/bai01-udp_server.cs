using System.Net.Sockets;
using System.Text;

namespace template.forms;

public partial class UdpServerForm : Form
{
    public UdpServerForm()
    {
        InitializeComponent();
    }

    private async void btnListen_Click(object sender, EventArgs e)
    {
        var listeningPort = int.Parse(txtPort.Text);

        using var server = new UdpClient(listeningPort);

        while (true)
        {
            try
            {
                var result = await server.ReceiveAsync();

                var remoteIpHost = result.RemoteEndPoint.Address;
                var message = Encoding.UTF8.GetString(result.Buffer);

                txtReceivedMessages.Text += $"{remoteIpHost}: {message}" + Environment.NewLine;
            }
            catch (SocketException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

