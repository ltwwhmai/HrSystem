using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Session;
using HrSystem.Core.Common;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp.Menus;

/// <summary>
/// UC4 (gửi đơn) và UC5 (duyệt/từ chối). Mục hiện ra phụ thuộc vai trò:
/// nhân viên/quản lý gửi đơn cho chính mình, HR Admin gửi thay; quản lý và HR Admin được duyệt.
/// Việc "ai có quyền duyệt đơn nào" do LeaveService quyết định, menu không tự kiểm tra.
/// </summary>
public sealed class LeaveMenu : IMenu
{
    private readonly ConsoleIO _io;
    private readonly ILeaveService _leaves;
    private readonly IEmployeeService _employees;
    private readonly EmployeePicker _picker;

    public LeaveMenu(ConsoleIO io, ILeaveService leaves, IEmployeeService employees, EmployeePicker picker)
    {
        _io = io;
        _leaves = leaves;
        _employees = employees;
        _picker = picker;
    }

    public string Title => "Nghỉ phép";

    public bool IsAvailableTo(UserRole role) => true;

    public void Run(UserSession session)
    {
        var actions = BuildActions(session);

        while (true)
        {
            var choice = _io.ShowMenu(Title, actions.Select(a => a.Label).ToList());
            if (choice == 0) return;

            _io.Safe(actions[choice - 1].Run);
        }
    }

    private List<(string Label, Action Run)> BuildActions(UserSession session)
    {
        var actions = new List<(string Label, Action Run)>
        {
            (session.Role == UserRole.HrAdmin ? "Gửi đơn thay nhân viên" : "Gửi đơn nghỉ phép", () => SubmitLeave(session))
        };

        if (session.User is not null)
            actions.Add(("Xem đơn của tôi", () => ViewMine(session.User)));

        if (session.Role is UserRole.HrAdmin or UserRole.Manager)
        {
            actions.Add(("Xem đơn chờ duyệt", ViewPending));
            actions.Add(("Duyệt đơn", () => Decide(session, approve: true)));
            actions.Add(("Từ chối đơn", () => Decide(session, approve: false)));
        }

        return actions;
    }

    private void SubmitLeave(UserSession session)
    {
        var employee = session.User ?? _picker.Pick("Chọn nhân viên nghỉ phép");
        if (employee is null) return;

        var kind = _io.ReadEnum<LeaveKind>("Loại phép", DisplayFormat.LeaveKindName);
        var from = _io.ReadDate("Từ ngày (dd/MM/yyyy)");
        var to = _io.ReadDate("Đến ngày (dd/MM/yyyy)");
        var reason = _io.ReadString("Lý do");

        var request = _leaves.Submit(employee.Id, kind, from, to, reason);
        _io.Success($"Đã gửi đơn ({request.KindName}, {request.WorkDays} ngày làm việc), đang chờ duyệt.");
    }

    private void ViewMine(Employee employee)
    {
        var mine = _leaves.GetByEmployee(employee.Id);
        _io.Title($"Đơn của {employee.FullName} ({mine.Count})");
        foreach (var request in mine)
            _io.Info(DisplayFormat.FormatLeaveRow(request, employee.FullName));
    }

    private void ViewPending()
    {
        var pending = _leaves.GetPending();
        _io.Title($"Đơn chờ duyệt ({pending.Count})");
        foreach (var request in pending)
            _io.Info(DisplayFormat.FormatLeaveRow(request, NameOf(request)));
    }

    private void Decide(UserSession session, bool approve)
    {
        var pending = _leaves.GetPending();
        if (pending.Count == 0)
        {
            _io.Info("Không có đơn nào đang chờ duyệt.");
            return;
        }

        var index = _io.ChooseIndex(
            approve ? "Chọn đơn cần duyệt" : "Chọn đơn cần từ chối",
            pending.Select(r => DisplayFormat.FormatLeaveRow(r, NameOf(r))).ToList());
        if (index < 0) return;

        var request = pending[index];
        var approverId = session.User?.Id;

        if (approve) _leaves.Approve(request.Id, approverId);
        else _leaves.Reject(request.Id, approverId);

        _io.Success(approve ? "Đã duyệt đơn." : "Đã từ chối đơn.");
    }

    private string NameOf(LeaveRequest request) => _employees.GetById(request.EmployeeId).FullName;
}
