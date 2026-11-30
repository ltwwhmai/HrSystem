using System.Text.Json.Serialization;

namespace HrSystem.Core.Models;

/// <summary>Nghỉ ốm: được trả lương.</summary>
public sealed class SickLeave : LeaveRequest
{
    [JsonConstructor]
    private SickLeave() { }

    public SickLeave(Guid employeeId, DateOnly from, DateOnly to, string reason)
        : base(employeeId, from, to, reason) { }

    public override bool IsPaid => true;
    public override string KindName => "Nghỉ ốm";
}
