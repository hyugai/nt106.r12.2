namespace template.forms;

public partial class Bai03 : Form
{
    public Bai03()
    {
        InitializeComponent();
    }

    private void btnOpenTcpServer_Click(object sender, EventArgs e)
    {
        var server = new TcpServerForm();
        server.Show();

        btnOpenTcpServer.Enabled = false;

        server.FormClosed += (sender, e) =>
        {
            btnOpenTcpServer.Enabled = true;
        };
    }

    private void btnOpenNewTcpClient_Click(object sender, EventArgs e)
    {
        var client = new TcpClientForm();
        client.Show();
    }
}
