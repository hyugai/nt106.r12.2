using System.Text.RegularExpressions;

namespace lab02.forms;

public partial class Bai02 : Form
{
    public Bai02()
    {
        InitializeComponent();
    }

    [GeneratedRegex(@"\b\w+\b")]
    private static partial Regex WordCounter();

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
            int lineCount = 0, wordCount = 0, charCount = 0;

            while ((line = await sr.ReadLineAsync()) != null)
            {
                txtFileContent.Text += line + Environment.NewLine;

                lineCount++;
                wordCount += WordCounter().Count(line);
                charCount += line.Trim().Length; // remove trailing char
            }

            txtFileName.Text += ofd.SafeFileName;
            txtUrl.Text += ofd.FileName;
            txtLineCount.Text += lineCount;
            txtWordCount.Text += wordCount;
            txtCharCount.Text += charCount;
        }
        catch (IOException error)
        {
            MessageBox.Show(error.Message);
        }
    }
}
