using System.Security;
using HrSystem.Core.Exceptions;

namespace HrSystem.Infrastructure.Configuration;

/// <summary>
/// Chuyển đường dẫn trong cấu hình thành đường dẫn tuyệt đối đã chuẩn hóa.
/// Đường dẫn tương đối được tính từ thư mục chứa file chạy, nên chương trình
/// chạy đúng trên máy khác mà không gán cứng đường dẫn nào.
/// Đầu vào sai (rỗng, ký tự không hợp lệ, trỏ vào một file) bị từ chối bằng HrException có thông báo rõ ràng.
/// </summary>
public static class DataPathResolver
{
    public static string Resolve(string configuredPath, string? baseDirectory = null)
    {
        if (string.IsNullOrWhiteSpace(configuredPath))
            throw new HrException("Đường dẫn thư mục dữ liệu trong cấu hình không được để trống.");

        var path = configuredPath.Trim();
        if (path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            throw new HrException($"Đường dẫn dữ liệu '{configuredPath}' chứa ký tự không hợp lệ.");

        var baseDir = string.IsNullOrWhiteSpace(baseDirectory) ? AppContext.BaseDirectory : baseDirectory.Trim();

        string fullPath;
        try
        {
            fullPath = Path.IsPathRooted(path)
                ? Path.GetFullPath(path)
                : Path.GetFullPath(Path.Combine(baseDir, path));
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException
                                       or PathTooLongException or SecurityException)
        {
            throw new HrException($"Đường dẫn dữ liệu '{configuredPath}' không hợp lệ.", ex);
        }

        // Bỏ dấu phân cách cuối ("data/" và "data" cho cùng một kết quả).
        fullPath = Path.TrimEndingDirectorySeparator(fullPath);

        if (File.Exists(fullPath))
            throw new HrException($"'{fullPath}' là một file, không phải thư mục dữ liệu.");

        return fullPath;
    }
}
