using System.Text.RegularExpressions;

namespace lab02.forms;

public partial class Bai03 : Form
{
    public Bai03()
    {
        InitializeComponent();
    }

    // ==========================================
    //  FORM FUNCTIONS
    // ==========================================
    private async void btnReadFile_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog();
        if (ofd.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var sr = new StreamReader(ofd.FileName);
            string? line;

            while ((line = await sr.ReadLineAsync()) != null)
            {
                txtFileContent.Text += line + Environment.NewLine;
            }
        }
        catch (IOException error)
        {
            MessageBox.Show(error.Message);
        }
    }

    private async void btnWriteFile_Click(object sender, EventArgs e)
    {
        try
        {
            var lines = new List<string>();

            foreach (var line in txtFileContent.Lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue; // the ending character (\r\n) may appear to a new line

                var postfixQueue = new Queue<string>();
                InfixToPostfix(line, ref postfixQueue);

                lines.Add(line + $" = {CalculatePostfix(ref postfixQueue)}");
            }

            txtFileContent.Lines = lines.ToArray();

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string outputPath = Path.Combine(desktopPath, "output.txt");

            using var sw = new StreamWriter(outputPath);
            await sw.WriteAsync(txtFileContent.Text.ToUpper());

            MessageBox.Show("File's saved to: " + outputPath);
        }
        catch (IOException error)
        {
            MessageBox.Show(error.Message);
        }
    }

    // ==========================================
    //  HELPER FUNCTIONS
    // ==========================================
    private static int GetPrecedence(string Op)
    {
        if (Op == "^") return 4;
        else if (Op == "*" || Op == "/") return 3;
        else if (Op == "+" || Op == "-") return 2;
        else if (Op == "(") return 1;
        else return 0;
    }

    private static void InfixToPostfix(string infix, ref Queue<string> postfixQueue)
    {
        var span = infix.AsSpan();
        var pattern = @"\d+|[()+\-*/]"; // do not need to escape * in []
        var infixStack = new Stack<string>();

        foreach (var match in Regex.EnumerateMatches(span, pattern))
        {
            var subString = span.Slice(match.Index, match.Length).ToString();

            // parentheses
            if (subString == "(")
            {
                infixStack.Push(subString);
                continue;
            }

            if (subString == ")")
            {
                while (infixStack.Peek() != "(")
                {
                    postfixQueue.Enqueue(infixStack.Pop());
                }
                infixStack.Pop();

                continue;
            }

            // digit
            if (subString.All(char.IsDigit))
            {
                postfixQueue.Enqueue(subString);

                continue;
            }

            // operator
            while (infixStack.Count > 0 && GetPrecedence(infixStack.Peek()) >= GetPrecedence(subString))
            {
                postfixQueue.Enqueue(infixStack.Pop());
            }

            infixStack.Push(subString);
        }

        while (infixStack.Count != 0)
        {
            postfixQueue.Enqueue(infixStack.Pop());
        }

    }

    private static int CalculatePostfix(ref Queue<string> postfix)
    {
        var resStack = new Stack<int>();
        var operatorPattern = @"[+\-*/]";

        while (postfix.Count != 0)
        {
            var e = postfix.Dequeue();

            if (Regex.IsMatch(e, operatorPattern))
            {
                var rightOperand = resStack.Pop();
                var leftOperand = resStack.Pop();

                if (e == "+") resStack.Push(leftOperand + rightOperand);
                else if (e == "-") resStack.Push(leftOperand - rightOperand);
                else if (e == "*") resStack.Push(leftOperand * rightOperand);
                else resStack.Push(leftOperand / rightOperand);
            }
            else
            {
                resStack.Push(int.Parse(e));
            }
        }

        return resStack.Pop();
    }
}
