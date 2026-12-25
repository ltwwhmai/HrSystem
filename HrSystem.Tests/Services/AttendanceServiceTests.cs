using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Services;

public class AttendanceServiceTests
{
    private readonly FakeRepository<AttendanceRecord> _records = new();
    private readonly FakeRepository<Employee> _employees = new();
    private readonly AttendanceService _service;

    public AttendanceServiceTests() => _service = new AttendanceService(_records, _employees);

    [Fact]
    public void Record_HopLe_LuuBanGhiXuongKho()
    {
        var emp = TestData.FullTime();
        _employees.Add(emp);
        var date = new DateOnly(2026, 12, 10);

        var rec = _service.Record(emp.Id, date, 8m);

        Assert.Equal(8m, _records.GetById(rec.Id)!.HoursWorked);
    }

    [Fact]
    public void Record_HopDongChuaHieuLucHoacHetHan_NemAttendanceException() // R9
    {
        var emp = TestData.PartTime(); // FixedTerm: 2024-01-01 -> 2027-12-31
        _employees.Add(emp);

        Assert.Throws<AttendanceException>(() =>
            _service.Record(emp.Id, new DateOnly(2023, 12, 31), 8m));
        Assert.Throws<AttendanceException>(() =>
            _service.Record(emp.Id, new DateOnly(2028, 1, 1), 8m));
    }

    [Fact]
    public void Record_TrungNgay_NemAttendanceException() // R10
    {
        var emp = TestData.FullTime();
        _employees.Add(emp);
        var date = new DateOnly(2026, 12, 10);
        _service.Record(emp.Id, date, 8m);

        Assert.Throws<AttendanceException>(() => _service.Record(emp.Id, date, 4m));
    }

    [Fact]
    public void Record_NhanVienKhongTonTai_NemEmployeeNotFound() =>
        Assert.Throws<EmployeeNotFoundException>(() =>
            _service.Record(Guid.NewGuid(), new DateOnly(2026, 12, 10), 8m));

    [Fact]
    public void GetByPeriod_ChiTraBanGhiTrongKyLuongVaSapXepTheoNgay()
    {
        var emp = TestData.FullTime();
        _employees.Add(emp);
        _service.Record(emp.Id, new DateOnly(2026, 11, 30), 8m);
        _service.Record(emp.Id, new DateOnly(2026, 12, 15), 8m);
        _service.Record(emp.Id, new DateOnly(2026, 12, 5), 6m);

        var list = _service.GetByPeriod(emp.Id, new PayPeriod(2026, 12));

        Assert.Equal(2, list.Count);
        Assert.Equal(new DateOnly(2026, 12, 5), list[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 15), list[1].Date);
    }
}
