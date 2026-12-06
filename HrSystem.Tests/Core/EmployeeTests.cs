using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Core;

/// <summary>R1, R2 và đóng gói của Employee.</summary>
public class EmployeeTests
{
    [Fact]
    public void Email_HopLe_DuocLuuChuThuong()
    {
        var e = TestData.FullTime();
        e.Email = "Abc@Gmail.COM";
        Assert.Equal("abc@gmail.com", e.Email);
    }

    [Fact]
    public void Email_CoKhoangTrangDauCuoi_DuocCat()
    {
        var e = TestData.FullTime();
        e.Email = "  abc@gmail.com ";
        Assert.Equal("abc@gmail.com", e.Email);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("abc@")]
    [InlineData("@x.com")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Email_SaiDinhDang_NemLoi(string? email)
    {
        var e = TestData.FullTime();
        Assert.Throws<InvalidEmployeeDataException>(() => e.Email = email!);
    }

    [Fact]
    public void Email_SaiKhiTaoMoi_NemLoi()
    {
        Assert.Throws<InvalidEmployeeDataException>(() =>
            new FullTimeEmployee("An", "khong-hop-le", new Money(1m), TestData.Indefinite()));
    }

    [Fact]
    public void LuongCoSoAm_NemLoi()
    {
        var e = TestData.FullTime();
        Assert.Throws<InvalidEmployeeDataException>(() => e.BaseSalary = new Money(-1m));
    }

    [Fact]
    public void LuongCoSoBang0_HopLe()
    {
        var e = TestData.FullTime();
        e.BaseSalary = Money.Zero;
        Assert.Equal(Money.Zero, e.BaseSalary);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void HoTenRong_NemLoi(string? name)
    {
        var e = TestData.FullTime();
        Assert.Throws<InvalidEmployeeDataException>(() => e.FullName = name!);
    }

    [Fact]
    public void HoTen_DuocCatKhoangTrang()
    {
        var e = TestData.FullTime();
        e.FullName = "  Lê Văn C ";
        Assert.Equal("Lê Văn C", e.FullName);
    }

    [Fact]
    public void KhongCoHopDong_NemLoi()
    {
        Assert.Throws<InvalidEmployeeDataException>(() =>
            new FullTimeEmployee("An", "an@x.com", new Money(1m), null!));
    }

    [Fact]
    public void Id_DuocSinhTuDongVaKhacNhau()
    {
        var a = TestData.FullTime("a@x.com");
        var b = TestData.FullTime("b@x.com");
        Assert.NotEqual(Guid.Empty, a.Id);
        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public void Id_KhongCoSetterCongKhai()
    {
        var setter = typeof(Employee).GetProperty(nameof(Employee.Id))!.SetMethod!;
        Assert.False(setter.IsPublic);
    }

    [Fact]
    public void PhongBanMacDinh_LaChuaPhanPhong()
    {
        var e = new Intern("Dung", "d@x.com", new Money(1m), TestData.Indefinite());
        Assert.Equal("Chưa phân phòng", e.DepartmentName);
    }
}
