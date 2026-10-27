using System.Globalization;

namespace lab02.forms;

public class Student
{
    public string MSSV { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string DienThoai { get; set; } = "";

    public float DiemToan { get; set; }
    public float DiemVan { get; set; }
    public float DTB { get; set; }

    public Student()
    {
    }

    public Student(
        string MSSV,
        string HoTen,
        string DienThoai,
        float DiemToan,
        float DiemVan,
        float DTB)
    {
        this.MSSV = MSSV;
        this.HoTen = HoTen;
        this.DienThoai = DienThoai;
        this.DiemToan = DiemToan;
        this.DiemVan = DiemVan;
        this.DTB = DTB;
    }

    public static bool TryParseScore(string input, out float score)
    {
        return float.TryParse(
            input.Trim().Replace(',', '.'),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out score
        ) && !float.IsNaN(score)
          && !float.IsInfinity(score)
          && score >= 0
          && score <= 10;
    }

    public void CalcAvgScore()
    {
        DTB = (DiemToan + DiemVan) / 2;
    }
}
