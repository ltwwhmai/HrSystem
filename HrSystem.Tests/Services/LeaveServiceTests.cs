using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services;
using HrSystem.Services.Policies;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Services;

public class LeaveServiceTests
{
    // 2026-12-07 là thứ Hai.
    private static readonly DateOnly Mon = new(2026, 12, 7);

    private readonly FakeRepository<Employee> _employees = new();
    private readonly FakeRepository<LeaveRequest> _leaves = new();
    private readonly LeaveService _service;

    public LeaveServiceTests() =>
        _service = new LeaveService(_leaves, _employees, new SimpleApprovalPolicy(), new LeaveSettings());

    private FullTimeEmployee AddStaff(string email = "nv@x.com")
    {
        var e = TestData.FullTime(email);
        _employees.Add(e);
        return e;
    }

    private Manager AddManager(string email = "ql@x.com")
    {
        var m = TestData.Manager(email);
        _employees.Add(m);
        return m;
    }

    [Fact]
    public void GuiDon_LyDoRong_NemLoi()   // lý do do chính LeaveRequest kiểm tra
    {
        var nv = AddStaff();
        Assert.Throws<InvalidLeaveException>(() =>
            _service.Submit(nv.Id, LeaveKind.Annual, Mon, Mon, "  "));
    }

    [Fact]
    public void GuiDon_TrungNgay_NemLoi()   // R11
    {
        var nv = AddStaff();
        _service.Submit(nv.Id, LeaveKind.Annual, Mon, Mon.AddDays(2), "đi chơi");

        Assert.Throws<InvalidLeaveException>(() =>
            _service.Submit(nv.Id, LeaveKind.Sick, Mon.AddDays(2), Mon.AddDays(3), "ốm"));
    }

    [Fact]
    public void Duyet_LuuTrangThaiXuongKho()   // bắt lỗi quên gọi Update
    {
        var ql = AddManager();
        var nv = AddStaff();
        var don = _service.Submit(nv.Id, LeaveKind.Annual, Mon, Mon, "việc riêng");

        _service.Approve(don.Id, ql.Id);

        Assert.Equal(LeaveStatus.Approved, _leaves.GetById(don.Id)!.Status);
    }

    [Fact]
    public void TuChoi_LuuTrangThaiXuongKho()
    {
        var nv = AddStaff();
        var don = _service.Submit(nv.Id, LeaveKind.Annual, Mon, Mon, "việc riêng");

        _service.Reject(don.Id, approverId: null);   // HR Admin

        Assert.Equal(LeaveStatus.Rejected, _leaves.GetById(don.Id)!.Status);
    }

    [Fact]
    public void QuanLyTuDuyetDonCuaMinh_NemLoi()   // R13
    {
        var ql = AddManager();
        var don = _service.Submit(ql.Id, LeaveKind.Annual, Mon, Mon, "việc riêng");

        Assert.Throws<InvalidLeaveException>(() => _service.Approve(don.Id, ql.Id));
        Assert.Equal(LeaveStatus.Pending, _leaves.GetById(don.Id)!.Status);
    }

    [Fact]
    public void VuotQuyPhepNam_NemLoi()   // R12: quỹ mặc định 12 ngày
    {
        var nv = AddStaff();
        // 13 ngày làm việc liên tiếp: 07/12 -> 25/12 có 15 ngày; lấy 07/12 -> 23/12 = 13.
        Assert.Throws<InvalidLeaveException>(() =>
            _service.Submit(nv.Id, LeaveKind.Annual, Mon, new DateOnly(2026, 12, 23), "nghỉ dài"));
    }

    [Fact]
    public void NhanVienKhongTonTai_NemEmployeeNotFound()
        => Assert.Throws<EmployeeNotFoundException>(() =>
            _service.Submit(Guid.NewGuid(), LeaveKind.Annual, Mon, Mon, "x"));
}
