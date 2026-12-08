using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Session;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>UC7: báo cáo thống kê, dành cho HR Admin và Manager.</summary>
public sealed class ReportMenu : IMenu
{
    private readonly ConsoleIO _io;
    private readonly IReportService _reports;

    public ReportMenu(ConsoleIO io, IReportService reports)
    {
        _io = io;
        _reports = reports;
    }

    public string Title => "Báo cáo thống kê";

    public bool IsAvailableTo(UserRole role) => role is UserRole.HrAdmin or UserRole.Manager;

    public void Run(UserSession session)
    {
        var options = new[] { "Chi phí lương theo phòng ban", "Top nhân viên thu nhập cao", "Số nhân viên theo chức danh" };

        while (true)
        {
            var choice = _io.ShowMenu(Title, options);
            if (choice == 0) return;

            _io.Safe(() =>
            {
                switch (choice)
                {
                    case 1: CostByDepartment(); break;
                    case 2: TopEarners(); break;
                    case 3: HeadcountByRole(); break;
                }
            });
        }
    }

    private void CostByDepartment()
    {
        var period = _io.ReadPeriod();
        _io.Title($"Chi phí lương thực nhận theo phòng ban, kỳ {period}");
        foreach (var row in _reports.GetCostByDepartment(period))
            _io.Info($"{row.Department,-16} | {row.Headcount,3} người | {row.TotalNet}");
    }

    private void TopEarners()
    {
        var period = _io.ReadPeriod();
        var count = _io.ReadInt("Số người cần xem", 1, 100);

        _io.Title($"Top {count} thu nhập cao nhất, kỳ {period}");
        var rank = 1;
        foreach (var payslip in _reports.GetTopEarners(period, count))
            _io.Info($"{rank++,2}. {payslip.EmployeeName,-20} | {payslip.Net}");
    }

    private void HeadcountByRole()
    {
        _io.Title("Số nhân viên theo chức danh");
        foreach (var row in _reports.GetHeadcountByRole())
            _io.Info($"{row.Role,-26} | {row.Count}");
    }
}
