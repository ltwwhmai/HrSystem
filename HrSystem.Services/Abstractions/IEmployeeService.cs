using HrSystem.Core.Common;
using HrSystem.Core.Models;
using HrSystem.Services.Models;

namespace HrSystem.Services.Abstractions;

/// <summary>UC1: quản lý hồ sơ nhân viên.</summary>
public interface IEmployeeService
{
    Employee Add(NewEmployeeData data);
    Employee GetById(Guid id);
    IReadOnlyList<Employee> GetAll();
    IReadOnlyList<Employee> Search(string keyword);
    void UpdateInfo(Guid id, string fullName, string email, Money baseSalary);
    void Delete(Guid id);
}
