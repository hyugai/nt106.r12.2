namespace lab02.forms;

public partial class Bai01 : Form
{
    public Bai01()
    {
        InitializeComponent();
    }

    private async void btnReadFile_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog();
        if (ofd.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var sr = new StreamReader(ofd.FileName);
            string? line;

            while ((line = await sr.ReadLineAsync()) != null)
            {
                txtFileContent.Text += line + Environment.NewLine;
            }
        }
        catch (IOException error)
        {
            MessageBox.Show(error.Message);
        }
    }

    private void btnWriteFile_Click(object sender, EventArgs e)
    {

    }
}

