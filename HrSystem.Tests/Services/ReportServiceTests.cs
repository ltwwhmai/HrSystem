using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Models;
using HrSystem.Services;
using HrSystem.Services.Factories;
using HrSystem.Services.Policies;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Services;

public class ReportServiceTests
{
    private static readonly PayPeriod Dec2026 = new(2026, 12);

    private readonly FakeRepository<Employee> _employees = new();
    private readonly FakeRepository<AttendanceRecord> _attendance = new();
    private readonly FakeRepository<LeaveRequest> _leaves = new();
    private readonly ReportService _service;

    public ReportServiceTests()
    {
        var settings = new PayrollSettings();
        var payrollService = new PayrollService(
            _employees,
            new WorkSummaryProvider(_attendance, _leaves),
            new ITaxPolicy[] { new ProgressiveTaxPolicy(settings), new FlatTaxPolicy(settings) },
            new IBonusPolicy[] { new PerformanceBonusPolicy(settings), new NoBonusPolicy() },
            new IInsurancePolicy[] { new StandardInsurancePolicy(settings), new NoInsurancePolicy() });

        _service = new ReportService(
            payrollService,
            new DepartmentService(_employees),
            new EmployeeService(_employees, new EmployeeFactory()));
    }

    [Fact]
    public void GetCostByDepartment_CongTongNetTheoPhongVaSapXepGiamDan()
    {
        var mgr = TestData.Manager("mgr@company.com");     // Engineering
        var dev = TestData.FullTime("dev@company.com");    // Engineering
        var intern = TestData.Intern("int@company.com");   // Chưa phân phòng (Gross 4tr)
        _employees.Add(mgr);
        _employees.Add(dev);
        _employees.Add(intern);

        var rows = _service.GetCostByDepartment(Dec2026);

        Assert.Equal(2, rows.Count);
        Assert.Equal("Engineering", rows[0].Department);
        Assert.Equal(2, rows[0].Headcount);
        Assert.True(rows[0].TotalNet.Amount > rows[1].TotalNet.Amount);
    }

    [Fact]
    public void GetTopEarners_TraDungSoLuongVaThuTuGiamDan()
    {
        _employees.Add(TestData.Manager("mgr@company.com"));
        _employees.Add(TestData.FullTime("dev@company.com"));
        _employees.Add(TestData.Intern("int@company.com"));

        var top2 = _service.GetTopEarners(Dec2026, 2);

        Assert.Equal(2, top2.Count);
        Assert.True(top2[0].Net.Amount >= top2[1].Net.Amount);
    }

    [Fact]
    public void GetHeadcountByRole_GomTheoChucDanhDaHinh()
    {
        _employees.Add(TestData.Manager("mgr@company.com"));
        _employees.Add(TestData.FullTime("dev1@company.com"));
        _employees.Add(TestData.FullTime("dev2@company.com"));
        _employees.Add(TestData.Intern("int@company.com"));

        var rows = _service.GetHeadcountByRole();

        Assert.Equal(3, rows.Count);
        Assert.Equal("Nhân viên chính thức", rows[0].Role);
        Assert.Equal(2, rows[0].Count);
    }
}
