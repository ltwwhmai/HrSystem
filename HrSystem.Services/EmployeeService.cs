using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;
using HrSystem.Services.Internal;
using HrSystem.Services.Models;

namespace HrSystem.Services;

/// <summary>UC1: quản lý hồ sơ nhân viên. Chỉ phụ thuộc interface (repository, factory).</summary>
public sealed class EmployeeService : IEmployeeService
{
    private readonly IRepository<Employee> _employees;
    private readonly IEmployeeFactory _factory;

    public EmployeeService(IRepository<Employee> employees, IEmployeeFactory factory)
    {
        _employees = employees;
        _factory = factory;
    }

    /// <summary>Quy tắc R6: email không được trùng.</summary>
    public Employee Add(NewEmployeeData data)
    {
        var employee = _factory.Create(data);
        EnsureEmailUnique(employee.Email, excludeId: null);

        _employees.Add(employee);
        TeamSizeSynchronizer.Sync(_employees);
        return employee;
    }

    public Employee GetById(Guid id) =>
        _employees.GetById(id) ?? throw new EmployeeNotFoundException(id);

    public IReadOnlyList<Employee> GetAll() =>
        _employees.GetAll().OrderBy(e => e.FullName).ToList();

    /// <summary>Tìm theo họ tên, email hoặc phòng ban (không phân biệt hoa thường).</summary>
    public IReadOnlyList<Employee> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return GetAll();

        var key = keyword.Trim();
        return GetAll()
            .Where(e => Contains(e.FullName, key) || Contains(e.Email, key) || Contains(e.DepartmentName, key))
            .ToList();
    }

    public void UpdateInfo(Guid id, string fullName, string email, Money baseSalary)
    {
        // Repository trả về bản sao mới đọc từ file, nên nếu dữ liệu mới bị từ chối
        // (setter ném lỗi, email trùng) thì bản sao bị bỏ đi và không có gì bị thay đổi.
        var employee = GetById(id);
        employee.FullName = fullName;
        employee.Email = email;
        employee.BaseSalary = baseSalary;
        EnsureEmailUnique(employee.Email, excludeId: id);
        _employees.Update(employee);
    }

    public void Delete(Guid id)
    {
        GetById(id);
        _employees.Delete(id);
        TeamSizeSynchronizer.Sync(_employees);
    }

    private void EnsureEmailUnique(string email, Guid? excludeId)
    {
        var duplicated = _employees.GetAll().Any(e =>
            e.Id != excludeId && string.Equals(e.Email, email, StringComparison.OrdinalIgnoreCase));

        if (duplicated)
            throw new DuplicateEmployeeException(email);
    }

    private static bool Contains(string source, string key) =>
        source.Contains(key, StringComparison.OrdinalIgnoreCase);
}
