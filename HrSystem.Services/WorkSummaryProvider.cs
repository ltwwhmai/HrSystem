using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Services;

/// <summary>
/// Gom dữ liệu chấm công và nghỉ phép thành WorkSummary cho PayrollService.
/// Nhờ lớp này, Employee và PayrollService không phải biết gì về chấm công hay nghỉ phép.
/// </summary>
public sealed class WorkSummaryProvider : IWorkSummaryProvider
{
    private readonly IRepository<AttendanceRecord> _attendance;
    private readonly IRepository<LeaveRequest> _leaves;

    public WorkSummaryProvider(IRepository<AttendanceRecord> attendance, IRepository<LeaveRequest> leaves)
    {
        _attendance = attendance;
        _leaves = leaves;
    }

    public WorkSummary GetWorkSummary(Employee employee, PayPeriod period)
    {
        var hours = _attendance.GetAll()
            .Where(a => a.EmployeeId == employee.Id && a.Date >= period.Start && a.Date <= period.End)
            .Sum(a => a.HoursWorked);

        var unpaidDays = _leaves.GetAll()
            .Where(l => l.EmployeeId == employee.Id && l.Status == LeaveStatus.Approved && !l.IsPaid)
            .Sum(l => l.WorkDaysIn(period));

        return new WorkSummary(period, hours, unpaidDays);
    }
}
