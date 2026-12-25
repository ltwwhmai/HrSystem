using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services;
using HrSystem.Services.Policies;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Services;

public class PayrollServiceTests
{
    private static readonly PayPeriod Dec2026 = new(2026, 12);

    private readonly FakeRepository<Employee> _employees = new();
    private readonly FakeRepository<AttendanceRecord> _attendance = new();
    private readonly FakeRepository<LeaveRequest> _leaves = new();
    private readonly PayrollService _service;

    public PayrollServiceTests()
    {
        var settings = new PayrollSettings();
        _service = new PayrollService(
            _employees,
            new WorkSummaryProvider(_attendance, _leaves),
            new ITaxPolicy[] { new ProgressiveTaxPolicy(settings), new FlatTaxPolicy(settings) },
            new IBonusPolicy[] { new PerformanceBonusPolicy(settings), new NoBonusPolicy() },
            new IInsurancePolicy[] { new StandardInsurancePolicy(settings), new NoInsurancePolicy() });
    }

    [Fact]
    public void Calculate_FullTimeKhongNghiKhongLuong_DungGrossThuongBaoHiemThue() // R7
    {
        // BaseSalary = 22_000_000, Allowance = 0 => Gross = 22_000_000, Bonus = 0
        // Insurance = 10.5% * 22_000_000 = 2_310_000
        // Taxable = 22_000_000 - 2_310_000 - 11_000_000 = 8_690_000
        // Tax = 5_000_000 * 5% + 3_690_000 * 10% = 250_000 + 369_000 = 619_000
        var emp = new FullTimeEmployee("A", "a@company.com", new Money(22_000_000m), TestData.Indefinite());
        _employees.Add(emp);

        var slip = _service.Calculate(emp.Id, Dec2026);

        Assert.Equal(22_000_000m, slip.Gross.Amount);
        Assert.Equal(0m, slip.Bonus.Amount);
        Assert.Equal(2_310_000m, slip.Insurance.Amount);
        Assert.Equal(619_000m, slip.Tax.Amount);
        Assert.Equal(19_071_000m, slip.Net.Amount);
    }

    [Fact]
    public void Calculate_FullTimeNghiKhongLuongDaDuyet_BiTruLuongTheoNgay() // R5
    {
        var emp = new FullTimeEmployee("B", "b@company.com", new Money(22_000_000m), TestData.Indefinite());
        _employees.Add(emp);

        // 2026-12-07 (Mon) -> 2026-12-08 (Tue): 2 ngày làm việc
        var req = new UnpaidLeave(emp.Id, new DateOnly(2026, 12, 7), new DateOnly(2026, 12, 8), "việc riêng");
        req.Approve();
        _leaves.Add(req);

        var slip = _service.Calculate(emp.Id, Dec2026);

        Assert.Equal(20_000_000m, slip.Gross.Amount);
    }

    [Fact]
    public void Calculate_PartTime_TinhTheoTongGioVaThueDongGia() // R7 + đa hình
    {
        var pt = TestData.PartTime(); // 80_000 / giờ
        _employees.Add(pt);
        _attendance.Add(new AttendanceRecord(pt.Id, new DateOnly(2026, 12, 10), 10m));
        _attendance.Add(new AttendanceRecord(pt.Id, new DateOnly(2026, 12, 11), 5m));

        var slip = _service.Calculate(pt.Id, Dec2026);

        // Gross = 15 * 80_000 = 1_200_000; Insurance = 0; Tax = 10% = 120_000
        Assert.Equal(1_200_000m, slip.Gross.Amount);
        Assert.Equal(0m, slip.Insurance.Amount);
        Assert.Equal(120_000m, slip.Tax.Amount);
        Assert.Equal(1_080_000m, slip.Net.Amount);
    }

    [Fact]
    public void Calculate_HopDongHetHanTrongKy_NemPayrollCalculationException() // R8
    {
        var expired = new FullTimeEmployee(
            "C",
            "c@company.com",
            new Money(15_000_000m),
            new FixedTermContract { StartDate = new DateOnly(2024, 1, 1), EndDate = new DateOnly(2025, 12, 31) });
        _employees.Add(expired);

        Assert.Throws<PayrollCalculationException>(() => _service.Calculate(expired.Id, Dec2026));
    }

    [Fact]
    public void Calculate_NhanVienKhongTonTai_NemEmployeeNotFound() =>
        Assert.Throws<EmployeeNotFoundException>(() => _service.Calculate(Guid.NewGuid(), Dec2026));

    [Fact]
    public void CalculateAll_BoQuaNhanVienHetHanTrongKy() // R8
    {
        var active = TestData.FullTime("active@company.com");
        var expired = new FullTimeEmployee(
            "Hết Hạn",
            "exp@company.com",
            new Money(15_000_000m),
            new FixedTermContract { StartDate = new DateOnly(2024, 1, 1), EndDate = new DateOnly(2025, 12, 31) });
        _employees.Add(active);
        _employees.Add(expired);

        var slips = _service.CalculateAll(Dec2026);

        Assert.Single(slips);
        Assert.Equal(active.Id, slips[0].EmployeeId);
    }
}
