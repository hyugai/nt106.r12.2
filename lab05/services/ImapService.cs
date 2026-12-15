using Lab05.models;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;

namespace Lab05.services;

internal static class ImapService
{
    public static async Task<InboxSnapshot> LoadInboxAsync(string email, string password,
        CancellationToken cancellationToken)
    {
        var address = LabSettings.ValidateAddress(email, "Email");
        LabSettings.ValidatePassword(password);
        using var client = new ImapClient();
        await client.ConnectAsync(LabSettings.Host, LabSettings.ImapPort,
            SecureSocketOptions.None, cancellationToken).ConfigureAwait(false);
        await client.AuthenticateAsync(address.Address, password, cancellationToken).ConfigureAwait(false);
        var inbox = client.Inbox;
        int? recent = null;
        try
        {
            await inbox.StatusAsync(StatusItems.Recent, cancellationToken).ConfigureAwait(false);
            recent = inbox.Recent;
        }
        catch (NotSupportedException) { /* Some servers do not expose RECENT. */ }
        catch (ImapCommandException) { /* RECENT is optional on newer servers. */ }

        await inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken).ConfigureAwait(false);
        // UIDs are stable within the current mailbox; avoid shifting sequence numbers.
        var uids = await inbox.SearchAsync(SearchQuery.All, cancellationToken).ConfigureAwait(false);
        var messages = new List<EmailItem>();
        foreach (var uid in uids.Reverse())
        {
            var message = await inbox.GetMessageAsync(uid, cancellationToken).ConfigureAwait(false);
            // Never execute or render untrusted HTML. Show its source as plain text if needed.
            var body = message.TextBody ?? (message.HtmlBody is { } html
                ? "[HTML source]\r\n" + html : "[No text body]");
            messages.Add(new EmailItem(message.Subject ?? "(No subject)",
                message.From.ToString(), message.Date, body));
        }
        await client.DisconnectAsync(true, cancellationToken).ConfigureAwait(false);
        return new InboxSnapshot(messages.Count, recent, messages);
    }
}
