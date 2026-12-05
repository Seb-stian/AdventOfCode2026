using AOC.Shared;

// Read input operations
string[] buttons = Input.GetEmbeddedResourceAsString("input.txt").Trim().Split(' ');
Operation[] operations = new Operation[buttons.Length];
for (int i = 0; i < buttons.Length; i++)
{
    operations[i] = Operation.Parse(buttons[i].AsSpan()[1..^1]);
}

// Part 1
HashSet<int> numbers = [0];
SearchNumbers(numbers, 0, operations, depth: 3);
Console.WriteLine($"Sum: {numbers.Sum()}");

// Part 2
numbers = [0];
SearchNumbersUnbound(numbers, 0, operations);
Console.WriteLine($"Unbound Sum: {numbers.Sum()}");

static void SearchNumbers(HashSet<int> numbers, Display display, ReadOnlySpan<Operation> operations, int depth)
{
    foreach (Operation operation in operations)
    {
        Display modified = operation.Apply(display);
        numbers.Add(modified.IntegerValue);
        if (depth > 1)
        {
            SearchNumbers(numbers, modified, operations, depth - 1);
        }
    }
}

static void SearchNumbersUnbound(HashSet<int> numbers, Display display, ReadOnlySpan<Operation> operations)
{
    foreach (Operation operation in operations)
    {
        Display modified = operation.Apply(display);
        if (modified.IsOverLimit)
        {
            continue;
        }
        if (numbers.Add(modified.IntegerValue))
        {
            SearchNumbersUnbound(numbers, modified, operations);
        }
    }
}

readonly struct Operation
{
    private enum Type
    {
        Append, Multiply, Divide, Replace, Octal, Backspace
    }

    private readonly Type _type;
    private readonly int _a, _b;

    private Operation(Type type, int a = 0, int b = 0)
    {
        (_type, _a, _b) = (type, a, b);
    }

    public Display Apply(Display display)
    {
        return _type switch
        {
            Type.Append => display.IsZero ? _a : display.StringValue + _a,
            Type.Multiply => display.IntegerValue * _a,
            Type.Divide => display.IntegerValue / _a,
            Type.Replace => display.StringValue.Replace((char)('0' + _a), (char)('0' + _b)),
            Type.Octal => Convert.ToString(display.IntegerValue, 8),
            _ /* Backspace*/ => display.IsSingleDigit ? 0 : display.StringValue[..^1]
        };
    }

    public static Operation Parse(ReadOnlySpan<char> button)
    {
        if (button.StartsWith('*'))
        {
            return new Operation(Type.Multiply, int.Parse(button[1..]));
        }
        if (button.StartsWith('/'))
        {
            return new Operation(Type.Divide, int.Parse(button[1..]));
        }
        if (button.Contains('-')) // ->
        {
            int arrowPosition = button.IndexOf('-');
            int a = int.Parse(button[..arrowPosition]), b = int.Parse(button[(arrowPosition + 2)..]);
            return new Operation(Type.Replace, a, b);
        }
        if (button.SequenceEqual("oct"))
        {
            return new Operation(Type.Octal);
        }
        if (button.SequenceEqual("bksp"))
        {
            return new Operation(Type.Backspace);
        }
        return new Operation(Type.Append, int.Parse(button));
    }
}

readonly struct Display
{
    public bool IsOverLimit => _stringValue is null ? _integerValue > 9999 : _stringValue.Length > 4;
    public bool IsSingleDigit => _stringValue is null ? _integerValue < 10 : _stringValue.Length == 1;
    public bool IsZero => _stringValue is null ? _integerValue == 0 : _stringValue == "0";

    public int IntegerValue => _stringValue is null ? _integerValue : int.Parse(_stringValue);
    public string StringValue => _stringValue ?? _integerValue.ToString();

    private readonly int _integerValue;
    private readonly string? _stringValue;

    public Display(int value)
    {
        _integerValue = value;
    }

    public Display(string value)
    {
        _stringValue = value;
    }

    public static implicit operator Display(int value) => new(value);
    public static implicit operator Display(string value) => new(value);
}
