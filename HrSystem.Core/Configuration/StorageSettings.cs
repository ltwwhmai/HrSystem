namespace HrSystem.Core.Configuration;

public sealed class StorageSettings
{
    /// <summary>Thư mục lưu dữ liệu. Đường dẫn tương đối được tính từ thư mục chứa file chạy.</summary>
    public string DataDirectory { get; set; } = "data";
}
