namespace HrSystem.Core.Configuration;

public sealed class LeaveSettings
{
    /// <summary>Quỹ phép năm tối đa mỗi nhân viên mỗi năm (ngày làm việc).</summary>
    public int AnnualLeaveDaysPerYear { get; set; } = 12;
}
