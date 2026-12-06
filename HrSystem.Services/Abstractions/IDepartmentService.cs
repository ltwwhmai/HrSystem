using HrSystem.Core.Models;

namespace HrSystem.Services.Abstractions;

/// <summary>UC2: quản lý phòng ban và điều chuyển nhân viên.</summary>
public interface IDepartmentService
{
    IReadOnlyList<Department> GetDepartments();
    void Transfer(Guid employeeId, string newDepartment);
}
