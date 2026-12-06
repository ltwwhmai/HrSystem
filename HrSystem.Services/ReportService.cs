using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;
using HrSystem.Services.Models;

namespace HrSystem.Services;

/// <summary>UC7: báo cáo thống kê, dùng LINQ trên dữ liệu do các Service khác cung cấp.</summary>
public sealed class ReportService : IReportService
{
    private readonly IPayrollService _payroll;
    private readonly IDepartmentService _departments;
    private readonly IEmployeeService _employees;

    public ReportService(IPayrollService payroll, IDepartmentService departments, IEmployeeService employees)
    {
        _payroll = payroll;
        _departments = departments;
        _employees = employees;
    }

    public IReadOnlyList<DepartmentCostRow> GetCostByDepartment(PayPeriod period)
    {
        var netById = _payroll.CalculateAll(period).ToDictionary(p => p.EmployeeId, p => p.Net);

        return _departments.GetDepartments()
            .Select(department =>
            {
                // Làm việc qua IOrgUnit: sau này Company/Team cũng dùng được cùng đoạn code này (Composite).
                IOrgUnit unit = department;
                return new DepartmentCostRow(
                    unit.Name,
                    unit.GetHeadcount(),
                    unit.GetTotalCost(employee => netById.GetValueOrDefault(employee.Id)));
            })
            .OrderByDescending(row => row.TotalNet.Amount)
            .ToList();
    }

    public IReadOnlyList<Payslip> GetTopEarners(PayPeriod period, int count) =>
        _payroll.CalculateAll(period)
            .OrderByDescending(p => p.Net.Amount)
            .Take(Math.Max(count, 0))
            .ToList();

    /// <summary>Gom theo chức danh: GetRoleTitle() là virtual nên mỗi lớp con trả về tên riêng (đa hình).</summary>
    public IReadOnlyList<RoleCountRow> GetHeadcountByRole() =>
        _employees.GetAll()
            .GroupBy(e => e.GetRoleTitle())
            .Select(g => new RoleCountRow(g.Key, g.Count()))
            .OrderByDescending(r => r.Count)
            .ToList();
}
