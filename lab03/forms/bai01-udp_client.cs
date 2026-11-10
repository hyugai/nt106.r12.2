using System.Net;
using System.Net.Sockets;
using System.Text;

namespace lab03.forms;

public partial class UdpClientForm : Form
{
    public UdpClientForm()
    {
        InitializeComponent();
    }

    private async void btnSendMessage_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out var port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Enter a port between 1 and 65535.");
            return;
        }

        if (!IPAddress.TryParse(txtIpRemoteHost.Text.Trim(), out var address))
        {
            MessageBox.Show("Enter a valid IP address.");
            return;
        }

        btnSendMessage.Enabled = false;

        try
        {
            using var client = new UdpClient(address.AddressFamily);
            var message = Encoding.UTF8.GetBytes(txtMessage.Text);
            await client.SendAsync(message, new IPEndPoint(address, port));

            if (!IsDisposed && !Disposing)
                txtMessage.Clear();
        }
        catch (SocketException ex)
        {
            if (!IsDisposed && !Disposing)
                MessageBox.Show($"Could not send message: {ex.Message}");
        }
        finally
        {
            if (!IsDisposed && !Disposing)
                btnSendMessage.Enabled = true;
        }
    }
}
