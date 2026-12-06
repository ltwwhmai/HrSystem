using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Services.Abstractions;

/// <summary>UC6: tính lương.</summary>
public interface IPayrollService
{
    Payslip Calculate(Guid employeeId, PayPeriod period);

    /// <summary>Tính cho mọi nhân viên có hợp đồng còn hiệu lực trong kỳ.</summary>
    IReadOnlyList<Payslip> CalculateAll(PayPeriod period);
}
