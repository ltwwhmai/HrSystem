using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Session;
using HrSystem.Core.Common;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>UC6: tính lương và xem phiếu lương. HR Admin xem được mọi người, còn lại chỉ xem của mình.</summary>
public sealed class PayrollMenu : IMenu
{
    private readonly ConsoleIO _io;
    private readonly IPayrollService _payroll;
    private readonly EmployeePicker _picker;

    public PayrollMenu(ConsoleIO io, IPayrollService payroll, EmployeePicker picker)
    {
        _io = io;
        _payroll = payroll;
        _picker = picker;
    }

    public string Title => "Lương";

    public bool IsAvailableTo(UserRole role) => true;

    public void Run(UserSession session)
    {
        var actions = new List<(string Label, Action Run)>();

        if (session.Role == UserRole.HrAdmin)
        {
            actions.Add(("Tính lương một nhân viên", ShowOnePayslip));
            actions.Add(("Bảng lương toàn công ty", ShowAllPayslips));
        }
        else
        {
            actions.Add(("Xem phiếu lương của tôi", () => ShowPayslipOf(session.User!.Id)));
        }

        while (true)
        {
            var choice = _io.ShowMenu(Title, actions.Select(a => a.Label).ToList());
            if (choice == 0) return;

            _io.Safe(actions[choice - 1].Run);
        }
    }

    private void ShowOnePayslip()
    {
        var employee = _picker.Pick("Chọn nhân viên");
        if (employee is null) return;

        ShowPayslipOf(employee.Id);
    }

    private void ShowPayslipOf(Guid employeeId)
    {
        var period = _io.ReadPeriod();
        _io.Info(DisplayFormat.FormatPayslip(_payroll.Calculate(employeeId, period)));
    }

    private void ShowAllPayslips()
    {
        var period = _io.ReadPeriod();
        var payslips = _payroll.CalculateAll(period);

        _io.Title($"Bảng lương kỳ {period} ({payslips.Count} nhân viên)");
        _io.Info($"{"Nhân viên",-20} | {"Gross",16} | {"Thưởng",14} | {"Bảo hiểm",14} | {"Thuế",14} | {"Thực nhận",16}");
        foreach (var payslip in payslips)
            _io.Info(DisplayFormat.FormatPayslipRow(payslip));

        _io.Info($"Tổng thực nhận: {Money.Sum(payslips.Select(p => p.Net))}");
    }
}
