using Lab05.services;

namespace Lab05.forms;

public partial class Bai03 : ExerciseForm
{
    public Bai03()
    {
        InitializeComponent();
        txtEmail.Text = LabSettings.PrimaryEmail;
        SetLoggedIn(false);
    }

    private void SetLoggedIn(bool loggedIn)
    {
        txtEmail.Enabled = txtPassword.Enabled = btnLogin.Enabled = !loggedIn;
        btnRefresh.Enabled = btnLogout.Enabled = tabs.Enabled = loggedIn;
        lblFrom.Text = loggedIn ? "From: " + txtEmail.Text.Trim() : "From: —";
        if (loggedIn && string.IsNullOrWhiteSpace(txtTo.Text))
            txtTo.Text = LabSettings.TestEmail;
        if (!loggedIn)
        {
            listEmails.Items.Clear();
            txtPreview.Clear();
            lblCounts.Text = "Total: —    Recent: —";
            txtTo.Clear(); txtSubject.Clear(); txtBody.Clear();
            tabs.SelectedIndex = 0;
        }
    }

    private async Task LoadAsync()
    {
        await RunOperationAsync(lblStatus, "Loading inbox…", async token =>
        {
            var snapshot = await ImapService.LoadInboxAsync(txtEmail.Text, txtPassword.Text, token);
            if (IsDisposed || Disposing) return;
            InboxView.Display(listEmails, txtPreview, lblCounts, snapshot);
            SetLoggedIn(true);
            lblStatus.Text = "Inbox loaded. Select a message or open Compose.";
        });
    }
    private async void BtnLogin_Click(object? sender, EventArgs e) => await LoadAsync();
    private async void BtnRefresh_Click(object? sender, EventArgs e) => await LoadAsync();
    private void BtnLogout_Click(object? sender, EventArgs e)
    {
        txtPassword.Clear();
        SetLoggedIn(false);
        lblStatus.Text = "Logged out.";
    }
    private void ListEmails_SelectedIndexChanged(object? sender, EventArgs e) => InboxView.ShowSelected(listEmails, txtPreview);

    private async void BtnSend_Click(object? sender, EventArgs e)
    {
        await RunOperationAsync(lblStatus, "Sending…", async token =>
        {
            await SmtpService.SendAsync(txtEmail.Text, txtPassword.Text, txtTo.Text,
                txtSubject.Text, txtBody.Text, token);
            if (IsDisposed || Disposing) return;
            txtSubject.Clear(); txtBody.Clear();
            lblStatus.Text = "SMTP server accepted the message. Verify the recipient's inbox.";
            MessageBox.Show(this, lblStatus.Text, "Lab05 – SMTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }
}
