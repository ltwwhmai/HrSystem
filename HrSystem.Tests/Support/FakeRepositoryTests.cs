using HrSystem.Core.Models;

namespace HrSystem.Tests.Support;

/// <summary>Chứng minh kho giả trả bản sao như kho thật (nếu không, test Services có thể pass sai).</summary>
public class FakeRepositoryTests
{
    [Fact]
    public void GetById_TraBanSao_SuaKhongTuDongVaoKho()
    {
        var repo = new FakeRepository<Employee>();
        var e = TestData.FullTime();
        repo.Add(e);

        var copy = repo.GetById(e.Id)!;
        copy.FullName = "Đã Sửa";

        Assert.Equal(e.FullName, repo.GetById(e.Id)!.FullName);
        repo.Update(copy);
        Assert.Equal("Đã Sửa", repo.GetById(e.Id)!.FullName);
    }

    [Fact]
    public void Add_LuuBanChup_SuaDoiTuongGocSauDoKhongAnhHuong()
    {
        var repo = new FakeRepository<Employee>();
        var e = TestData.FullTime();
        repo.Add(e);
        var tenCu = e.FullName;

        e.FullName = "Sửa Sau Khi Add";

        Assert.Equal(tenCu, repo.GetById(e.Id)!.FullName);
    }

    [Fact]
    public void GiuDungLopCon_VaDeleteHoatDong()
    {
        var repo = new FakeRepository<Employee>();
        var m = TestData.Manager();
        m.TeamSize = 2;
        repo.Add(m);

        Assert.Equal(2, Assert.IsType<Manager>(repo.GetById(m.Id)).TeamSize);
        repo.Delete(m.Id);
        Assert.Null(repo.GetById(m.Id));
    }
}
