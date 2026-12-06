namespace HrSystem.Services.Abstractions;

/// <summary>Nạp dữ liệu mẫu để demo. Đi qua các Service nên mọi quy tắc nghiệp vụ vẫn được kiểm tra.</summary>
public interface IDemoDataSeeder
{
    /// <summary>Trả về số nhân viên đã thêm; bằng 0 nếu hệ thống đã có dữ liệu.</summary>
    int Seed();
}
