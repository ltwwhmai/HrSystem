using HrSystem.ConsoleApp.Session;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>Một màn hình chức năng (tương ứng một nhóm Use Case) trong menu chính.</summary>
public interface IMenu
{
    string Title { get; }

    /// <summary>Phân quyền: vai trò nào được thấy menu này.</summary>
    bool IsAvailableTo(UserRole role);

    void Run(UserSession session);
}
