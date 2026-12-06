namespace HrSystem.Tests.Support;

/// <summary>Thư mục tạm riêng cho mỗi test, tự xóa khi test kết thúc.</summary>
internal sealed class TempDirectory : IDisposable
{
    public TempDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "hrsystem-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path);
    }

    public string Path { get; }

    public string FileIn(string name) => System.IO.Path.Combine(Path, name);

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
        catch (IOException)
        {
            // Dọn dẹp thất bại không được làm hỏng kết quả test.
        }
    }
}
