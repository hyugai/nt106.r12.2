using System.Net.Mail;

namespace Lab05.services;

internal static class LabSettings
{
    public const string Host = "127.0.0.1";
    public const int SmtpPort = 25;
    public const int ImapPort = 143;
    public const string Domain = "legiahuy25520692.nt106";
    public const string PrimaryEmail = "huy@" + Domain;
    public const string TestEmail = "test@" + Domain;

    // This lab intentionally communicates only with the local mail server.
    public static MailAddress ValidateAddress(string value, string field)
    {
        value = value.Trim();
        if (!MailAddress.TryCreate(value, out var address) ||
            !string.Equals(value, address.Address, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(address.Host, Domain, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"{field}: enter a valid address ending in @{Domain}.");
        return address;
    }

    public static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password is required.");
    }
}
