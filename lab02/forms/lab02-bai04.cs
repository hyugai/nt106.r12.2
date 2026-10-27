using System.Text.Json;

namespace lab02.forms;


public partial class Bai04 : Form
{
    public Bai04()
    {
        InitializeComponent();
    }

    private readonly List<Student> studentsList = [];

    private void btnAddStudent_Click(object sender, EventArgs e)
    {
        var trimmedMSSV = txtMSSV.Text.Trim();
        var trimmedName = txtName.Text.Trim();
        var trimmedPhoneNumber = txtPhoneNumber.Text.Trim();
        var parsedMathScore = float.Parse(txtMathScore.Text.Trim());
        var parsedLiteratureScore = float.Parse(txtLiteratureScore.Text.Trim());

        //
        var studentInfo = new Student(
                trimmedMSSV,
                trimmedName,
                trimmedPhoneNumber,
                parsedMathScore,
                parsedLiteratureScore,
                0
        );
        studentsList.Add(studentInfo);

        //
        txtContent.AppendText(
                $"{trimmedMSSV + Environment.NewLine}" +
                $"{trimmedName + Environment.NewLine}" +
                $"{trimmedPhoneNumber + Environment.NewLine}" +
                $"{parsedMathScore + Environment.NewLine}" +
                $"{parsedLiteratureScore + Environment.NewLine}"
        );

        //
        txtMSSV.Clear();
        txtName.Clear();
        txtPhoneNumber.Clear();
        txtMathScore.Clear();
        txtLiteratureScore.Clear();

        //
        txtMSSV.Focus();
    }

    private void btnSaveInput_Click(object sender, EventArgs e)
    {
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string inputPath = Path.Combine(desktopPath, "input.txt");

        try
        {
            string json = JsonSerializer.Serialize(
                studentsList);

            File.WriteAllText(inputPath, json);

            MessageBox.Show($"Saved input file:\n{inputPath}");
        }
        catch (IOException ex)
        {
            MessageBox.Show($"File error: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show($"Access denied: {ex.Message}");
        }
    }

    private void btnReadFile_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog();
        if (ofd.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        var inputJson = File.ReadAllText(ofd.FileName);

        //
        var loadedStudents = JsonSerializer.Deserialize<List<Student>>(inputJson) ?? [];
        studentsList.Clear();
        studentsList.AddRange(loadedStudents);

        //
        foreach (var stu in studentsList)
        {
            stu.CalcAvgScore();
        }

        //
        var json = JsonSerializer.Serialize(studentsList);

        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string outputPath = Path.Combine(desktopPath, "output.txt");

        File.WriteAllText(outputPath, json);

        //
        txtContent.Clear();
        foreach (var stu in studentsList)
        {
            txtContent.AppendText(
                    $"{stu.MSSV + Environment.NewLine}" +
                    $"{stu.HoTen + Environment.NewLine}" +
                    $"{stu.DienThoai + Environment.NewLine}" +
                    $"{stu.DiemToan + Environment.NewLine}" +
                    $"{stu.DiemVan + Environment.NewLine}" +
                    $"{stu.DTB + Environment.NewLine}"
            );
        }

        MessageBox.Show($"output.txt saved to: {outputPath}");
    }
}
