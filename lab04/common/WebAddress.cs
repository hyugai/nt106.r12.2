namespace lab04;

using System.Diagnostics.CodeAnalysis;

internal static class WebAddress
{
    public const string InvalidAddressMessage = "Nhập địa chỉ đầy đủ bắt đầu bằng http:// hoặc https://.";

    public static bool TryParse(string input, [NotNullWhen(true)] out Uri? address)
    {
        if (Uri.TryCreate(input.Trim(), UriKind.Absolute, out address) &&
            (address.Scheme is "http" or "https") && address.Host.Length > 0)
        {
            return true;
        }

        address = null;
        return false;
    }
}
