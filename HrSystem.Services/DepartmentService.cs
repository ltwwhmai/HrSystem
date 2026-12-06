using HrSystem.Core.Abstractions;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;
using HrSystem.Services.Internal;

namespace HrSystem.Services;

/// <summary>UC2: dựng danh sách phòng ban từ nhân viên và điều chuyển nhân viên.</summary>
public sealed class DepartmentService : IDepartmentService
{
    private readonly IRepository<Employee> _employees;

    public DepartmentService(IRepository<Employee> employees) => _employees = employees;

    public IReadOnlyList<Department> GetDepartments() =>
        _employees.GetAll()
            .GroupBy(e => e.DepartmentName)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var department = new Department(g.Key);
                foreach (var employee in g.OrderBy(e => e.FullName))
                    department.AddEmployee(employee);
                return department;
            })
            .ToList();

    public void Transfer(Guid employeeId, string newDepartment)
    {
        if (string.IsNullOrWhiteSpace(newDepartment))
            throw new InvalidEmployeeDataException("Tên phòng ban không được để trống.");

        var employee = _employees.GetById(employeeId) ?? throw new EmployeeNotFoundException(employeeId);
        employee.DepartmentName = newDepartment.Trim();
        _employees.Update(employee);
        TeamSizeSynchronizer.Sync(_employees);
    }
}
