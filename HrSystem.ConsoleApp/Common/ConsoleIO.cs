using System.Globalization;
using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;

namespace HrSystem.ConsoleApp.Common;

/// <summary>
/// Lớp duy nhất đụng tới Console.Read/Write. Các menu chỉ gọi lớp này nên ranh giới
/// nhập/xuất tách biệt hẳn với nghiệp vụ; muốn đổi sang giao diện khác chỉ cần thay lớp này.
/// Lớp này chỉ kiểm tra "đúng định dạng nhập" (số, ngày); mọi quy tắc nghiệp vụ nằm ở Core/Services.
/// </summary>
public sealed class ConsoleIO
{
    private readonly IConsoleDevice _device;

    public ConsoleIO(IConsoleDevice device) => _device = device;

    private const string DateFormat = "dd/MM/yyyy";

    // ---------- Xuất ----------

    public void Title(string text)
    {
        _device.WriteLine("");
        _device.WriteLine($"=== {text} ===");
    }

    public void Info(string text) => _device.WriteLine(text);

    public void Success(string text) => Write(ConsoleColor.Green, "[OK] " + text);

    public void Error(string text) => Write(ConsoleColor.Red, "[LỖI] " + text);

    public void Pause()
    {
        _device.Write("Nhấn Enter để tiếp tục...");
        ReadLineOrCancel();
    }

    // ---------- Nhập ----------

    public string ReadString(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            _device.Write($"{prompt}: ");
            var text = ReadLineOrCancel().Trim();
            if (text.Length > 0 || allowEmpty)
                return text;

            Error("Không được để trống.");
        }
    }

    public decimal ReadDecimal(string prompt, decimal? defaultValue = null)
    {
        while (true)
        {
            var suffix = defaultValue is null ? "" : $" [{defaultValue:N0}]";
            _device.Write($"{prompt}{suffix}: ");
            var text = ReadLineOrCancel().Trim();

            if (text.Length == 0 && defaultValue is not null)
                return defaultValue.Value;

            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
                return value;

            Error("Vui lòng nhập một số hợp lệ (ví dụ 15000000).");
        }
    }

    public int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            _device.Write($"{prompt}: ");
            var text = ReadLineOrCancel().Trim();
            if (int.TryParse(text, out var value) && value >= min && value <= max)
                return value;

            Error($"Vui lòng nhập số nguyên từ {min} đến {max}.");
        }
    }

    public DateOnly ReadDate(string prompt, DateOnly? defaultValue = null)
    {
        while (true)
        {
            var suffix = defaultValue is null ? "" : $" [{defaultValue:dd/MM/yyyy}]";
            _device.Write($"{prompt}{suffix}: ");
            var text = ReadLineOrCancel().Trim();

            if (text.Length == 0 && defaultValue is not null)
                return defaultValue.Value;

            if (DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return date;

            Error($"Ngày không hợp lệ, định dạng đúng là {DateFormat}.");
        }
    }

    /// <summary>Đọc kỳ lương dạng MM/yyyy, mặc định là tháng trước.</summary>
    public PayPeriod ReadPeriod(string prompt = "Kỳ lương (MM/yyyy)")
    {
        var lastMonth = DateOnly.FromDateTime(DateTime.Today).AddMonths(-1);
        var fallback = $"{lastMonth.Month:00}/{lastMonth.Year}";

        while (true)
        {
            _device.Write($"{prompt} [{fallback}]: ");
            var text = ReadLineOrCancel().Trim();
            if (text.Length == 0)
                text = fallback;

            if (DateOnly.TryParseExact("01/" + text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return new PayPeriod(date.Year, date.Month);

            Error("Kỳ lương không hợp lệ, ví dụ 10/2026.");
        }
    }

    public bool Confirm(string prompt)
    {
        while (true)
        {
            _device.Write($"{prompt} (y/n): ");
            var text = ReadLineOrCancel().Trim().ToLowerInvariant();
            if (text is "y" or "yes" or "c" or "co" or "có") return true;
            if (text is "n" or "no" or "k" or "khong" or "không") return false;
        }
    }

    // ---------- Lựa chọn ----------

    /// <summary>Hiện menu đánh số, trả về 0 (quay lại) hoặc số thứ tự 1..n của mục được chọn.</summary>
    public int ShowMenu(string title, IReadOnlyList<string> options, string backLabel = "Quay lại")
    {
        Title(title);
        for (var i = 0; i < options.Count; i++)
            _device.WriteLine($"  {i + 1}. {options[i]}");
        _device.WriteLine($"  0. {backLabel}");
        return ReadInt("Chọn", 0, options.Count);
    }

    /// <summary>Chọn một mục trong danh sách, trả về chỉ số từ 0, hoặc -1 nếu người dùng hủy.</summary>
    public int ChooseIndex(string prompt, IReadOnlyList<string> options)
    {
        Info(prompt);
        for (var i = 0; i < options.Count; i++)
            _device.WriteLine($"  {i + 1}. {options[i]}");
        _device.WriteLine("  0. Hủy");
        return ReadInt("Chọn", 0, options.Count) - 1;
    }

    /// <summary>Bắt buộc chọn một giá trị enum.</summary>
    public T ReadEnum<T>(string prompt, Func<T, string>? label = null) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        Info(prompt);
        for (var i = 0; i < values.Length; i++)
            _device.WriteLine($"  {i + 1}. {label?.Invoke(values[i]) ?? values[i].ToString()}");
        return values[ReadInt("Chọn", 1, values.Length) - 1];
    }

    // ---------- Xử lý lỗi ----------

    /// <summary>
    /// Chạy một thao tác và bắt lỗi an toàn: lỗi nghiệp vụ (HrException) hiện nguyên văn thông báo,
    /// lỗi bất ngờ hiện thông báo chung để chương trình không bị thoát đột ngột.
    /// </summary>
    public void Safe(Action action)
    {
        try
        {
            action();
        }
        catch (HrException ex)
        {
            Error(ex.Message);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Error($"Đã xảy ra lỗi không mong muốn: {ex.Message}");
        }
    }

    // ---------- Nội bộ ----------

    /// <summary>Hết dữ liệu nhập (Ctrl+D / Ctrl+Z) thì thoát chương trình thay vì lặp vô hạn.</summary>
    private string ReadLineOrCancel() =>
        _device.ReadLine() ?? throw new OperationCanceledException("Hết dữ liệu nhập.");

    private void Write(ConsoleColor color, string text)
    {
        _device.WriteColoredLine(text, color);
    }
}
