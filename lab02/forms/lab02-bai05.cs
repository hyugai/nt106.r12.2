namespace lab02.forms;

public partial class Bai05 : Form
{
    public Bai05()
    {
        InitializeComponent();
    }

    private void lvwFileExplorer_Resize(object sender, EventArgs e)
    {
        chFileName.AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize);
        chFileSize.AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize);
        chFileExtension.AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize);
        chFileCreationDate.AutoResize(ColumnHeaderAutoResizeStyle.HeaderSize);
    }

    private void btnSelectFolder_Click(object sender, EventArgs e)
    {
        using var fbd = new FolderBrowserDialog();

        if (fbd.ShowDialog() == DialogResult.OK)
        {
            var di = new DirectoryInfo(fbd.SelectedPath);
            var fiArr = di.GetFiles();

            foreach (var fi in fiArr)
            {
                var item = new ListViewItem([fi.Name, fi.Length.ToString(), fi.Extension, fi.CreationTime.ToString()]);

                lvwFileExplorer.Items.Add(item);
            }
        }
    }
}
