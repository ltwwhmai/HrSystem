using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Session;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>Tiện ích cho HR Admin: nạp dữ liệu mẫu để demo.</summary>
public sealed class DataMenu : IMenu
{
    private readonly ConsoleIO _io;
    private readonly IDemoDataSeeder _seeder;

    public DataMenu(ConsoleIO io, IDemoDataSeeder seeder)
    {
        _io = io;
        _seeder = seeder;
    }

    public string Title => "Dữ liệu mẫu";

    public bool IsAvailableTo(UserRole role) => role == UserRole.HrAdmin;

    public void Run(UserSession session)
    {
        _io.Safe(() =>
        {
            var added = _seeder.Seed();
            if (added == 0)
                _io.Info("Hệ thống đã có dữ liệu nên không nạp thêm. Xóa thư mục data nếu muốn nạp lại từ đầu.");
            else
                _io.Success($"Đã nạp dữ liệu mẫu: {added} nhân viên.");
        });
    }
}
