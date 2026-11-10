namespace lab03.forms;

public partial class Menu : Form
{
    public Menu()
    {
        InitializeComponent();
    }

    private void AttachChildForm(Form childForm)
    {
        foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
        {
            if (form == this)
                continue;

            form.Close();
        }
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;

        pnlContent.Controls.Clear();
        pnlContent.Controls.Add(childForm);

        childForm.Show();
    }

    private void btnBai01_Click(object sender, EventArgs e)
    {
        AttachChildForm(new Bai01());
    }

    private void btnBai02_Click(object sender, EventArgs e)
    {
        AttachChildForm(new Bai02());
    }

    private void btnBai03_Click(object sender, EventArgs e)
    {
        AttachChildForm(new Bai03());
    }

    private void btnBai04_Click(object sender, EventArgs e)
    {
        AttachChildForm(new Bai04());
    }
}
