using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Services.Abstractions;

/// <summary>UC4 và UC5: gửi đơn nghỉ phép, duyệt/từ chối đơn.</summary>
public interface ILeaveService
{
    LeaveRequest Submit(Guid employeeId, LeaveKind kind, DateOnly from, DateOnly to, string reason);

    /// <param name="approverId">Id người duyệt; null nghĩa là HR Admin.</param>
    void Approve(Guid requestId, Guid? approverId);
    void Reject(Guid requestId, Guid? approverId);

    IReadOnlyList<LeaveRequest> GetPending();
    IReadOnlyList<LeaveRequest> GetByEmployee(Guid employeeId);
}
