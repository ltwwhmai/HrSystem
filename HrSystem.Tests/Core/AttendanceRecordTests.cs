using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;

namespace HrSystem.Tests.Core;

public class AttendanceRecordTests
{
    private static readonly DateOnly Day = new(2026, 5, 4);

    [Fact]
    public void GioLamAm_NemLoi()
        => Assert.Throws<AttendanceException>(() => new AttendanceRecord(Guid.NewGuid(), Day, -1m));

    [Fact]
    public void GioLamTren24_NemLoi()
        => Assert.Throws<AttendanceException>(() => new AttendanceRecord(Guid.NewGuid(), Day, 24.5m));

    [Fact]
    public void GioLamBien0Va24_HopLe()
    {
        Assert.Equal(0m, new AttendanceRecord(Guid.NewGuid(), Day, 0m).HoursWorked);
        Assert.Equal(24m, new AttendanceRecord(Guid.NewGuid(), Day, 24m).HoursWorked);
    }

    [Fact]
    public void GioLamLe_HopLe_VaLuuDayDu()
    {
        var emp = Guid.NewGuid();
        var r = new AttendanceRecord(emp, Day, 7.5m);
        Assert.Equal(7.5m, r.HoursWorked);
        Assert.Equal(emp, r.EmployeeId);
        Assert.Equal(Day, r.Date);
        Assert.NotEqual(Guid.Empty, r.Id);
    }
}
