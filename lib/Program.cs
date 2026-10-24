using System.Text.RegularExpressions;

static int GetPrecedence(string Op)
{
    if (Op == "^") return 4;
    else if (Op == "*" || Op == "/") return 3;
    else if (Op == "+" || Op == "-") return 2;
    else if (Op == "(") return 1;
    else return 0;
}

// remove white spaces
static void InfixToPostfix(string infix, ref Queue<string> postfixStack)
{
    var span = infix.AsSpan();
    var pattern = @"\d+|[()+\-*/]"; // do not need to escape * in []
    var infixStack = new Stack<string>();
    //var postfixStack = new Stack<string>();
    // var postfix = "";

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
                // postfix += infixStack.Pop();
                postfixStack.Enqueue(infixStack.Pop());
            }
            infixStack.Pop();

            continue;
        }

        // digit
        if (subString.All(char.IsDigit))
        {
            // postfix += subString;
            postfixStack.Enqueue(subString);

            continue;
        }

        // operator
        while (infixStack.Count > 0 && GetPrecedence(infixStack.Peek()) >= GetPrecedence(subString))
        {
            //postfix += infixStack.Pop();
            postfixStack.Enqueue(infixStack.Pop());
        }

        infixStack.Push(subString);
    }

    while (infixStack.Count != 0)
    {
        // postfix += infixStack.Pop();
        postfixStack.Enqueue(infixStack.Pop());
    }

}

static int CalculatePostfix(ref Queue<string> postfix)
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

var postfixQueue = new Queue<string>();
InfixToPostfix("(12 -4)* (5 - 2)", ref postfixQueue);
Console.WriteLine(CalculatePostfix(ref postfixQueue));

//while (postfixQueue.Count != 0)
//{
//    Console.Write(postfixQueue.Dequeue() + " ");
//}
//Console.WriteLine();
