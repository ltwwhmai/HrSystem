using HrSystem.Core.Abstractions;
using HrSystem.Core.Models;

namespace HrSystem.Services.Policies;

/// <summary>
/// Quy tắc duyệt phép bản lõi (R13):
/// - HR Admin (approver = null) duyệt được mọi đơn;
/// - Manager chỉ duyệt đơn của người cùng phòng, và không tự duyệt đơn của mình.
/// Sau này có thể thay bằng chuỗi nhiều cấp duyệt (Chain of Responsibility).
/// </summary>
public sealed class SimpleApprovalPolicy : ILeaveApprovalPolicy
{
    public bool CanApprove(LeaveRequest request, Employee requester, Employee? approver)
    {
        if (approver is null)
            return true;

        if (approver.Id == requester.Id)
            return false;

        return approver is Manager && approver.DepartmentName == requester.DepartmentName;
    }
}
