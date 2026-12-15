using Lab05.services;

namespace Lab05.forms;

public partial class Bai01 : ExerciseForm
{
    public Bai01()
    {
        InitializeComponent();
        txtFrom.Text = LabSettings.PrimaryEmail;
        txtTo.Text = LabSettings.TestEmail;
    }

    private async void BtnSend_Click(object? sender, EventArgs e)
    {
        await RunOperationAsync(lblStatus, "Sending…", async token =>
        {
            await SmtpService.SendAsync(txtFrom.Text, txtPassword.Text, txtTo.Text,
                txtSubject.Text, txtBody.Text, token);
            if (IsDisposed || Disposing) return;
            lblStatus.Text = "SMTP server accepted the message. Verify the recipient's inbox.";
            txtPassword.Clear();
            MessageBox.Show(this, lblStatus.Text, "Lab05 – SMTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }
}
