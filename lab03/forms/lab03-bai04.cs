namespace lab03.forms;

public partial class Bai04 : Form
{
    public Bai04()
    {
        InitializeComponent();
    }

    private void btnOpenTcpServer_Click(object sender, EventArgs e)
    {
        var server = new TcpServerFormBai04();
        server.Show();

        btnOpenTcpServer.Enabled = false;

        server.FormClosed += (sender, e) =>
        {
            btnOpenTcpServer.Enabled = true;
        };
    }

    private void btnOpenNewTcpClient_Click(object sender, EventArgs e)
    {
        var client = new TcpClientFormBai04();
        client.Show();
    }
}
