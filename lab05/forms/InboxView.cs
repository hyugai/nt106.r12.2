using Lab05.models;

namespace Lab05.forms;

internal static class InboxView
{
    public static void Display(ListView list, TextBox preview, Label counts, InboxSnapshot snapshot)
    {
        list.BeginUpdate();
        try
        {
            list.Items.Clear();
            preview.Clear();
            foreach (var message in snapshot.Messages)
            {
                var item = new ListViewItem(message.Subject) { Tag = message };
                item.SubItems.Add(message.From);
                item.SubItems.Add(message.Date == DateTimeOffset.MinValue ? "(Unknown)" :
                    message.Date.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));
                list.Items.Add(item);
            }
            counts.Text = $"Total: {snapshot.Total}    Recent: {snapshot.Recent?.ToString() ?? "N/A"}";
        }
        finally { list.EndUpdate(); }
    }

    public static void ShowSelected(ListView list, TextBox preview)
    {
        preview.Text = list.SelectedItems.Count == 1 && list.SelectedItems[0].Tag is EmailItem message
            ? $"Subject: {message.Subject}\r\nFrom: {message.From}\r\nDate: {message.Date:dd/MM/yyyy HH:mm zzz}\r\n\r\n{message.Body}"
            : string.Empty;
    }
}
