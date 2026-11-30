using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>Phiếu lương của một nhân viên trong một kỳ. Bất biến (record).</summary>
public sealed record Payslip(
    Guid EmployeeId,
    string EmployeeName,
    PayPeriod Period,
    Money Gross,
    Money Bonus,
    Money Insurance,
    Money Tax)
{
    /// <summary>Thực nhận = gross + thưởng - bảo hiểm - thuế.</summary>
    public Money Net => Gross + Bonus - Insurance - Tax;
}
