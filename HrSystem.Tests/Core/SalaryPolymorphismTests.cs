using HrSystem.Core.Common;
using HrSystem.Core.Models;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Core;

/// <summary>Cây kế thừa + đa hình CalculateGrossSalary (R5).</summary>
public class SalaryPolymorphismTests
{
    private static readonly PayPeriod Period = new(2026, 5);
    private static WorkSummary Work(decimal hours = 0, int unpaid = 0) => new(Period, hours, unpaid);

    private static FullTimeEmployee FullTime22M()
    {
        var e = TestData.FullTime();
        e.BaseSalary = new Money(22_000_000m);
        e.Allowance = new Money(2_000_000m);
        return e;
    }

    [Fact]
    public void ChinhThuc_KhongNghiKhongLuong_GrossBangLuongCongPhuCap()
        => Assert.Equal(new Money(24_000_000m), FullTime22M().CalculateGrossSalary(Work()));

    [Fact]
    public void ChinhThuc_Nghi2NgayKhongLuong_BiTru2Trieu()
        => Assert.Equal(new Money(22_000_000m), FullTime22M().CalculateGrossSalary(Work(unpaid: 2)));

    [Fact]
    public void ChinhThuc_NghiKhongLuong_TruChinhXacKhongMatLe()
    {
        var e = TestData.FullTime();
        e.BaseSalary = new Money(20_000_000m);
        e.Allowance = Money.Zero;
        // 20.000.000 x 1 / 22 = 909.090,909... -> làm tròn 909.091
        Assert.Equal(new Money(20_000_000m - 909_091m), e.CalculateGrossSalary(Work(unpaid: 1)));
    }

    [Fact]
    public void BanThoiGian_LuongBangGioNhanTongGio()
    {
        var e = TestData.PartTime();
        e.BaseSalary = new Money(100_000m);
        Assert.Equal(new Money(8_000_000m), e.CalculateGrossSalary(Work(hours: 80)));
    }

    [Fact]
    public void BanThoiGian_0Gio_LuongBang0()
        => Assert.Equal(Money.Zero, TestData.PartTime().CalculateGrossSalary(Work(hours: 0)));

    [Fact]
    public void ThucTapSinh_LuongCoDinhDuGioHayNgayNghiNaoCung()
    {
        var e = TestData.Intern();
        Assert.Equal(e.BaseSalary, e.CalculateGrossSalary(Work()));
        Assert.Equal(e.BaseSalary, e.CalculateGrossSalary(Work(hours: 200, unpaid: 10)));
    }

    [Fact]
    public void QuanLy_CongThem500kNhanTeamSize()
    {
        var m = TestData.Manager();
        var truoc = m.CalculateGrossSalary(Work());
        m.TeamSize = 4;
        Assert.Equal(truoc + new Money(2_000_000m), m.CalculateGrossSalary(Work()));
    }

    [Fact]
    public void QuanLy_TeamSize0_BangChinhThuc()
    {
        var m = TestData.Manager();
        var f = new FullTimeEmployee("F", "f@x.com", m.BaseSalary, TestData.Indefinite()) { Allowance = m.Allowance };
        Assert.Equal(f.CalculateGrossSalary(Work()), m.CalculateGrossSalary(Work()));
    }

    [Fact]
    public void QuanLy_ThayTheDuocChinhThuc_Liskov()
    {
        FullTimeEmployee asParent = TestData.Manager();
        Assert.IsType<Manager>(asParent);
        Assert.Equal("Quản lý", asParent.GetRoleTitle());
    }

    [Fact]
    public void DaHinh_ListEmployee_MoiLoaiRaKetQuaRieng()
    {
        var manager = TestData.Manager();
        manager.TeamSize = 2;
        var staff = new List<Employee>
        {
            FullTime22M(),
            TestData.PartTime(),   // 80.000/giờ
            TestData.Intern(),     // 4.000.000
            manager                // 30M + 3M + 2 x 500k
        };

        var gross = staff.Select(s => s.CalculateGrossSalary(Work(hours: 100))).ToList();

        Assert.Equal(new Money(24_000_000m), gross[0]);
        Assert.Equal(new Money(8_000_000m), gross[1]);
        Assert.Equal(new Money(4_000_000m), gross[2]);
        Assert.Equal(new Money(34_000_000m), gross[3]);
    }

    [Fact]
    public void ChucDanh_MoiLoaiMotKieu()
    {
        Assert.Equal("Nhân viên chính thức", TestData.FullTime().GetRoleTitle());
        Assert.Equal("Nhân viên bán thời gian", TestData.PartTime().GetRoleTitle());
        Assert.Equal("Thực tập sinh", TestData.Intern().GetRoleTitle());
        Assert.Equal("Quản lý", TestData.Manager().GetRoleTitle());
    }

    [Fact]
    public void Intern_LaSealed()
        => Assert.True(typeof(Intern).IsSealed);

    [Fact]
    public void Employee_LaAbstract()
        => Assert.True(typeof(Employee).IsAbstract);
}
