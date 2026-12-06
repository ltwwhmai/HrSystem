using HrSystem.Core.Common;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;
using HrSystem.Services.Models;

namespace HrSystem.Services;

/// <summary>
/// Nạp bộ dữ liệu mẫu (11 nhân viên, 3 phòng ban, chấm công và nghỉ phép của tháng trước)
/// để demo ngay. Mọi thao tác đi qua Service nên vẫn được kiểm tra quy tắc nghiệp vụ.
/// </summary>
public sealed class DemoDataSeeder : IDemoDataSeeder
{
    private static readonly DateOnly DefaultStart = new(2024, 1, 1);
    private static readonly DateOnly DefaultEnd = new(2028, 12, 31);

    private readonly IEmployeeService _employees;
    private readonly IAttendanceService _attendance;
    private readonly ILeaveService _leaves;

    public DemoDataSeeder(IEmployeeService employees, IAttendanceService attendance, ILeaveService leaves)
    {
        _employees = employees;
        _attendance = attendance;
        _leaves = leaves;
    }

    public int Seed()
    {
        if (_employees.GetAll().Count > 0)
            return 0;

        var eng = "Engineering";
        var sales = "Sales";
        var hr = "Nhân sự";

        _employees.Add(Full(EmployeeType.Manager, "Nguyễn Văn An", "an.nguyen@company.com", 30_000_000, eng, 3_000_000));
        var binh = _employees.Add(Full(EmployeeType.FullTime, "Trần Thị Bình", "binh.tran@company.com", 20_000_000, eng));
        var cuong = _employees.Add(Full(EmployeeType.FullTime, "Lê Văn Cường", "cuong.le@company.com", 18_000_000, eng, 1_000_000));
        _employees.Add(Fixed(EmployeeType.Intern, "Phạm Thị Dung", "dung.pham@company.com", 4_000_000, eng));
        var em = _employees.Add(Fixed(EmployeeType.PartTime, "Hoàng Văn Em", "em.hoang@company.com", 80_000, eng));

        _employees.Add(Full(EmployeeType.Manager, "Đỗ Thị Hoa", "hoa.do@company.com", 28_000_000, sales, 2_000_000));
        _employees.Add(Full(EmployeeType.FullTime, "Vũ Minh Khang", "khang.vu@company.com", 15_000_000, sales));
        _employees.Add(Full(EmployeeType.FullTime, "Ngô Thu Lan", "lan.ngo@company.com", 16_000_000, sales));
        var minh = _employees.Add(Fixed(EmployeeType.PartTime, "Bùi Quang Minh", "minh.bui@company.com", 70_000, sales));

        _employees.Add(Full(EmployeeType.Manager, "Phan Thanh Nga", "nga.phan@company.com", 25_000_000, hr, 2_000_000));
        _employees.Add(Full(EmployeeType.FullTime, "Đặng Văn Oanh", "oanh.dang@company.com", 14_000_000, hr));

        var today = DateOnly.FromDateTime(DateTime.Today);
        var lastMonth = today.AddMonths(-1);
        var period = new PayPeriod(lastMonth.Year, lastMonth.Month);

        // Nhân viên bán thời gian: 4 giờ mỗi ngày làm việc của tháng trước.
        foreach (var partTimer in new[] { em, minh })
        {
            for (var day = period.Start; day <= period.End; day = day.AddDays(1))
            {
                if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) continue;
                _attendance.Record(partTimer.Id, day, 4m);
            }
        }

        // Cường nghỉ không lương 2 ngày làm việc trong tháng trước (đã duyệt) -> bị trừ lương.
        var unpaidStart = NextWeekday(new DateOnly(period.Year, period.Month, 10));
        var unpaid = _leaves.Submit(cuong.Id, LeaveKind.Unpaid, unpaidStart, NextWeekday(unpaidStart.AddDays(1)), "Việc gia đình");
        _leaves.Approve(unpaid.Id, null);

        // Bình có một đơn phép năm đang chờ duyệt.
        var annualStart = NextWeekday(today.AddDays(7));
        _leaves.Submit(binh.Id, LeaveKind.Annual, annualStart, NextWeekday(annualStart.AddDays(1)), "Du lịch");

        return _employees.GetAll().Count;
    }

    private static NewEmployeeData Full(EmployeeType type, string name, string email, decimal salary, string department, decimal allowance = 0) =>
        new(type, name, email, new Money(salary), ContractType.Indefinite, DefaultStart, null, department, new Money(allowance));

    private static NewEmployeeData Fixed(EmployeeType type, string name, string email, decimal salary, string department) =>
        new(type, name, email, new Money(salary), ContractType.FixedTerm, DefaultStart, DefaultEnd, department);

    private static DateOnly NextWeekday(DateOnly date)
    {
        while (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            date = date.AddDays(1);
        return date;
    }
}
