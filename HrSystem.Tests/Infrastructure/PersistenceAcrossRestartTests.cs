using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Infrastructure.Configuration;
using HrSystem.Infrastructure.Persistence;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Infrastructure;

/// <summary>Mô phỏng "tắt chương trình rồi mở lại": dùng repository mới đọc lại file.</summary>
public sealed class PersistenceAcrossRestartTests : IDisposable
{
    private readonly TempDirectory _dir = new();
    public void Dispose() => _dir.Dispose();

    [Fact]
    public void Save_ThenReloadWithNewRepository_GivesSameData()
    {
        var e = TestData.Manager();
        e.TeamSize = 3;
        new JsonRepository<Employee>(_dir.Path).Add(e);

        var loaded = Assert.IsType<Manager>(new JsonRepository<Employee>(_dir.Path).GetById(e.Id));

        Assert.Equal(e.FullName, loaded.FullName);
        Assert.Equal(e.BaseSalary, loaded.BaseSalary);
        Assert.Equal(3, loaded.TeamSize);
    }

    [Fact]
    public void Update_ThenReload_ShowsNewValues()
    {
        var repo = new JsonRepository<Employee>(_dir.Path);
        var e = TestData.FullTime();
        repo.Add(e);

        e.FullName = "Tên Mới";
        repo.Update(e);

        Assert.Equal("Tên Mới", new JsonRepository<Employee>(_dir.Path).GetById(e.Id)!.FullName);
    }

    [Fact]
    public void Delete_ThenReload_EntityIsGone()
    {
        var repo = new JsonRepository<Employee>(_dir.Path);
        var keep = TestData.FullTime("keep@x.com");
        var drop = TestData.Intern("drop@x.com");
        repo.Add(keep);
        repo.Add(drop);

        repo.Delete(drop.Id);

        var fresh = new JsonRepository<Employee>(_dir.Path);
        Assert.Null(fresh.GetById(drop.Id));
        Assert.Single(fresh.GetAll());
    }

    [Fact]
    public void FindMissingId_Update_ThrowsEntityNotFound()
    {
        var repo = new JsonRepository<Employee>(_dir.Path);
        Assert.Throws<EntityNotFoundException>(() => repo.Update(TestData.FullTime()));
    }

    [Fact]
    public void EmptyDirectory_GivesEmptyList()
        => Assert.Empty(new JsonRepository<Employee>(_dir.Path).GetAll());
}

/// <summary>Kiểm tra file appsettings.json thật được đóng gói cùng chương trình.</summary>
public sealed class ShippedAppSettingsTests
{
    private static AppSettings Load() =>
        AppSettingsLoader.Load(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

    [Fact]
    public void ShippedConfig_HasExpectedLeaveFundAndInsurance()
    {
        var s = Load();
        Assert.Equal(12, s.Leave.AnnualLeaveDaysPerYear);
        Assert.Equal(0.105m, s.Payroll.InsuranceRate);
        Assert.Equal(11_000_000m, s.Payroll.PersonalDeduction);
    }

    [Fact]
    public void ShippedConfig_HasSevenTaxBracketsWithRisingRates()
    {
        var b = Load().Payroll.TaxBrackets;
        Assert.Equal(7, b.Count);
        Assert.Equal(0.05m, b[0].Rate);
        Assert.Equal(0.35m, b[6].Rate);
        Assert.Null(b[6].UpTo);
        for (var i = 1; i < b.Count; i++)
            Assert.True(b[i].Rate > b[i - 1].Rate);
    }

    [Fact]
    public void ShippedConfig_DataDirectoryResolvesUnderRunDirectory()
    {
        var path = DataPathResolver.Resolve(Load().Storage.DataDirectory);
        Assert.StartsWith(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory), path);
    }
}
