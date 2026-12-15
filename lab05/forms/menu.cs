namespace Lab05.forms;

public partial class Menu : Form
{
    public Menu()
    {
        InitializeComponent();
        AttachChildForm(new Bai01());
    }

    private void AttachChildForm(Form childForm)
    {
        if (pnlContent.Controls.OfType<ExerciseForm>().Any(form => form.IsBusy))
        {
            childForm.Dispose();
            MessageBox.Show(this, "An email operation is in progress.", "Lab05");
            return;
        }
        foreach (Control control in pnlContent.Controls.Cast<Control>().ToArray())
            control.Dispose();
        pnlContent.Controls.Clear();
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(childForm);
        childForm.Show();
    }

    private void BtnBai01_Click(object? sender, EventArgs e) => AttachChildForm(new Bai01());
    private void BtnBai02_Click(object? sender, EventArgs e) => AttachChildForm(new Bai02());
    private void BtnBai03_Click(object? sender, EventArgs e) => AttachChildForm(new Bai03());
}
