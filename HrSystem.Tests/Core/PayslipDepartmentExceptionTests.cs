using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Core;

public class PayslipTests
{
    [Fact]
    public void Net_BangGrossCongThuongTruBaoHiemThue()
    {
        var p = new Payslip(Guid.NewGuid(), "An", new PayPeriod(2026, 5),
            Gross: new Money(20_000_000m), Bonus: new Money(2_000_000m),
            Insurance: new Money(2_100_000m), Tax: new Money(900_000m));

        Assert.Equal(new Money(19_000_000m), p.Net);
    }

    [Fact]
    public void Payslip_BatBien_ChoPhepSaoChepVoiThayDoi()
    {
        var a = new Payslip(Guid.NewGuid(), "An", new PayPeriod(2026, 5),
            new Money(10m), Money.Zero, Money.Zero, Money.Zero);
        var b = a with { Gross = new Money(20m) };

        Assert.Equal(new Money(10m), a.Net);
        Assert.Equal(new Money(20m), b.Net);
    }
}

public class DepartmentTests
{
    [Fact]
    public void ThemNhanVien_TangSiSo()
    {
        var d = new Department("Engineering");
        d.AddEmployee(TestData.FullTime("a@x.com"));
        d.AddEmployee(TestData.Intern("b@x.com"));

        Assert.Equal(2, d.GetHeadcount());
        Assert.Equal("Engineering", d.Name);
        Assert.IsAssignableFrom<IOrgUnit>(d);
    }

    [Fact]
    public void GetTotalCost_CongChiPhiTungNguoiTheoHamTruyenVao()
    {
        var d = new Department("X");
        d.AddEmployee(TestData.FullTime("a@x.com"));
        d.AddEmployee(TestData.Intern("b@x.com"));

        var total = d.GetTotalCost(e => e.BaseSalary);

        Assert.Equal(new Money(24_000_000m), total);
    }

    [Fact]
    public void PhongTrong_ChiPhiBang0()
        => Assert.Equal(Money.Zero, new Department("X").GetTotalCost(e => e.BaseSalary));

    [Fact]
    public void Employees_KhongTheSuaTuBenNgoai()
    {
        var d = new Department("X");
        d.AddEmployee(TestData.FullTime());

        var list = d.Employees;

        Assert.False(list is List<Employee>);
        Assert.Throws<NotSupportedException>(() => ((IList<Employee>)list).Add(TestData.Intern()));
        Assert.Equal(1, d.GetHeadcount());
    }
}

public class ExceptionHierarchyTests
{
    [Fact]
    public void EmployeeNotFound_LaEntityNotFound_VaLaHrException()
    {
        var ex = new EmployeeNotFoundException(Guid.NewGuid());

        Assert.IsAssignableFrom<EntityNotFoundException>(ex);
        Assert.IsAssignableFrom<HrException>(ex);
        Assert.IsAssignableFrom<Exception>(ex);
    }

    [Fact]
    public void MoiLoiNghiepVu_KeThuaTuHrException()
    {
        Assert.IsAssignableFrom<HrException>(new DuplicateEmployeeException("a@x.com"));
        Assert.IsAssignableFrom<HrException>(new InvalidEmployeeDataException("x"));
        Assert.IsAssignableFrom<HrException>(new InvalidLeaveException("x"));
        Assert.IsAssignableFrom<HrException>(new PayrollCalculationException("x"));
        Assert.IsAssignableFrom<HrException>(new AttendanceException("x"));
    }

    [Fact]
    public void Message_ChuaThongTinHuuIch()
    {
        var id = Guid.NewGuid();
        Assert.Contains(id.ToString(), new EmployeeNotFoundException(id).Message);
        Assert.Contains("a@x.com", new DuplicateEmployeeException("a@x.com").Message);
    }

    [Fact]
    public void HrException_GiuNguyenInnerException()
    {
        var inner = new InvalidOperationException("goc");
        var ex = new HrException("boc", inner);
        Assert.Same(inner, ex.InnerException);
    }
}
