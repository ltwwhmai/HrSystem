using HrSystem.Core.Common;
using HrSystem.Core.Models;
using HrSystem.Services.Models;

namespace HrSystem.Services.Abstractions;

/// <summary>UC7: báo cáo thống kê.</summary>
public interface IReportService
{
    IReadOnlyList<DepartmentCostRow> GetCostByDepartment(PayPeriod period);
    IReadOnlyList<Payslip> GetTopEarners(PayPeriod period, int count);
    IReadOnlyList<RoleCountRow> GetHeadcountByRole();
}
