using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.ConsoleApp.Common;

/// <summary>Định dạng đối tượng thành chuỗi để hiển thị. Chỉ chứa logic trình bày, không có nghiệp vụ.</summary>
public static class DisplayFormat
{
    public static string EmployeeTypeName(EmployeeType type) => type switch
    {
        EmployeeType.FullTime => "Nhân viên chính thức",
        EmployeeType.PartTime => "Nhân viên bán thời gian",
        EmployeeType.Intern => "Thực tập sinh",
        EmployeeType.Manager => "Quản lý",
        _ => type.ToString()
    };

    public static string ContractTypeName(ContractType type) => type switch
    {
        ContractType.Indefinite => "Không thời hạn",
        ContractType.FixedTerm => "Có thời hạn",
        _ => type.ToString()
    };

    public static string LeaveKindName(LeaveKind kind) => kind switch
    {
        LeaveKind.Annual => "Nghỉ phép năm",
        LeaveKind.Sick => "Nghỉ ốm",
        LeaveKind.Unpaid => "Nghỉ không lương",
        _ => kind.ToString()
    };

    public static string LeaveStatusName(LeaveStatus status) => status switch
    {
        LeaveStatus.Pending => "Chờ duyệt",
        LeaveStatus.Approved => "Đã duyệt",
        LeaveStatus.Rejected => "Từ chối",
        _ => status.ToString()
    };

    public static string FormatEmployeeRow(Employee e) =>
        $"{e.FullName,-20} | {e.GetRoleTitle(),-24} | {e.DepartmentName,-14} | {e.BaseSalary}";

    public static string FormatEmployeeDetail(Employee e)
    {
        var contract = e.Contract is FixedTermContract fixedTerm
            ? $"Có thời hạn ({fixedTerm.StartDate:dd/MM/yyyy} - {fixedTerm.EndDate:dd/MM/yyyy})"
            : $"Không thời hạn (từ {e.Contract.StartDate:dd/MM/yyyy})";

        return string.Join(Environment.NewLine,
            $"  Họ tên    : {e.FullName}",
            $"  Chức danh : {e.GetRoleTitle()}",
            $"  Email     : {e.Email}",
            $"  Phòng ban : {e.DepartmentName}",
            $"  Lương cơ sở: {e.BaseSalary}",
            $"  Hợp đồng  : {contract}");
    }

    public static string FormatLeaveRow(LeaveRequest r, string employeeName) =>
        $"{employeeName,-20} | {r.KindName,-16} | {r.From:dd/MM/yyyy} - {r.To:dd/MM/yyyy} " +
        $"({r.WorkDays} ngày làm việc) | {LeaveStatusName(r.Status)} | {r.Reason}";

    public static string FormatPayslip(Payslip p) =>
        string.Join(Environment.NewLine,
            $"Phiếu lương kỳ {p.Period} - {p.EmployeeName}",
            $"  Lương gộp   : {p.Gross}",
            $"  Thưởng      : {p.Bonus}",
            $"  Bảo hiểm    : -{p.Insurance}",
            $"  Thuế TNCN   : -{p.Tax}",
            $"  THỰC NHẬN   : {p.Net}");

    public static string FormatPayslipRow(Payslip p) =>
        $"{p.EmployeeName,-20} | {p.Gross,16} | {p.Bonus,14} | {p.Insurance,14} | {p.Tax,14} | {p.Net,16}";
}
