using System.Net;
using System.Net.Mail;
using System.Text;

namespace Lab05.services;

internal static class SmtpService
{
    public static async Task SendAsync(string from, string password, string to,
        string subject, string body, CancellationToken cancellationToken)
    {
        var sender = LabSettings.ValidateAddress(from, "From");
        var recipient = LabSettings.ValidateAddress(to, "To");
        LabSettings.ValidatePassword(password);
        if (string.IsNullOrWhiteSpace(subject) || subject.Contains('\r') || subject.Contains('\n'))
            throw new ArgumentException("Enter a non-empty, single-line subject.");
        if (string.IsNullOrWhiteSpace(body))
            throw new ArgumentException("Email body is required.");

        using var message = new MailMessage(sender, recipient)
        {
            Subject = subject.Trim(), Body = body,
            SubjectEncoding = Encoding.UTF8, BodyEncoding = Encoding.UTF8,
            IsBodyHtml = false
        };
        using var smtp = new SmtpClient(LabSettings.Host, LabSettings.SmtpPort)
        {
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(sender.Address, password),
            EnableSsl = false // Only for the isolated loopback lab.
        };
        await smtp.SendMailAsync(message, cancellationToken).ConfigureAwait(false);
    }
}
