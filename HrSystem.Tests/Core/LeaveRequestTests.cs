using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;

namespace HrSystem.Tests.Core;

public class LeaveRequestTests
{
    private static readonly Guid Emp = Guid.NewGuid();
    // 2026-05-04 là thứ Hai.
    private static readonly DateOnly Mon = new(2026, 5, 4);

    private static AnnualLeave Annual(DateOnly from, DateOnly to) => new(Emp, from, to, "việc riêng");

    [Fact]
    public void NgayKetThucTruocNgayBatDau_NemLoi()
        => Assert.Throws<InvalidLeaveException>(() => Annual(Mon, Mon.AddDays(-1)));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void LyDoRong_NemLoi_ChoMoiLoaiDon(string? reason)
    {
        Assert.Throws<InvalidLeaveException>(() => new AnnualLeave(Emp, Mon, Mon, reason!));
        Assert.Throws<InvalidLeaveException>(() => new SickLeave(Emp, Mon, Mon, reason!));
        Assert.Throws<InvalidLeaveException>(() => new UnpaidLeave(Emp, Mon, Mon, reason!));
    }

    [Fact]
    public void LyDo_DuocCatKhoangTrang()
        => Assert.Equal("việc riêng", new AnnualLeave(Emp, Mon, Mon, "  việc riêng ").Reason);

    [Fact]
    public void MotNgay_FromBangTo_HopLe()
    {
        var l = Annual(Mon, Mon);
        Assert.Equal(1, l.WorkDays);
    }

    [Fact]
    public void DonMoiTao_ChoDuyet_VaCoId()
    {
        var l = Annual(Mon, Mon);
        Assert.Equal(LeaveStatus.Pending, l.Status);
        Assert.NotEqual(Guid.Empty, l.Id);
        Assert.Equal(Emp, l.EmployeeId);
    }

    [Fact]
    public void Duyet_DonDangCho_ChuyenSangDaDuyet()
    {
        var l = Annual(Mon, Mon);
        l.Approve();
        Assert.Equal(LeaveStatus.Approved, l.Status);
    }

    [Fact]
    public void TuChoi_DonDangCho_Thanhcong()
    {
        var l = Annual(Mon, Mon);
        l.Reject();
        Assert.Equal(LeaveStatus.Rejected, l.Status);
    }

    [Fact]
    public void Duyet_DonDaDuyet_NemLoi()
    {
        var l = Annual(Mon, Mon);
        l.Approve();
        Assert.Throws<InvalidLeaveException>(() => l.Approve());
    }

    [Fact]
    public void TuChoi_DonDaDuyet_NemLoi()
    {
        var l = Annual(Mon, Mon);
        l.Approve();
        Assert.Throws<InvalidLeaveException>(() => l.Reject());
    }

    [Fact]
    public void Duyet_DonDaTuChoi_NemLoi()
    {
        var l = Annual(Mon, Mon);
        l.Reject();
        Assert.Throws<InvalidLeaveException>(() => l.Approve());
        Assert.Equal(LeaveStatus.Rejected, l.Status);
    }

    [Fact]
    public void Status_KhongCoSetterCongKhai()
        => Assert.False(typeof(LeaveRequest).GetProperty(nameof(LeaveRequest.Status))!.SetMethod!.IsPublic);

    [Fact]
    public void IsPaid_TheoTungLoaiDon()
    {
        Assert.True(new AnnualLeave(Emp, Mon, Mon, "x").IsPaid);
        Assert.True(new SickLeave(Emp, Mon, Mon, "x").IsPaid);
        Assert.False(new UnpaidLeave(Emp, Mon, Mon, "x").IsPaid);
    }

    [Fact]
    public void IsPaid_DaHinhQuaBienLopCha()
    {
        var list = new List<LeaveRequest>
        {
            new AnnualLeave(Emp, Mon, Mon, "x"),
            new SickLeave(Emp, Mon, Mon, "x"),
            new UnpaidLeave(Emp, Mon, Mon, "x")
        };
        Assert.Equal(new[] { true, true, false }, list.Select(l => l.IsPaid).ToArray());
        Assert.All(list, l => Assert.False(string.IsNullOrWhiteSpace(l.KindName)));
    }

    [Fact]
    public void WorkDays_BoQuaThuBaySuNhat()
    {
        // Thứ Hai 4/5 -> Chủ nhật 10/5: 5 ngày làm việc.
        Assert.Equal(5, Annual(Mon, Mon.AddDays(6)).WorkDays);
        // Chỉ thứ Bảy + Chủ nhật: 0 ngày.
        Assert.Equal(0, Annual(Mon.AddDays(5), Mon.AddDays(6)).WorkDays);
    }

    [Fact]
    public void WorkDaysIn_ChiTinhPhanNamTrongKy()
    {
        // Nghỉ 28/5 (Thứ Năm) -> 3/6 (Thứ Tư): tháng 5 có 28,29(T6) = 2 ngày; tháng 6 có 1,2,3 = 3 ngày.
        var l = Annual(new DateOnly(2026, 5, 28), new DateOnly(2026, 6, 3));
        Assert.Equal(2, l.WorkDaysIn(new PayPeriod(2026, 5)));
        Assert.Equal(3, l.WorkDaysIn(new PayPeriod(2026, 6)));
        Assert.Equal(0, l.WorkDaysIn(new PayPeriod(2026, 7)));
    }

    [Fact]
    public void OverlapsWith_PhatHienTrungKhoang()
    {
        var a = Annual(Mon, Mon.AddDays(2));
        Assert.True(a.OverlapsWith(Annual(Mon.AddDays(2), Mon.AddDays(4))));   // chạm đầu mút
        Assert.False(a.OverlapsWith(Annual(Mon.AddDays(3), Mon.AddDays(4))));
    }
}
