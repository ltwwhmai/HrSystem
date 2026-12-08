using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Session;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>UC3: chấm công.</summary>
public sealed class AttendanceMenu : IMenu
{
    private readonly ConsoleIO _io;
    private readonly IAttendanceService _service;
    private readonly EmployeePicker _picker;

    public AttendanceMenu(ConsoleIO io, IAttendanceService service, EmployeePicker picker)
    {
        _io = io;
        _service = service;
        _picker = picker;
    }

    public string Title => "Chấm công";

    public bool IsAvailableTo(UserRole role) => role == UserRole.HrAdmin;

    public void Run(UserSession session)
    {
        var options = new[] { "Ghi nhận giờ làm", "Xem công theo kỳ" };

        while (true)
        {
            var choice = _io.ShowMenu(Title, options);
            if (choice == 0) return;

            _io.Safe(() =>
            {
                if (choice == 1) RecordAttendance();
                else ViewAttendance();
            });
        }
    }

    private void RecordAttendance()
    {
        var employee = _picker.Pick("Chọn nhân viên");
        if (employee is null) return;

        var today = DateOnly.FromDateTime(DateTime.Today);
        var date = _io.ReadDate("Ngày làm việc (dd/MM/yyyy)", defaultValue: today);
        var hours = _io.ReadDecimal("Số giờ làm");

        _service.Record(employee.Id, date, hours);
        _io.Success($"Đã ghi nhận {hours} giờ cho {employee.FullName} ngày {date:dd/MM/yyyy}.");
    }

    private void ViewAttendance()
    {
        var employee = _picker.Pick("Chọn nhân viên");
        if (employee is null) return;

        var period = _io.ReadPeriod();
        var records = _service.GetByPeriod(employee.Id, period);

        _io.Title($"Công của {employee.FullName} kỳ {period}");
        foreach (var record in records)
            _io.Info($"  {record.Date:dd/MM/yyyy}  {record.HoursWorked} giờ");

        _io.Info($"Tổng: {records.Sum(r => r.HoursWorked)} giờ trong {records.Count} ngày.");
    }
}
