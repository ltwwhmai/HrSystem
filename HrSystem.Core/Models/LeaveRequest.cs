using System.Text.Json.Serialization;
using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;

namespace HrSystem.Core.Models;

/// <summary>
/// Đơn nghỉ phép (abstract). Mỗi loại phép quyết định có được trả lương hay không (đa hình).
/// Trạng thái chỉ đổi qua Approve()/Reject() để đảm bảo đóng gói (Status là private set).
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(AnnualLeave), "annual")]
[JsonDerivedType(typeof(SickLeave), "sick")]
[JsonDerivedType(typeof(UnpaidLeave), "unpaid")]
public abstract class LeaveRequest : IEntity
{
    protected LeaveRequest() { }

    protected LeaveRequest(Guid employeeId, DateOnly from, DateOnly to, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidLeaveException("Phải nhập lý do nghỉ.");

        if (to < from)
            throw new InvalidLeaveException("Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.");

        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        From = from;
        To = to;
        Reason = reason.Trim();
        Status = LeaveStatus.Pending;
    }

    [JsonInclude] public Guid Id { get; private set; }
    [JsonInclude] public Guid EmployeeId { get; private set; }
    [JsonInclude] public DateOnly From { get; private set; }
    [JsonInclude] public DateOnly To { get; private set; }
    [JsonInclude] public string Reason { get; private set; } = string.Empty;
    [JsonInclude] public LeaveStatus Status { get; private set; }

    /// <summary>Phép này có được trả lương không. Lớp con bắt buộc định nghĩa.</summary>
    [JsonIgnore]
    public abstract bool IsPaid { get; }

    /// <summary>Tên loại phép hiển thị.</summary>
    public abstract string KindName { get; }

    /// <summary>Số ngày làm việc (thứ 2 đến thứ 6) trong đơn.</summary>
    [JsonIgnore]
    public int WorkDays => CountWorkDays(From, To);

    public int WorkDaysIn(PayPeriod period) => CountWorkDays(period.Start, period.End);

    /// <summary>Đếm ngày làm việc của đơn nằm trong khoảng [rangeStart, rangeEnd].</summary>
    public int CountWorkDays(DateOnly rangeStart, DateOnly rangeEnd)
    {
        var start = From > rangeStart ? From : rangeStart;
        var end = To < rangeEnd ? To : rangeEnd;
        var count = 0;
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
                count++;
        }
        return count;
    }

    public bool OverlapsWith(LeaveRequest other) => From <= other.To && To >= other.From;

    public void Approve()
    {
        EnsurePending();
        Status = LeaveStatus.Approved;
    }

    public void Reject()
    {
        EnsurePending();
        Status = LeaveStatus.Rejected;
    }

    private void EnsurePending()
    {
        if (Status != LeaveStatus.Pending)
            throw new InvalidLeaveException($"Đơn đã ở trạng thái {Status}, không thể thay đổi.");
    }
}