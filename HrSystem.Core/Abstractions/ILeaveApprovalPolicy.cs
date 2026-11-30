using HrSystem.Core.Models;

namespace HrSystem.Core.Abstractions;

/// <summary>
/// Quy tắc "ai được duyệt đơn nghỉ phép này". ĐIỂM NEO cho Chain of Responsibility:
/// bản lõi chỉ có SimpleApprovalPolicy, sau này thay bằng chuỗi TeamLead -> Manager -> HR
/// mà LeaveService chỉ đổi cách tiêm dependency.
/// </summary>
public interface ILeaveApprovalPolicy
{
    /// <param name="approver">Người duyệt; null nghĩa là HR Admin (không gắn với nhân viên nào).</param>
    bool CanApprove(LeaveRequest request, Employee requester, Employee? approver);
}
