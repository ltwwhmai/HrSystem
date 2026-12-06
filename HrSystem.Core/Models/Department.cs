using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>
/// Phòng ban, implement IOrgUnit (điểm neo cho Composite sau này).
/// Là đối tượng "đang chạy" (không lưu file): DepartmentService dựng lại từ danh sách
/// nhân viên theo Employee.DepartmentName.
/// Đóng gói: danh sách nhân viên là private, bên ngoài chỉ đọc qua IReadOnlyList.
/// </summary>
public sealed class Department : IOrgUnit
{
    private readonly List<Employee> _employees = new();

    public Department(string name) => Name = name;

    public string Name { get; }

    public IReadOnlyList<Employee> Employees => _employees.AsReadOnly();

    public void AddEmployee(Employee employee) => _employees.Add(employee);

    public int GetHeadcount() => _employees.Count;

    public Money GetTotalCost(Func<Employee, Money> costOf) =>
        Money.Sum(_employees.Select(costOf));
}
