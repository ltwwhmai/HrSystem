using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Session;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>UC2: xem phòng ban và điều chuyển nhân viên.</summary>
public sealed class DepartmentMenu : IMenu
{
    private readonly ConsoleIO _io;
    private readonly IDepartmentService _service;
    private readonly EmployeePicker _picker;

    public DepartmentMenu(ConsoleIO io, IDepartmentService service, EmployeePicker picker)
    {
        _io = io;
        _service = service;
        _picker = picker;
    }

    public string Title => "Phòng ban";

    public bool IsAvailableTo(UserRole role) => role == UserRole.HrAdmin;

    public void Run(UserSession session)
    {
        var options = new[] { "Xem danh sách phòng ban", "Chuyển nhân viên sang phòng khác" };

        while (true)
        {
            var choice = _io.ShowMenu(Title, options);
            if (choice == 0) return;

            _io.Safe(() =>
            {
                if (choice == 1) ListDepartments();
                else TransferEmployee();
            });
        }
    }

    private void ListDepartments()
    {
        foreach (var department in _service.GetDepartments())
        {
            _io.Title($"{department.Name} ({department.GetHeadcount()} người)");
            foreach (var employee in department.Employees)
                _io.Info("  " + DisplayFormat.FormatEmployeeRow(employee));
        }
    }

    private void TransferEmployee()
    {
        var employee = _picker.Pick("Chọn nhân viên cần chuyển");
        if (employee is null) return;

        var target = _io.ReadString($"Phòng ban mới (hiện tại: {employee.DepartmentName})");
        _service.Transfer(employee.Id, target);
        _io.Success($"Đã chuyển {employee.FullName} sang phòng '{target}'.");
    }
}
