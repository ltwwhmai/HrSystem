using System.Text.Json.Serialization;

namespace HrSystem.Core.Models;

/// <summary>Nghỉ phép năm: được trả lương, trừ vào quỹ phép năm.</summary>
public sealed class AnnualLeave : LeaveRequest
{
    [JsonConstructor]
    private AnnualLeave() { }

    public AnnualLeave(Guid employeeId, DateOnly from, DateOnly to, string reason)
        : base(employeeId, from, to, reason) { }

    public override bool IsPaid => true;
    public override string KindName => "Nghỉ phép năm";
}
