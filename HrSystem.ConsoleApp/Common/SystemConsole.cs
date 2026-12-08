namespace HrSystem.ConsoleApp.Common;

/// <summary>Bản thật của IConsoleDevice: chỉ gói System.Console, không có logic nên không cần test riêng.</summary>
public sealed class SystemConsole : IConsoleDevice
{
    public string? ReadLine() => Console.ReadLine();

    public void Write(string text) => Console.Write(text);

    public void WriteLine(string text) => Console.WriteLine(text);

    public void WriteColoredLine(string text, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}
