using Lab05.services;

namespace Lab05.forms;

public partial class Bai02 : ExerciseForm
{
    public Bai02()
    {
        InitializeComponent();
        txtEmail.Text = LabSettings.TestEmail;
        SetLoggedIn(false);
    }

    private void SetLoggedIn(bool loggedIn)
    {
        txtEmail.Enabled = txtPassword.Enabled = btnLogin.Enabled = !loggedIn;
        btnRefresh.Enabled = btnLogout.Enabled = loggedIn;
        if (!loggedIn)
        {
            listEmails.Items.Clear();
            txtPreview.Clear();
            lblCounts.Text = "Total: —    Recent: —";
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
            lblStatus.Text = "Inbox loaded. Select a message to read it.";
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
}
