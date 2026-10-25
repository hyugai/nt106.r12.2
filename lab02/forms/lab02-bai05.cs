namespace lab02.forms;

public partial class Bai05 : Form
{
    public Bai05()
    {
        InitializeComponent();
    }

    private void lvwFileExplorer_Resize(object sender, EventArgs e)
    {
        chFileName.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent);
        chFileSize.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent);
        chFileExtension.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent);
        chFileCreationDate.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent);
    }
}
