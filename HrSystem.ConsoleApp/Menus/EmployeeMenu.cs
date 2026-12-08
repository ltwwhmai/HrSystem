using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Session;
using HrSystem.Core.Common;
using HrSystem.Services.Abstractions;
using HrSystem.Services.Models;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>UC1: quản lý hồ sơ nhân viên. Chỉ nhập/xuất, mọi xử lý giao cho IEmployeeService.</summary>
public sealed class EmployeeMenu : IMenu
{
    private readonly ConsoleIO _io;
    private readonly IEmployeeService _service;
    private readonly EmployeePicker _picker;

    public EmployeeMenu(ConsoleIO io, IEmployeeService service, EmployeePicker picker)
    {
        _io = io;
        _service = service;
        _picker = picker;
    }

    public string Title => "Quản lý nhân viên";

    public bool IsAvailableTo(UserRole role) => role == UserRole.HrAdmin;

    public void Run(UserSession session)
    {
        var options = new[] { "Xem danh sách", "Thêm nhân viên", "Sửa thông tin", "Xóa nhân viên", "Tìm kiếm" };

        while (true)
        {
            var choice = _io.ShowMenu(Title, options);
            if (choice == 0) return;

            _io.Safe(() =>
            {
                switch (choice)
                {
                    case 1: ListAll(); break;
                    case 2: AddEmployee(); break;
                    case 3: UpdateEmployee(); break;
                    case 4: DeleteEmployee(); break;
                    case 5: SearchEmployees(); break;
                }
            });
        }
    }

    private void ListAll() => PrintList(_service.GetAll());

    private void SearchEmployees()
    {
        var keyword = _io.ReadString("Từ khóa (tên, email hoặc phòng ban)");
        PrintList(_service.Search(keyword));
    }

    private void AddEmployee()
    {
        _io.Title("Thêm nhân viên");
        var type = _io.ReadEnum<EmployeeType>("Loại nhân viên", DisplayFormat.EmployeeTypeName);
        var name = _io.ReadString("Họ tên");
        var email = _io.ReadString("Email");

        var salaryLabel = type switch
        {
            EmployeeType.PartTime => "Lương theo giờ (VND)",
            EmployeeType.Intern => "Trợ cấp tháng (VND)",
            _ => "Lương tháng (VND)"
        };
        var salary = _io.ReadDecimal(salaryLabel);

        var contractType = _io.ReadEnum<ContractType>("Loại hợp đồng", DisplayFormat.ContractTypeName);
        var start = _io.ReadDate("Ngày bắt đầu hợp đồng (dd/MM/yyyy)");
        DateOnly? end = contractType == ContractType.FixedTerm
            ? _io.ReadDate("Ngày kết thúc hợp đồng (dd/MM/yyyy)")
            : null;

        var department = _io.ReadString("Phòng ban");
        var allowance = type is EmployeeType.FullTime or EmployeeType.Manager
            ? _io.ReadDecimal("Phụ cấp (VND)", defaultValue: 0)
            : 0m;

        var employee = _service.Add(new NewEmployeeData(
            type, name, email, new Money(salary), contractType, start, end, department, new Money(allowance)));

        _io.Success($"Đã thêm nhân viên: {employee}");
    }

    private void UpdateEmployee()
    {
        var employee = _picker.Pick("Chọn nhân viên cần sửa");
        if (employee is null) return;

        _io.Info(DisplayFormat.FormatEmployeeDetail(employee));
        _io.Info("(Nhấn Enter để giữ nguyên giá trị hiện tại)");

        var name = _io.ReadString($"Họ tên [{employee.FullName}]", allowEmpty: true);
        var email = _io.ReadString($"Email [{employee.Email}]", allowEmpty: true);
        var salary = _io.ReadDecimal("Lương cơ sở (VND)", defaultValue: employee.BaseSalary.Amount);

        _service.UpdateInfo(
            employee.Id,
            name.Length > 0 ? name : employee.FullName,
            email.Length > 0 ? email : employee.Email,
            new Money(salary));

        _io.Success("Đã cập nhật thông tin nhân viên.");
    }

    private void DeleteEmployee()
    {
        var employee = _picker.Pick("Chọn nhân viên cần xóa");
        if (employee is null) return;

        if (!_io.Confirm($"Xóa {employee.FullName}?")) return;

        _service.Delete(employee.Id);
        _io.Success("Đã xóa nhân viên.");
    }

    private void PrintList(IReadOnlyList<Core.Models.Employee> employees)
    {
        _io.Title($"Danh sách nhân viên ({employees.Count})");
        if (employees.Count == 0)
        {
            _io.Info("(Không có nhân viên nào)");
            return;
        }

        foreach (var employee in employees)
            _io.Info(DisplayFormat.FormatEmployeeRow(employee));
    }
}
