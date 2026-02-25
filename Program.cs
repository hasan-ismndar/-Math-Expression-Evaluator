using System.Data;

public interface IOperation
{
    int Precedence { get; }
    int Excecute(int left, int right);
}


public class AddOperation : IOperation
{
    public int Precedence => 0;
    public int Excecute(int left, int right) => left + right;
}

public class MultiplyOperation : IOperation
{
    public int Precedence => 1;
    public int Excecute(int left, int right) => left * right;
}
public class DivisionOperation : IOperation
{
    public int Precedence => 1;
    public int Excecute(int left, int right) => left / right;
}


public class SubtractOperation : IOperation
{
    public int Precedence => 0;
    public int Excecute(int left, int right) => left - right;
}



public static class OperatorFactory
{
    private static readonly Dictionary<string, IOperation> _operators = new()
    {
        { "+", new AddOperation() },
        { "-", new SubtractOperation() },
        { "*", new MultiplyOperation() },
        { "/", new DivisionOperation() }
    };

    public static bool IsOperator(string symbol) => _operators.ContainsKey(symbol);
    public static IOperation GetOperation(string symbol) => _operators[symbol];
}
public enum TokenType { Number, Operator, LeftBracket, RightBracket }
public record Token(string Value, TokenType Type);
class ShuntingYard(IEnumerable<Token> tokens)
{
    private IEnumerable<Token> Tokens { get; } = tokens;

    public IEnumerable<Token> ConvertToRNP()
    {
        IEnumerable<Token> result = [];
        Queue<Token> output = new();
        Stack<Token> stack = new();
        foreach (var symbol in Tokens)
        {
            if (symbol.Type == TokenType.Number)
            {
                output.Enqueue(symbol);
            }
            else if (symbol.Type == TokenType.Operator)
            {
                while (stack.Count > 0 && stack.Peek().Type == TokenType.Operator)
                {
                    var top = OperatorFactory.GetOperation(stack.Peek().Value);
                    var current = OperatorFactory.GetOperation(symbol.Value);
                    if (top.Precedence <= current.Precedence) break;
                    output.Enqueue(stack.Pop());
                }
                stack.Push(symbol);
            }
            else if (symbol.Type == TokenType.LeftBracket)
            {
                stack.Push(symbol);
            }
            else if (symbol.Type == TokenType.RightBracket)
            {
                bool good = false;
                while (stack.Count > 0)
                {
                    if (stack.Peek().Type == TokenType.LeftBracket)
                    {
                        good = true;
                        stack.Pop();
                        break;
                    }
                    output.Enqueue(stack.Pop());
                }
                if (!good)
                {
                    throw new InvalidExpressionException();
                }
            }
        }
        while (stack.Count > 0) output.Enqueue(stack.Pop());
        while (output.Count > 0)
        {
            result = [.. result, output.Dequeue()];
        }
        return result;
    }
}
public class EvaluateRNP(IEnumerable<Token> tokens)
{
    private readonly IEnumerable<Token> Tokens = tokens;
    public int Result()
    {
        Stack<int> numbers = [];

        foreach (var symbol in Tokens)
        {
            if (symbol.Type == TokenType.Number)
            {
                numbers.Push(int.Parse(symbol.Value));
            }
            else
            {
                int right = numbers.Pop();
                int left = numbers.Pop();
                int result = OperatorFactory.GetOperation(symbol.Value).Excecute(left, right);
                numbers.Push(result);
            }
        }
        return numbers.Pop();
    }
}

public static class Program
{

    public static void Main(string[] args)
    {
        string[] stringTokens = ["4", "+", "18", "/", "(", "9", "-", "3", ")"];
        var tokens = stringTokens.Select(v => new Token(v, v switch
        {
            "(" => TokenType.LeftBracket,
            ")" => TokenType.RightBracket,
            "+" or "-" or "*" or "/" => TokenType.Operator,
            _ => TokenType.Number
        }));
        var rpnTokens = new ShuntingYard(tokens).ConvertToRNP();
        int result = new EvaluateRNP(rpnTokens).Result();
        Console.WriteLine(result);



    }
}