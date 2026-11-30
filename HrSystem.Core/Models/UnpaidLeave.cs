using System.Text.Json.Serialization;

namespace HrSystem.Core.Models;

/// <summary>Nghỉ không lương: bị trừ lương khi tính lương (xem FullTimeEmployee).</summary>
public sealed class UnpaidLeave : LeaveRequest
{
    [JsonConstructor]
    private UnpaidLeave() { }

    public UnpaidLeave(Guid employeeId, DateOnly from, DateOnly to, string reason)
        : base(employeeId, from, to, reason) { }

    public override bool IsPaid => false;
    public override string KindName => "Nghỉ không lương";
}
