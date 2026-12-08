using HrSystem.Core.Models;

namespace HrSystem.ConsoleApp.Session;

/// <summary>Phiên làm việc hiện tại: vai trò và (nếu có) nhân viên đang đăng nhập.</summary>
/// <param name="User">null khi là HR Admin vì HR Admin không gắn với hồ sơ nhân viên nào.</param>
public sealed record UserSession(UserRole Role, Employee? User)
{
    public string Describe() => Role switch
    {
        UserRole.HrAdmin => "HR Admin",
        UserRole.Manager => $"Quản lý: {User?.FullName}",
        _ => $"Nhân viên: {User?.FullName}"
    };
}
