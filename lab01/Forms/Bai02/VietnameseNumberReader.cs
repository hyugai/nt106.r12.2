using System.Windows.Forms;
using System.Text;

namespace Lab01.Forms.Bai02;

// Reads non-negative integers with up to 10 decimal digits.
internal static class VietnameseNumberReader
{
    private static readonly string[] Digits =
    {
        "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín"
    };

    private static readonly string[] Scales = { "", "nghìn", "triệu", "tỷ" };

    internal static string Read(long number)
    {
        if (number == 0) return "Không";
        if (number < 0 || number > 9_999_999_999L)
            throw new ArgumentOutOfRangeException(nameof(number));

        var groups = new List<int>();
        while (number > 0)
        {
            groups.Add((int)(number % 1000));
            number /= 1000;
        }

        var parts = new List<string>();
        bool hasPreviousNonZeroGroup = false;
        for (int i = groups.Count - 1; i >= 0; i--)
        {
            if (groups[i] == 0) continue;
            string spoken = ReadGroup(groups[i], hasPreviousNonZeroGroup);
            if (Scales[i].Length > 0) spoken += " " + Scales[i];
            parts.Add(spoken);
            hasPreviousNonZeroGroup = true;
        }

        string result = string.Join(" ", parts);
        return char.ToUpperInvariant(result[0]) + result[1..];
    }

    private static string ReadGroup(int group, bool hasPreviousGroup)
    {
        int hundreds = group / 100;
        int tens = (group / 10) % 10;
        int ones = group % 10;
        var words = new List<string>();

        if (hundreds > 0)
        {
            words.Add(Digits[hundreds]);
            words.Add("trăm");
        }
        else if (hasPreviousGroup)
        {
            words.Add("không trăm");
        }

        if (tens >= 2)
        {
            words.Add(Digits[tens]);
            words.Add("mươi");
            if (ones == 1) words.Add("mốt");
            else if (ones == 5) words.Add("lăm");
            else if (ones == 4) words.Add("tư");
            else if (ones > 0) words.Add(Digits[ones]);
        }
        else if (tens == 1)
        {
            words.Add("mười");
            if (ones == 5) words.Add("lăm");
            else if (ones > 0) words.Add(Digits[ones]);
        }
        else if (ones > 0)
        {
            if (hundreds > 0 || hasPreviousGroup) words.Add("lẻ");
            words.Add(Digits[ones]);
        }

        return string.Join(" ", words);
    }
}
