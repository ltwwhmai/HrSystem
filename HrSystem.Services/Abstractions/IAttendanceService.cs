using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Services.Abstractions;

/// <summary>UC3: chấm công.</summary>
public interface IAttendanceService
{
    AttendanceRecord Record(Guid employeeId, DateOnly date, decimal hoursWorked);
    IReadOnlyList<AttendanceRecord> GetByPeriod(Guid employeeId, PayPeriod period);
}
