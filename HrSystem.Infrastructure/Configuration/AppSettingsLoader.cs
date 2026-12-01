using System.Security;
using System.Text.Json;
using HrSystem.Core.Configuration;
using HrSystem.Core.Exceptions;

namespace HrSystem.Infrastructure.Configuration;

/// <summary>
/// Đọc cấu hình từ file appsettings.json.
/// - File không tồn tại: dùng giá trị mặc định (đã khai báo trong các lớp Settings).
/// - Đường dẫn rỗng/không hợp lệ, trỏ vào thư mục, file sai định dạng: báo HrException rõ ràng.
/// - Mục cấu hình bị ghi là null trong file: thay bằng giá trị mặc định để không gây lỗi NullReference về sau.
/// </summary>
public static class AppSettingsLoader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public static AppSettings Load(string filePath)
    {
        var fullPath = NormalizePath(filePath);

        if (Directory.Exists(fullPath))
            throw new HrException($"'{fullPath}' là một thư mục, không phải file cấu hình.");

        if (!File.Exists(fullPath))
            return new AppSettings();

        AppSettings? settings;
        try
        {
            var json = File.ReadAllText(fullPath);
            settings = JsonSerializer.Deserialize<AppSettings>(json, Options);
        }
        catch (JsonException ex)
        {
            throw new HrException($"File cấu hình '{fullPath}' sai định dạng: {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new HrException($"Không đọc được file cấu hình '{fullPath}'.", ex);
        }

        return FillMissingSections(settings);
    }

    private static string NormalizePath(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new HrException("Đường dẫn file cấu hình không được để trống.");

        var path = filePath.Trim();
        if (path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            throw new HrException($"Đường dẫn file cấu hình '{filePath}' chứa ký tự không hợp lệ.");

        try
        {
            return Path.GetFullPath(path);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException
                                       or PathTooLongException or SecurityException)
        {
            throw new HrException($"Đường dẫn file cấu hình '{filePath}' không hợp lệ.", ex);
        }
    }

    private static AppSettings FillMissingSections(AppSettings? settings)
    {
        settings ??= new AppSettings();
        settings.Storage ??= new StorageSettings();
        settings.Leave ??= new LeaveSettings();
        settings.Payroll ??= new PayrollSettings();
        settings.Payroll.TaxBrackets ??= new PayrollSettings().TaxBrackets;
        return settings;
    }
}
