using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Tests.Core;

public class ContractTests
{
    private static readonly DateOnly Start = new(2026, 3, 1);

    [Fact]
    public void KhongThoiHan_ConHieuLucTuNgayBatDau()
    {
        var c = new IndefiniteContract { StartDate = Start };
        Assert.True(c.IsActiveOn(Start));
        Assert.True(c.IsActiveOn(new DateOnly(2040, 1, 1)));
        Assert.Equal(ContractType.Indefinite, c.Type);
    }

    [Fact]
    public void KhongThoiHan_ChuaHieuLucTruocNgayBatDau()
        => Assert.False(new IndefiniteContract { StartDate = Start }.IsActiveOn(Start.AddDays(-1)));

    [Fact]
    public void CoThoiHan_HetHieuLucSauNgayKetThuc()
    {
        var c = new FixedTermContract { StartDate = Start, EndDate = new DateOnly(2026, 8, 31) };
        Assert.False(c.IsActiveOn(new DateOnly(2026, 9, 1)));
        Assert.Equal(ContractType.FixedTerm, c.Type);
    }

    [Fact]
    public void CoThoiHan_HaiDauMutDeuConHieuLuc()
    {
        var c = new FixedTermContract { StartDate = Start, EndDate = new DateOnly(2026, 8, 31) };
        Assert.True(c.IsActiveOn(Start));
        Assert.True(c.IsActiveOn(new DateOnly(2026, 8, 31)));
        Assert.False(c.IsActiveOn(Start.AddDays(-1)));
    }

    [Fact]
    public void CoThoiHan_IsActiveDuring_TheoKyLuong()
    {
        var c = new FixedTermContract { StartDate = Start, EndDate = new DateOnly(2026, 5, 15) };
        Assert.True(c.IsActiveDuring(new PayPeriod(2026, 5)));    // giao một phần
        Assert.False(c.IsActiveDuring(new PayPeriod(2026, 6)));   // sau khi hết hạn
        Assert.False(c.IsActiveDuring(new PayPeriod(2026, 2)));   // trước khi bắt đầu
    }

    [Fact]
    public void KhongThoiHan_IsActiveDuring_KyTruocNgayBatDauLaFalse()
    {
        var c = new IndefiniteContract { StartDate = Start };
        Assert.False(c.IsActiveDuring(new PayPeriod(2026, 2)));
        Assert.True(c.IsActiveDuring(new PayPeriod(2026, 3)));
    }
}
