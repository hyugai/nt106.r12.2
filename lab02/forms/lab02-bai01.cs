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

    private async void btnWriteFile_Click(object sender, EventArgs e)
    {
        try
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string outputPath = Path.Combine(desktopPath, "output.txt");

            Console.WriteLine(desktopPath);

            using var sw = new StreamWriter(outputPath);
            await sw.WriteAsync(txtFileContent.Text.ToUpper());

            MessageBox.Show("File's saved to: " + outputPath);
        }
        catch (IOException error)
        {
            MessageBox.Show(error.Message);
        }
    }
}

