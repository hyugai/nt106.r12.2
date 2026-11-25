namespace lab04.forms;

public partial class Menu : Form
{
    public Menu()
    {
        InitializeComponent();
    }

    private void AttachChildForm(Form childForm)
    {
        if (pnlContent.Controls.Count > 0)
            pnlContent.Controls[0].Dispose();

        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;

        pnlContent.Controls.Add(childForm);
        childForm.Show();
    }

    private void BtnBai01_Click(object sender, EventArgs e)
    {
        AttachChildForm(new Bai01());
    }

    private void BtnBai02_Click(object sender, EventArgs e)
    {
        AttachChildForm(new Bai02());
    }

    private void BtnBai03_Click(object sender, EventArgs e)
    {
        new Bai03().Show(this);
    }
}
