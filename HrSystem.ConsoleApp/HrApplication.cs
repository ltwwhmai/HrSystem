using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Menus;
using HrSystem.ConsoleApp.Session;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp;

/// <summary>Vòng đời chương trình: chào, gợi ý nạp dữ liệu mẫu, rồi lặp đăng nhập -> menu chính.</summary>
public sealed class HrApplication
{
    private readonly ConsoleIO _io;
    private readonly RoleSelector _roleSelector;
    private readonly MainMenu _mainMenu;
    private readonly IEmployeeService _employees;
    private readonly IDemoDataSeeder _seeder;

    public HrApplication(
        ConsoleIO io,
        RoleSelector roleSelector,
        MainMenu mainMenu,
        IEmployeeService employees,
        IDemoDataSeeder seeder)
    {
        _io = io;
        _roleSelector = roleSelector;
        _mainMenu = mainMenu;
        _employees = employees;
        _seeder = seeder;
    }

    public void Run()
    {
        _io.Title("HỆ THỐNG QUẢN LÝ NHÂN SỰ VÀ TIỀN LƯƠNG");
        OfferDemoData();

        while (true)
        {
            var session = _roleSelector.Select();
            if (session is null)
                break;

            _mainMenu.Run(session);
        }

        _io.Info("Tạm biệt!");
    }

    private void OfferDemoData()
    {
        _io.Safe(() =>
        {
            if (_employees.GetAll().Count > 0) return;

            if (_io.Confirm("Hệ thống chưa có dữ liệu. Nạp dữ liệu mẫu để demo?"))
                _io.Success($"Đã nạp dữ liệu mẫu: {_seeder.Seed()} nhân viên.");
        });
    }
}
