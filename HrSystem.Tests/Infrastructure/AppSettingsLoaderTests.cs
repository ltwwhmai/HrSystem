using HrSystem.Core.Exceptions;
using HrSystem.Infrastructure.Configuration;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Infrastructure;

public sealed class AppSettingsLoaderTests : IDisposable
{
    private readonly TempDirectory _dir = new();

    public void Dispose() => _dir.Dispose();

    private string WriteConfig(string json)
    {
        var path = _dir.FileIn("appsettings.json");
        File.WriteAllText(path, json);
        return path;
    }

    [Fact]
    public void MissingFile_GivesDefaultSettings()
    {
        var settings = AppSettingsLoader.Load(_dir.FileIn("does-not-exist.json"));

        Assert.Equal("data", settings.Storage.DataDirectory);
        Assert.Equal(12, settings.Leave.AnnualLeaveDaysPerYear);
        Assert.Equal(7, settings.Payroll.TaxBrackets.Count);
    }

    [Fact]
    public void ValidFile_ReadsValues_IgnoringCaseCommentsAndTrailingCommas()
    {
        var path = WriteConfig("""
            {
              // chú thích được phép
              "storage": { "DataDirectory": "my-data", },
              "Payroll": { "InsuranceRate": 0.08, "TaxBrackets": [ { "UpTo": 1000, "Rate": 0.1 }, { "UpTo": null, "Rate": 0.2 } ] },
              "Leave": { "AnnualLeaveDaysPerYear": 15 }
            }
            """);

        var settings = AppSettingsLoader.Load(path);

        Assert.Equal("my-data", settings.Storage.DataDirectory);
        Assert.Equal(0.08m, settings.Payroll.InsuranceRate);
        Assert.Equal(2, settings.Payroll.TaxBrackets.Count);
        Assert.Null(settings.Payroll.TaxBrackets[1].UpTo);
        Assert.Equal(15, settings.Leave.AnnualLeaveDaysPerYear);
    }

    [Fact]
    public void PartialFile_KeepsDefaultsForMissingValues()
    {
        var path = WriteConfig("""{ "Leave": { "AnnualLeaveDaysPerYear": 20 } }""");

        var settings = AppSettingsLoader.Load(path);

        Assert.Equal(20, settings.Leave.AnnualLeaveDaysPerYear);
        Assert.Equal("data", settings.Storage.DataDirectory);
        Assert.Equal(0.105m, settings.Payroll.InsuranceRate);
    }

    [Fact]
    public void SectionsWrittenAsNull_FallBackToDefaults()
    {
        var path = WriteConfig("""{ "Storage": null, "Payroll": { "TaxBrackets": null }, "Leave": null }""");

        var settings = AppSettingsLoader.Load(path);

        Assert.Equal("data", settings.Storage.DataDirectory);
        Assert.Equal(7, settings.Payroll.TaxBrackets.Count);
        Assert.Equal(12, settings.Leave.AnnualLeaveDaysPerYear);
    }

    [Fact]
    public void NullLiteralFile_GivesDefaultSettings()
    {
        var settings = AppSettingsLoader.Load(WriteConfig("null"));

        Assert.Equal("data", settings.Storage.DataDirectory);
    }

    [Theory]
    [InlineData("{ not json")]
    [InlineData("[1, 2, 3]")]
    [InlineData("""{ "Leave": { "AnnualLeaveDaysPerYear": "abc" } }""")]
    public void MalformedOrWrongShapeFile_ThrowsHrExceptionNamingTheFile(string content)
    {
        var path = WriteConfig(content);

        var ex = Assert.Throws<HrException>(() => AppSettingsLoader.Load(path));

        Assert.Contains("appsettings.json", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyPath_ThrowsHrException(string? path)
    {
        Assert.Throws<HrException>(() => AppSettingsLoader.Load(path!));
    }

    [Fact]
    public void PathContainingNullCharacter_ThrowsHrException()
    {
        Assert.Throws<HrException>(() => AppSettingsLoader.Load("app\0settings.json"));
    }

    [Fact]
    public void PathPointingToDirectory_ThrowsHrException()
    {
        var ex = Assert.Throws<HrException>(() => AppSettingsLoader.Load(_dir.Path));

        Assert.Contains("thư mục", ex.Message);
    }
}
