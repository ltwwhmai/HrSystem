using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;

namespace HrSystem.Services;

/// <summary>
/// UC4, UC5: gửi và duyệt đơn nghỉ phép. Việc "ai được duyệt" giao cho ILeaveApprovalPolicy
/// (ủy quyền), nên đổi quy trình duyệt không phải sửa lớp này.
/// </summary>
public sealed class LeaveService : ILeaveService
{
    private readonly IRepository<LeaveRequest> _leaves;
    private readonly IRepository<Employee> _employees;
    private readonly ILeaveApprovalPolicy _approvalPolicy;
    private readonly LeaveSettings _settings;

    public LeaveService(
        IRepository<LeaveRequest> leaves,
        IRepository<Employee> employees,
        ILeaveApprovalPolicy approvalPolicy,
        LeaveSettings settings)
    {
        _leaves = leaves;
        _employees = employees;
        _approvalPolicy = approvalPolicy;
        _settings = settings;
    }

    /// <summary>
    /// Quy tắc: lý do bắt buộc; không trùng ngày với đơn khác chưa bị từ chối (R11);
    /// phép năm không vượt quỹ phép của năm (R12).
    /// </summary>
    public LeaveRequest Submit(Guid employeeId, LeaveKind kind, DateOnly from, DateOnly to, string reason)
    {
        var employee = GetEmployee(employeeId);

        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidLeaveException("Phải nhập lý do nghỉ.");

        LeaveRequest request = kind switch
        {
            LeaveKind.Annual => new AnnualLeave(employee.Id, from, to, reason.Trim()),
            LeaveKind.Sick => new SickLeave(employee.Id, from, to, reason.Trim()),
            LeaveKind.Unpaid => new UnpaidLeave(employee.Id, from, to, reason.Trim()),
            _ => throw new InvalidLeaveException($"Loại phép '{kind}' chưa được hỗ trợ.")
        };

        var existing = _leaves.GetAll()
            .Where(l => l.EmployeeId == employeeId && l.Status != LeaveStatus.Rejected)
            .ToList();

        if (existing.Any(l => l.OverlapsWith(request)))
            throw new InvalidLeaveException("Khoảng ngày nghỉ bị trùng với một đơn khác.");

        if (kind == LeaveKind.Annual)
            EnsureAnnualBalance(request, existing);

        _leaves.Add(request);
        return request;
    }

    public void Approve(Guid requestId, Guid? approverId) =>
        Decide(requestId, approverId, request => request.Approve());

    public void Reject(Guid requestId, Guid? approverId) =>
        Decide(requestId, approverId, request => request.Reject());

    public IReadOnlyList<LeaveRequest> GetPending() =>
        _leaves.GetAll().Where(l => l.Status == LeaveStatus.Pending).OrderBy(l => l.From).ToList();

    public IReadOnlyList<LeaveRequest> GetByEmployee(Guid employeeId) =>
        _leaves.GetAll().Where(l => l.EmployeeId == employeeId).OrderByDescending(l => l.From).ToList();

    private void Decide(Guid requestId, Guid? approverId, Action<LeaveRequest> decision)
    {
        var request = _leaves.GetById(requestId)
            ?? throw new EntityNotFoundException("đơn nghỉ phép", requestId);
        var requester = GetEmployee(request.EmployeeId);
        var approver = approverId is null ? null : GetEmployee(approverId.Value);

        if (!_approvalPolicy.CanApprove(request, requester, approver))
            throw new InvalidLeaveException("Bạn không có quyền xử lý đơn nghỉ phép này.");

        decision(request);
        _leaves.Update(request);
    }

    private void EnsureAnnualBalance(LeaveRequest request, IReadOnlyList<LeaveRequest> existing)
    {
        var yearStart = new DateOnly(request.From.Year, 1, 1);
        var yearEnd = new DateOnly(request.From.Year, 12, 31);

        var used = existing.OfType<AnnualLeave>().Sum(l => l.CountWorkDays(yearStart, yearEnd));
        var requested = request.CountWorkDays(yearStart, yearEnd);

        if (used + requested > _settings.AnnualLeaveDaysPerYear)
            throw new InvalidLeaveException(
                $"Vượt quỹ phép năm: đã dùng/đang chờ {used} ngày, xin thêm {requested} ngày, " +
                $"quỹ tối đa {_settings.AnnualLeaveDaysPerYear} ngày.");
    }

    private Employee GetEmployee(Guid id) =>
        _employees.GetById(id) ?? throw new EmployeeNotFoundException(id);
}
