using HrSystem.ConsoleApp.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.ConsoleApp;

/// <summary>Hành vi giao diện: nhập sai thì hỏi lại, lỗi nghiệp vụ không làm sập. Không chứa quy tắc nghiệp vụ.</summary>
public class ConsoleIOTests
{
    [Fact]
    public void ReadInt_NhapSaiRoiNhapLai_TraGiaTriDung()
    {
        var device = new FakeConsoleDevice("abc", "99", "2");

        var value = new ConsoleIO(device).ReadInt("Chọn", 1, 3);

        Assert.Equal(2, value);
        Assert.Equal(2, device.Output.Count(o => o.StartsWith("[LỖI]")));
    }

    [Fact]
    public void ReadDate_SaiDinhDangRoiNhapLai()
    {
        var device = new FakeConsoleDevice("2026-12-07", "07/12/2026");

        var date = new ConsoleIO(device).ReadDate("Ngày");

        Assert.Equal(new DateOnly(2026, 12, 7), date);
        Assert.Contains("[LỖI] Ngày không hợp lệ, định dạng đúng là dd/MM/yyyy.", device.Output.Find(o => o.StartsWith("[LỖI]")));
    }

    [Fact]
    public void ReadString_BoQuaDongTrong()
        => Assert.Equal("An", new ConsoleIO(new FakeConsoleDevice("", "  ", " An ")).ReadString("Tên"));

    [Fact]
    public void ShowMenu_HienDuCacLuaChon_VaTraSoDaChon()
    {
        var device = new FakeConsoleDevice("2");

        var choice = new ConsoleIO(device).ShowMenu("MENU", new[] { "A", "B" });

        Assert.Equal(2, choice);
        Assert.Contains("  1. A", string.Join("\n", device.Output));
        Assert.Contains("  0. Quay lại", string.Join("\n", device.Output));
    }

    [Fact]
    public void Safe_LoiNghiepVu_HienThongBaoKhongSap()
    {
        var device = new FakeConsoleDevice();

        new ConsoleIO(device).Safe(() => throw new InvalidLeaveException("Trùng ngày"));

        Assert.Contains("[LỖI] Trùng ngày", string.Join("\n", device.Output));
    }

    [Fact]
    public void Safe_LoiLapTrinh_VanDuocBatVaBaoLaKhongMongMuon()
    {
        var device = new FakeConsoleDevice();

        new ConsoleIO(device).Safe(() => throw new InvalidOperationException("boom"));

        Assert.Contains("không mong muốn", string.Join("\n", device.Output));
    }

    [Fact]
    public void Confirm_TraLoiYesNo()
    {
        Assert.True(new ConsoleIO(new FakeConsoleDevice("x", "y")).Confirm("OK?"));
        Assert.False(new ConsoleIO(new FakeConsoleDevice("n")).Confirm("OK?"));
    }

    [Fact]
    public void HetDuLieuNhap_NemOperationCanceled_ThayVaLapVoHan()
        => Assert.Throws<OperationCanceledException>(() => new ConsoleIO(new FakeConsoleDevice()).ReadString("Tên"));
}
