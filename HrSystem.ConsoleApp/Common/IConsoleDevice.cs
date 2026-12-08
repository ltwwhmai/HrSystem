namespace HrSystem.ConsoleApp.Common;

/// <summary>
/// Thiết bị nhập/xuất ở tầng thấp nhất: chỉ đọc một dòng và ghi chữ.
/// ConsoleIO (đọc số, đọc ngày, hiện menu...) phụ thuộc interface này thay vì gọi thẳng System.Console
/// (Dependency Inversion), nên test thay được bằng bàn phím và màn hình giả.
/// Interface nhỏ có chủ ý (Interface Segregation): bản giả chỉ phải viết 4 hàm.
/// </summary>
public interface IConsoleDevice
{
    /// <summary>Đọc một dòng; null khi hết dữ liệu nhập.</summary>
    string? ReadLine();

    void Write(string text);

    void WriteLine(string text);

    void WriteColoredLine(string text, ConsoleColor color);
}
