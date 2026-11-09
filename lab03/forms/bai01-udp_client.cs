using System.Net.Sockets;
using System.Text;

namespace template.forms;

public partial class UdpClientForm : Form
{
    public UdpClientForm()
    {
        InitializeComponent();
    }

    private async void btnSendMessage_Click(object sender, EventArgs e)
    {
        using var client = new UdpClient();

        var message = Encoding.UTF8.GetBytes(txtMessage.Text);

        var port = int.Parse(txtPort.Text);

        await client.SendAsync(message, message.Length, txtIpRemoteHost.Text, port);

        txtMessage.Clear();
    }
}

