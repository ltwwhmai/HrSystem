using HrSystem.ConsoleApp.Common;

namespace HrSystem.Tests.Support;

/// <summary>Bàn phím + màn hình giả: Input là các dòng "người dùng sẽ gõ", Output ghi lại mọi thứ chương trình in ra.</summary>
internal sealed class FakeConsoleDevice : IConsoleDevice
{
    private readonly Queue<string> _input;

    public FakeConsoleDevice(params string[] input) => _input = new Queue<string>(input);

    public List<string> Output { get; } = new();

    public string? ReadLine() => _input.Count > 0 ? _input.Dequeue() : null;

    public void Write(string text) => Output.Add(text);

    public void WriteLine(string text) => Output.Add(text);

    public void WriteColoredLine(string text, ConsoleColor color) => Output.Add(text);
}
