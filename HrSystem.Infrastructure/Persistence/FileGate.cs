using System.Collections.Concurrent;
using HrSystem.Core.Exceptions;

namespace HrSystem.Infrastructure.Persistence;

/// <summary>
/// Cổng truy cập file: bảo đảm tại một thời điểm chỉ một luồng/một tiến trình đọc-sửa-ghi một file dữ liệu.
/// Hai lớp bảo vệ:
/// 1. lock theo đường dẫn, dùng chung cho MỌI JsonRepository trỏ cùng file trong một tiến trình
///    (nếu mỗi repository có lock riêng thì hai repository vẫn ghi đè lên nhau);
/// 2. file khóa "*.lock" mở độc quyền (FileShare.None) để chặn cả tiến trình khác, ví dụ mở chương trình hai lần.
/// </summary>
internal static class FileGate
{
    private static readonly TimeSpan LockTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(20);

    private static readonly ConcurrentDictionary<string, object> ProcessLocks = new(
        OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal);

    /// <summary>Chạy action khi đang giữ khóa của file. Không được gọi lồng nhau trên cùng một file.</summary>
    public static TResult Run<TResult>(string filePath, Func<TResult> action)
    {
        var processLock = ProcessLocks.GetOrAdd(filePath, _ => new object());

        lock (processLock)
        {
            using var fileLock = AcquireFileLock(filePath + ".lock");
            return action();
        }
    }

    public static void Run(string filePath, Action action) =>
        Run(filePath, () =>
        {
            action();
            return 0;
        });

    private static FileStream AcquireFileLock(string lockPath)
    {
        var deadline = DateTime.UtcNow + LockTimeout;

        while (true)
        {
            try
            {
                return new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException) when (DateTime.UtcNow < deadline)
            {
                Thread.Sleep(RetryDelay); // tiến trình khác đang giữ khóa, thử lại
            }
            catch (IOException ex)
            {
                throw new HrException(
                    "Dữ liệu đang được một chương trình khác sử dụng, vui lòng thử lại sau.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new HrException($"Không có quyền truy cập file khóa '{lockPath}'.", ex);
            }
        }
    }
}
