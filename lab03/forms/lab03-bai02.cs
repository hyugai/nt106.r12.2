using System.Net;
using System.Net.Sockets;
using System.Text;

namespace template.forms;

public partial class Bai02 : Form
{
    public Bai02()
    {
        InitializeComponent();

        lvwReceivedMessages.Columns.Clear();
        lvwReceivedMessages.Columns.Add("Messages", -2);
    }

    private async void btnListen_Click(object sender, EventArgs e)
    {
        btnListen.Enabled = false;

        // server socket
        using var serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        // endpoint
        var ipAddress = IPAddress.Parse("127.0.0.1");
        var port = 8080;
        var ipEndPoint = new IPEndPoint(ipAddress, port);

        try
        {
            // bind socket to endpoint
            serverSocket.Bind(ipEndPoint);
            serverSocket.Listen(-1);

            lvwReceivedMessages.Items.Add($"Telnet running on {ipEndPoint}");

            // handler
            using var handler = await serverSocket.AcceptAsync();

            var buffer = new byte[1024];
            var message = new StringBuilder();

            // receive incoming messages as bytes one by one
            while (true)
            {
                // load message to buffer (binary)
                var numBytesReceived = await handler.ReceiveAsync(buffer, SocketFlags.None);
                if (numBytesReceived == 0)
                {
                    break;
                }

                // decode bytes
                var receivedMessages = Encoding.ASCII.GetString(buffer, 0, numBytesReceived);

                // assemble
                foreach (var c in receivedMessages)
                {
                    if (c == '\n')
                    {
                        var completeMessage = message.ToString().TrimEnd('\r');
                        if (!string.IsNullOrWhiteSpace(completeMessage))
                        {
                            lvwReceivedMessages.Items.Add(completeMessage);

                            // close socket
                            if (completeMessage.Equals("exit", StringComparison.OrdinalIgnoreCase))
                            {
                                return;
                            }

                            message.Clear();
                        }
                    }
                    else
                    {
                        message.Append(c);
                    }
                }
            }
        }
        catch (SocketException ex)
        {
            MessageBox.Show(ex.Message);
        }
        finally
        {
            serverSocket.Close();

            btnListen.Enabled = true;
        }
    }
}

