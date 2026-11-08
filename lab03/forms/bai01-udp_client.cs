using System.Net.Sockets;

namespace template.forms;

public partial class UdpClientForm : Form
{
    public UdpClientForm()
    {
        InitializeComponent();
    }

    private void btnSendMessage_Click(object sender, EventArgs e)
    {
        using var client = new UdpClient();
        CheckInvalidIpRemoteHost();
    }

    private void CheckInvalidIpRemoteHost()
    {
        if (txtIpRemoteHost.ToString().Trim() == "")
        {
            MessageBox.Show("Invalid IP!");
        }
    }
}

