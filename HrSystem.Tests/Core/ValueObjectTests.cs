using HrSystem.Core.Common;

namespace HrSystem.Tests.Core;

public class MoneyTests
{
    [Fact]
    public void Cong_Tru_Nhan_DungKetQua()
    {
        Assert.Equal(new Money(150m), new Money(100m) + new Money(50m));
        Assert.Equal(new Money(50m), new Money(100m) - new Money(50m));
        Assert.Equal(new Money(250m), new Money(100m) * 2.5m);
    }

    [Fact]
    public void Tru_RaAm_VanTraDung()
        => Assert.Equal(new Money(-20m), new Money(30m) - new Money(50m));

    [Fact]
    public void HaiMoneyCungGiaTri_BangNhau()
    {
        Assert.Equal(new Money(5m), new Money(5m));
        Assert.True(new Money(5m) == new Money(5m));
        Assert.NotEqual(new Money(5m), new Money(6m));
    }

    [Fact]
    public void Round_LamTronRaXa0()
    {
        Assert.Equal(new Money(3m), new Money(2.5m).Round());
        Assert.Equal(new Money(-3m), new Money(-2.5m).Round());
        Assert.Equal(new Money(2m), new Money(2.4m).Round());
    }

    [Fact]
    public void Sum_CongDanhSach_VaRongBang0()
    {
        Assert.Equal(new Money(6m), Money.Sum(new[] { new Money(1m), new Money(2m), new Money(3m) }));
        Assert.Equal(Money.Zero, Money.Sum(Array.Empty<Money>()));
    }

    [Fact]
    public void CompareTo_SoSanhDungThuTu()
    {
        Assert.True(new Money(1m).CompareTo(new Money(2m)) < 0);
        Assert.True(new Money(2m).CompareTo(new Money(1m)) > 0);
        Assert.Equal(0, new Money(2m).CompareTo(new Money(2m)));
    }

    [Fact]
    public void ToString_CoDonViVND()
        => Assert.EndsWith(" VND", new Money(1_500_000m).ToString());
}

public class PayPeriodTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(-1)]
    public void ThangNgoaiKhoang_NemLoi(int month)
        => Assert.Throws<ArgumentOutOfRangeException>(() => new PayPeriod(2026, month));

    [Fact]
    public void NgayDauVaCuoi_Thang2NamNhuan()
    {
        var p = new PayPeriod(2024, 2);
        Assert.Equal(new DateOnly(2024, 2, 1), p.Start);
        Assert.Equal(new DateOnly(2024, 2, 29), p.End);
    }

    [Fact]
    public void NgayCuoi_Thang2NamThuong_VaThang12()
    {
        Assert.Equal(new DateOnly(2026, 2, 28), new PayPeriod(2026, 2).End);
        Assert.Equal(new DateOnly(2026, 12, 31), new PayPeriod(2026, 12).End);
    }

    [Fact]
    public void ToString_DinhDangMMyyyy()
        => Assert.Equal("05/2026", new PayPeriod(2026, 5).ToString());

    [Fact]
    public void HaiKyCungThangNam_BangNhau()
        => Assert.Equal(new PayPeriod(2026, 5), new PayPeriod(2026, 5));
}
