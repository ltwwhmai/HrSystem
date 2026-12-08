using HrSystem.ConsoleApp.Common;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp.Session;

/// <summary>Cho người dùng chọn vai trò khi bắt đầu phiên (mô phỏng đăng nhập, không có mật khẩu).</summary>
public sealed class RoleSelector
{
    private readonly ConsoleIO _io;
    private readonly IEmployeeService _employees;
    private readonly EmployeePicker _picker;

    public RoleSelector(ConsoleIO io, IEmployeeService employees, EmployeePicker picker)
    {
        _io = io;
        _employees = employees;
        _picker = picker;
    }

    /// <summary>Trả về phiên làm việc, hoặc null nếu người dùng chọn thoát chương trình.</summary>
    public UserSession? Select()
    {
        while (true)
        {
            var choice = _io.ShowMenu(
                "ĐĂNG NHẬP (CHỌN VAI TRÒ)",
                new[] { "HR Admin", "Quản lý (Manager)", "Nhân viên" },
                backLabel: "Thoát chương trình");

            switch (choice)
            {
                case 0:
                    return null;
                case 1:
                    return new UserSession(UserRole.HrAdmin, null);
                case 2:
                    var manager = _picker.PickFrom(_employees.GetAll().OfType<Manager>().ToList(), "Bạn là quản lý nào?");
                    if (manager is not null) return new UserSession(UserRole.Manager, manager);
                    break;
                default:
                    var employee = _picker.PickFrom(_employees.GetAll(), "Bạn là nhân viên nào?");
                    if (employee is not null) return new UserSession(UserRole.Employee, employee);
                    break;
            }

            _io.Info("Chưa chọn được người dùng (có thể hệ thống chưa có dữ liệu). Hãy chọn lại hoặc đăng nhập bằng HR Admin để nạp dữ liệu mẫu.");
        }
    }
}
