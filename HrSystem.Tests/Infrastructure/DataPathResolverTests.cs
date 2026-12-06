using HrSystem.Core.Exceptions;
using HrSystem.Infrastructure.Configuration;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Infrastructure;

public sealed class DataPathResolverTests : IDisposable
{
    private readonly TempDirectory _dir = new();

    public void Dispose() => _dir.Dispose();

    [Fact]
    public void RelativePath_IsResolvedAgainstBaseDirectory()
    {
        var result = DataPathResolver.Resolve("data", _dir.Path);

        Assert.Equal(Path.Combine(_dir.Path, "data"), result);
    }

    [Fact]
    public void RelativePath_WithoutBaseDirectory_UsesApplicationDirectory()
    {
        var result = DataPathResolver.Resolve("data");

        Assert.Equal(Path.Combine(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory), "data"), result);
    }

    [Fact]
    public void AbsolutePath_IsKeptAndBaseDirectoryIgnored()
    {
        var absolute = Path.Combine(_dir.Path, "elsewhere");

        var result = DataPathResolver.Resolve(absolute, "/some/other/base");

        Assert.Equal(absolute, result);
    }

    [Fact]
    public void TrailingSeparator_IsRemoved()
    {
        var withSeparator = DataPathResolver.Resolve("data" + Path.DirectorySeparatorChar, _dir.Path);
        var without = DataPathResolver.Resolve("data", _dir.Path);

        Assert.Equal(without, withSeparator);
    }

    [Fact]
    public void DotSegments_AreNormalized()
    {
        var result = DataPathResolver.Resolve(Path.Combine("a", "..", "data"), _dir.Path);

        Assert.Equal(Path.Combine(_dir.Path, "data"), result);
    }

    [Fact]
    public void SurroundingWhitespace_IsTrimmed()
    {
        var result = DataPathResolver.Resolve("  data  ", _dir.Path);

        Assert.Equal(Path.Combine(_dir.Path, "data"), result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyPath_ThrowsHrException(string? path)
    {
        Assert.Throws<HrException>(() => DataPathResolver.Resolve(path!, _dir.Path));
    }

    [Fact]
    public void PathContainingNullCharacter_ThrowsHrException()
    {
        Assert.Throws<HrException>(() => DataPathResolver.Resolve("da\0ta", _dir.Path));
    }

    [Fact]
    public void PathPointingToExistingFile_ThrowsHrException()
    {
        File.WriteAllText(_dir.FileIn("data"), "x");

        var ex = Assert.Throws<HrException>(() => DataPathResolver.Resolve("data", _dir.Path));

        Assert.Contains("file", ex.Message);
    }
}
