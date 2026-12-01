using System.Text.Encodings.Web;
using System.Text.Json;
using HrSystem.Core.Abstractions;
using HrSystem.Core.Exceptions;

namespace HrSystem.Infrastructure.Persistence;

/// <summary>
/// Cài đặt IRepository lưu vào một file JSON (mỗi kiểu thực thể một file).
///
/// Nguyên tắc thiết kế: FILE LÀ NGUỒN DỮ LIỆU DUY NHẤT, repository không giữ bản sao nào trong bộ nhớ.
/// Mỗi thao tác là một chu trình "đọc file -> sửa -> ghi file" chạy trọn trong một khóa (FileGate). Nhờ vậy:
/// - Nhất quán: nếu việc ghi thất bại thì file giữ nguyên và không có trạng thái nào trong bộ nhớ bị lệch.
///   File được ghi ra file tạm rồi mới đổi tên, nên không bao giờ bị ghi dở dang.
/// - An toàn dữ liệu trả về: GetById/GetAll luôn trả về đối tượng MỚI đọc từ file. Sửa đối tượng đó
///   không ảnh hưởng gì cho tới khi gọi Update, và Add/Update lưu bản chụp tại thời điểm gọi.
/// - Đồng bộ: nhiều repository (hoặc nhiều luồng, nhiều tiến trình) cùng trỏ một file không ghi đè nhau vì
///   mỗi lần đều đọc dữ liệu mới nhất trong khóa rồi mới sửa.
/// Đánh đổi: mỗi thao tác đọc lại file. Chấp nhận được vì dữ liệu của bài toán nhỏ (vài trăm bản ghi).
///
/// Mọi lỗi I/O hoặc JSON đều được gói thành HrException để tầng trên xử lý thống nhất.
/// </summary>
public sealed class JsonRepository<T> : IRepository<T> where T : IEntity
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        // Giữ nguyên tiếng Việt có dấu trong file JSON thay vì escape thành \uXXXX.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _filePath;

    public JsonRepository(string dataDirectory)
    {
        _filePath = Path.Combine(PrepareDirectory(dataDirectory), $"{typeof(T).Name}.json");

        // Đọc thử ngay khi khởi tạo: file hỏng thì báo lỗi lúc khởi động chứ không đợi tới lần dùng đầu tiên.
        FileGate.Run(_filePath, () => ReadAll());
    }

    public T? GetById(Guid id) =>
        FileGate.Run(_filePath, () => ReadAll().FirstOrDefault(x => x.Id == id));

    public IReadOnlyList<T> GetAll() =>
        FileGate.Run(_filePath, () => (IReadOnlyList<T>)ReadAll());

    public void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        FileGate.Run(_filePath, () =>
        {
            var items = ReadAll();
            if (items.Any(x => x.Id == entity.Id))
                throw new HrException($"Thực thể có Id = {entity.Id} đã tồn tại.");

            items.Add(entity);
            WriteAll(items);
        });
    }

    public void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        FileGate.Run(_filePath, () =>
        {
            var items = ReadAll();
            var index = items.FindIndex(x => x.Id == entity.Id);
            if (index < 0)
                throw new EntityNotFoundException(typeof(T).Name, entity.Id);

            items[index] = entity;
            WriteAll(items);
        });
    }

    public void Delete(Guid id)
    {
        FileGate.Run(_filePath, () =>
        {
            var items = ReadAll();
            if (items.RemoveAll(x => x.Id == id) == 0)
                throw new EntityNotFoundException(typeof(T).Name, id);

            WriteAll(items);
        });
    }

    // ---------- Nội bộ (luôn được gọi khi đang giữ khóa) ----------

    private static string PrepareDirectory(string dataDirectory)
    {
        if (string.IsNullOrWhiteSpace(dataDirectory))
            throw new HrException("Thư mục dữ liệu không được để trống.");

        try
        {
            var fullPath = Path.GetFullPath(dataDirectory.Trim());
            Directory.CreateDirectory(fullPath);
            return fullPath;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                       or ArgumentException or NotSupportedException)
        {
            throw new HrException($"Không thể tạo hoặc truy cập thư mục dữ liệu '{dataDirectory}'.", ex);
        }
    }

    private List<T> ReadAll()
    {
        if (!File.Exists(_filePath))
            return new List<T>();

        string json;
        try
        {
            json = File.ReadAllText(_filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new HrException($"Không đọc được file dữ liệu '{_filePath}'.", ex);
        }

        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();

        List<T>? items;
        try
        {
            items = JsonSerializer.Deserialize<List<T>>(json, SerializerOptions);
        }
        catch (JsonException ex)
        {
            // Sai cú pháp, thiếu trường [JsonRequired], sai kiểu dữ liệu...
            throw Corrupted(ex.Message, ex);
        }
        catch (NotSupportedException ex)
        {
            // Thiếu hoặc không nhận ra "$type" của lớp con (ví dụ file ghi bởi phiên bản khác).
            throw Corrupted(ex.Message, ex);
        }
        catch (HrException ex)
        {
            // Dữ liệu vi phạm quy tắc nghiệp vụ trong setter (email sai, lương âm...), thường do sửa tay file.
            throw Corrupted(ex.Message, ex);
        }

        if (items is null)
            return new List<T>();

        if (items.Any(x => x is null))
            throw Corrupted("có phần tử rỗng (null).", null);

        var duplicated = items.GroupBy(x => x.Id).FirstOrDefault(g => g.Count() > 1);
        if (duplicated is not null)
            throw Corrupted($"có hai bản ghi trùng Id = {duplicated.Key}.", null);

        return items;
    }

    private void WriteAll(List<T> items)
    {
        // Tuần tự hóa TRƯỚC khi đụng tới đĩa: nếu lỗi ở bước này thì file cũ còn nguyên.
        string json;
        try
        {
            json = JsonSerializer.Serialize(items, SerializerOptions);
        }
        catch (Exception ex) when (ex is NotSupportedException or JsonException)
        {
            throw new HrException(
                $"Không thể lưu dữ liệu '{typeof(T).Name}'. Nếu vừa thêm lớp con mới, hãy đăng ký nó bằng " +
                $"[JsonDerivedType] trên lớp cha. Chi tiết: {ex.Message}", ex);
        }

        var tempPath = $"{_filePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _filePath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            TryDelete(tempPath);
            throw new HrException($"Không ghi được file dữ liệu '{_filePath}'. Dữ liệu cũ vẫn được giữ nguyên.", ex);
        }
    }

    private HrException Corrupted(string reason, Exception? inner)
    {
        var message = $"File dữ liệu '{_filePath}' bị hỏng hoặc không hợp lệ: {reason}";
        return inner is null ? new HrException(message) : new HrException(message, inner);
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Không xóa được file tạm thì bỏ qua; lỗi gốc mới là lỗi cần báo.
        }
    }
}
