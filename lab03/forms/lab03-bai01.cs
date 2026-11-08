namespace template.forms;

public partial class Bai01 : Form
{
    public Bai01()
    {
        InitializeComponent();
    }

    private void btnUdpServer_Click(object sender, EventArgs e)
    {
        var server = new UdpServerForm();
        server.Show();
    }

    private void btnUdpClient_Click(object sender, EventArgs e)
    {
        var client = new UdpClientForm();
        client.Show();
    }
}
