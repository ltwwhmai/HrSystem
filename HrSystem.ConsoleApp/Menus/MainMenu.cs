using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Session;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>
/// Menu chính: chỉ hiện các menu mà vai trò hiện tại được phép dùng.
/// Nhận danh sách IMenu từ ngoài nên thêm chức năng mới chỉ cần thêm một IMenu, không sửa lớp này.
/// </summary>
public sealed class MainMenu
{
    private readonly ConsoleIO _io;
    private readonly IReadOnlyList<IMenu> _menus;

    public MainMenu(ConsoleIO io, IEnumerable<IMenu> menus)
    {
        _io = io;
        _menus = menus.ToList();
    }

    public void Run(UserSession session)
    {
        var available = _menus.Where(m => m.IsAvailableTo(session.Role)).ToList();

        while (true)
        {
            var choice = _io.ShowMenu(
                $"MENU CHÍNH - {session.Describe()}",
                available.Select(m => m.Title).ToList(),
                backLabel: "Đăng xuất");

            if (choice == 0)
                return;

            available[choice - 1].Run(session);
        }
    }
}
