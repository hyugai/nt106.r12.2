namespace template.forms;

public partial class Menu : Form
{
    // initializer
    public Menu()
    {
        InitializeComponent();
    }

    // attach child form to content panel
    private void AttachChildForm(Form childForm)
    {
        childForm.TopLevel = false; // form is embeded in panel
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;

        pnlContent.Controls.Clear(); // clear current controls of panel (controls of panel, another child form)
        pnlContent.Controls.Add(childForm); // set panel's controls to child's one

        childForm.Show();
    }

    // open Bai01 form
    private void BtnBai01_Click(object sender, EventArgs e)
    {
        AttachChildForm(new Bai01());
    }

    // open Bai02 form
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
