using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services;
using HrSystem.Services.Factories;
using HrSystem.Services.Models;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Services;

public class EmployeeServiceTests
{
    private readonly FakeRepository<Employee> _employees = new();
    private readonly EmployeeService _service;

    public EmployeeServiceTests() =>
        _service = new EmployeeService(_employees, new EmployeeFactory());

    private static NewEmployeeData SampleData(
        EmployeeType type = EmployeeType.FullTime,
        string email = "nv@company.com",
        string department = "Engineering") =>
        new(
            Type: type,
            FullName: "Nguyễn Văn Mới",
            Email: email,
            BaseSalary: new Money(20_000_000m),
            ContractType: ContractType.Indefinite,
            ContractStart: TestData.ContractStart,
            ContractEnd: null,
            Department: department,
            Allowance: new Money(1_000_000m));

    [Fact]
    public void ThemNhanVien_TaoDungLoaiVaLuuXuongKho()
    {
        var added = _service.Add(SampleData(EmployeeType.Intern, "intern@company.com", "QA"));

        Assert.IsType<Intern>(added);
        Assert.NotNull(_employees.GetById(added.Id));
    }

    [Fact]
    public void ThemNhanVien_TrungEmail_NemDuplicateEmployee() // R6
    {
        _service.Add(SampleData(email: "dup@company.com"));

        Assert.Throws<DuplicateEmployeeException>(() =>
            _service.Add(SampleData(email: "  DUP@company.com ")));
    }

    [Fact]
    public void ThemNhanVien_DongBoTeamSizeChoQuanLyCungPhong() // R14
    {
        var mgr = _service.Add(SampleData(EmployeeType.Manager, "mgr@company.com", "Engineering"));
        _service.Add(SampleData(EmployeeType.FullTime, "dev1@company.com", "Engineering"));
        _service.Add(SampleData(EmployeeType.FullTime, "dev2@company.com", "Sales"));

        var reloadedMgr = Assert.IsType<Manager>(_employees.GetById(mgr.Id));
        Assert.Equal(1, reloadedMgr.TeamSize);
    }

    [Fact]
    public void TimKiem_TheoTenEmailHoacPhongBan_KhongPhanBietHoaThuong()
    {
        _service.Add(SampleData(EmployeeType.FullTime, "an@company.com", "Engineering"));
        _service.Add(SampleData(EmployeeType.PartTime, "binh@company.com", "Sales"));

        Assert.Single(_service.Search("SALES"));
        Assert.Single(_service.Search("an@company"));
        Assert.Equal(2, _service.Search("").Count);
    }

    [Fact]
    public void CapNhatThongTin_ThanhCong_VaTuChoiNeuTrungEmail()
    {
        var e1 = _service.Add(SampleData(email: "e1@company.com"));
        _service.Add(SampleData(email: "e2@company.com"));

        _service.UpdateInfo(e1.Id, "Tên Mới", "e1.new@company.com", new Money(25_000_000m));
        var updated = _service.GetById(e1.Id);
        Assert.Equal("Tên Mới", updated.FullName);
        Assert.Equal("e1.new@company.com", updated.Email);
        Assert.Equal(25_000_000m, updated.BaseSalary.Amount);

        Assert.Throws<DuplicateEmployeeException>(() =>
            _service.UpdateInfo(e1.Id, "Tên Mới", "e2@company.com", new Money(25_000_000m)));
    }

    [Fact]
    public void XoaNhanVien_XoaKhoiKho_VaCapNhatTeamSize() // R14
    {
        var mgr = _service.Add(SampleData(EmployeeType.Manager, "mgr@company.com", "Engineering"));
        var dev = _service.Add(SampleData(EmployeeType.FullTime, "dev@company.com", "Engineering"));

        _service.Delete(dev.Id);

        Assert.Null(_employees.GetById(dev.Id));
        var reloadedMgr = Assert.IsType<Manager>(_employees.GetById(mgr.Id));
        Assert.Equal(0, reloadedMgr.TeamSize);
    }

    [Fact]
    public void GetById_KhongTonTai_NemEmployeeNotFound() =>
        Assert.Throws<EmployeeNotFoundException>(() => _service.GetById(Guid.NewGuid()));
}
