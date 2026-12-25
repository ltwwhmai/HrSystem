using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Services;

public class DepartmentServiceTests
{
    private readonly FakeRepository<Employee> _employees = new();
    private readonly DepartmentService _service;

    public DepartmentServiceTests() => _service = new DepartmentService(_employees);

    [Fact]
    public void GetDepartments_GomNhomTheoPhongBanVaSapXep()
    {
        _employees.Add(TestData.FullTime("dev1@company.com"));   // Engineering
        _employees.Add(TestData.Manager("mgr@company.com"));     // Engineering
        _employees.Add(TestData.PartTime("sale1@company.com"));  // Sales

        var depts = _service.GetDepartments();

        Assert.Equal(2, depts.Count);
        Assert.Equal("Engineering", depts[0].Name);
        Assert.Equal(2, depts[0].GetHeadcount());
        Assert.Equal("Sales", depts[1].Name);
        Assert.Equal(1, depts[1].GetHeadcount());
    }

    [Fact]
    public void Transfer_DoiPhongBan_VaDongBoTeamSizeHaiPhong() // R14
    {
        var engMgr = TestData.Manager("eng.mgr@company.com");
        var salesMgr = TestData.Manager("sales.mgr@company.com");
        salesMgr.DepartmentName = "Sales";
        var dev = TestData.FullTime("dev@company.com"); // Engineering

        _employees.Add(engMgr);
        _employees.Add(salesMgr);
        _employees.Add(dev);

        _service.Transfer(dev.Id, "  Sales  ");

        Assert.Equal("Sales", _employees.GetById(dev.Id)!.DepartmentName);
        Assert.Equal(0, ((Manager)_employees.GetById(engMgr.Id)!).TeamSize);
        Assert.Equal(1, ((Manager)_employees.GetById(salesMgr.Id)!).TeamSize);
    }

    [Fact]
    public void Transfer_TenPhongTrong_NemInvalidEmployeeData()
    {
        var dev = TestData.FullTime();
        _employees.Add(dev);

        Assert.Throws<InvalidEmployeeDataException>(() => _service.Transfer(dev.Id, "   "));
    }

    [Fact]
    public void Transfer_NhanVienKhongTonTai_NemEmployeeNotFound() =>
        Assert.Throws<EmployeeNotFoundException>(() => _service.Transfer(Guid.NewGuid(), "Sales"));
}
