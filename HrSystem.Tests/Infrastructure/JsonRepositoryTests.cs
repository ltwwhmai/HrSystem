using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Infrastructure.Persistence;
using HrSystem.Tests.Support;

namespace HrSystem.Tests.Infrastructure;

/// <summary>
/// Kiểm thử JsonRepository theo checklist Infrastructure:
/// tuần tự hóa kế thừa, nhất quán khi thất bại, dữ liệu trả về, đồng bộ nhiều repository.
/// </summary>
public sealed class JsonRepositoryTests : IDisposable
{
    private const string AnyId = "11111111-1111-1111-1111-111111111111";

    private readonly TempDirectory _dir = new();

    public void Dispose() => _dir.Dispose();

    private string EmployeeFile => _dir.FileIn("Employee.json");

    private JsonRepository<Employee> NewEmployeeRepo() => new(_dir.Path);

    /// <summary>Ghi tay file Employee.json; "@ID@" được thay bằng một Guid cố định.</summary>
    private void WriteEmployeeJson(string json) =>
        File.WriteAllText(EmployeeFile, json.Replace("@ID@", AnyId));

    /// <summary>Lớp con của Employee CHƯA được đăng ký [JsonDerivedType], dùng để mô phỏng lỗi khi lưu.</summary>
    private sealed class UnregisteredEmployee : Employee
    {
        public UnregisteredEmployee() : base("Chưa đăng ký", "chua.dang.ky@company.com", new Money(1m), TestData.Indefinite()) { }

        public override Money CalculateGrossSalary(WorkSummary work) => Money.Zero;
    }

    // ===== 1. Tuần tự hóa kế thừa =====

    [Fact]
    public void Employee_RoundTrip_KeepsEveryDerivedTypeAndItsValues()
    {
        var manager = TestData.Manager();
        manager.TeamSize = 3;
        var repo = NewEmployeeRepo();
        repo.Add(TestData.FullTime());
        repo.Add(TestData.PartTime());
        repo.Add(TestData.Intern());
        repo.Add(manager);

        var loaded = NewEmployeeRepo().GetAll();

        Assert.Equal(4, loaded.Count);
        Assert.IsType<FullTimeEmployee>(loaded[0]);
        Assert.IsType<PartTimeEmployee>(loaded[1]);
        Assert.IsType<Intern>(loaded[2]);
        var loadedManager = Assert.IsType<Manager>(loaded[3]);
        Assert.Equal(manager.Id, loadedManager.Id);
        Assert.Equal(3, loadedManager.TeamSize);
        Assert.Equal(new Money(3_000_000m), loadedManager.Allowance);
        Assert.Equal("an.nguyen@company.com", loadedManager.Email);
    }

    [Fact]
    public void Employee_RoundTrip_KeepsContractTypeAndDates()
    {
        var repo = NewEmployeeRepo();
        repo.Add(TestData.FullTime());
        repo.Add(TestData.PartTime());

        var loaded = NewEmployeeRepo().GetAll();

        Assert.IsType<IndefiniteContract>(loaded[0].Contract);
        var fixedTerm = Assert.IsType<FixedTermContract>(loaded[1].Contract);
        Assert.Equal(TestData.ContractStart, fixedTerm.StartDate);
        Assert.Equal(new DateOnly(2027, 12, 31), fixedTerm.EndDate);
    }

    [Fact]
    public void LeaveRequest_RoundTrip_KeepsKindAndStatus()
    {
        var leave = new UnpaidLeave(Guid.NewGuid(), new DateOnly(2026, 10, 12), new DateOnly(2026, 10, 13), "Việc riêng");
        leave.Approve();
        var repo = new JsonRepository<LeaveRequest>(_dir.Path);
        repo.Add(leave);
        repo.Add(new AnnualLeave(Guid.NewGuid(), new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 3), "Du lịch"));

        var loaded = new JsonRepository<LeaveRequest>(_dir.Path).GetAll();

        var unpaid = Assert.IsType<UnpaidLeave>(loaded[0]);
        Assert.Equal(LeaveStatus.Approved, unpaid.Status);
        Assert.False(unpaid.IsPaid);
        var annual = Assert.IsType<AnnualLeave>(loaded[1]);
        Assert.Equal(LeaveStatus.Pending, annual.Status);
    }

    [Fact]
    public void AttendanceRecord_RoundTrip_KeepsValues()
    {
        var employeeId = Guid.NewGuid();
        new JsonRepository<AttendanceRecord>(_dir.Path)
            .Add(new AttendanceRecord(employeeId, new DateOnly(2026, 10, 5), 7.5m));

        var loaded = Assert.Single(new JsonRepository<AttendanceRecord>(_dir.Path).GetAll());

        Assert.Equal(employeeId, loaded.EmployeeId);
        Assert.Equal(7.5m, loaded.HoursWorked);
    }

    [Fact]
    public void Load_MissingRequiredField_ThrowsHrExceptionNamingTheFile()
    {
        // Thiếu "Contract": nếu không có [JsonRequired] thì sẽ tạo ra nhân viên không có hợp đồng.
        WriteEmployeeJson("""
            [{"$type":"intern","Id":"@ID@","FullName":"A","Email":"a@x.com","BaseSalary":{"Amount":1}}]
            """);

        var ex = Assert.Throws<HrException>(() => NewEmployeeRepo());

        Assert.Contains("Employee.json", ex.Message);
    }

    [Fact]
    public void Load_UnknownTypeDiscriminator_ThrowsHrException()
    {
        WriteEmployeeJson("""
            [{"$type":"alien","Id":"@ID@","FullName":"A","Email":"a@x.com","BaseSalary":{"Amount":1},
              "Contract":{"$type":"indefinite","StartDate":"2024-01-01"}}]
            """);

        Assert.Throws<HrException>(() => NewEmployeeRepo());
    }

    [Fact]
    public void Load_MissingTypeDiscriminator_ThrowsHrException()
    {
        WriteEmployeeJson("""
            [{"Id":"@ID@","FullName":"A","Email":"a@x.com","BaseSalary":{"Amount":1},
              "Contract":{"$type":"indefinite","StartDate":"2024-01-01"}}]
            """);

        Assert.Throws<HrException>(() => NewEmployeeRepo());
    }

    [Fact]
    public void Load_DataBreakingBusinessRule_ThrowsHrException()
    {
        // File bị sửa tay thành email sai: setter của Employee từ chối.
        WriteEmployeeJson("""
            [{"$type":"intern","Id":"@ID@","FullName":"A","Email":"not-an-email","BaseSalary":{"Amount":1},
              "Contract":{"$type":"indefinite","StartDate":"2024-01-01"}}]
            """);

        var ex = Assert.Throws<HrException>(() => NewEmployeeRepo());

        Assert.Contains("Employee.json", ex.Message);
    }

    [Fact]
    public void Load_MalformedJson_ThrowsHrException()
    {
        File.WriteAllText(EmployeeFile, "[ { this is not json");

        Assert.Throws<HrException>(() => NewEmployeeRepo());
    }

    [Fact]
    public void Load_DuplicateIds_ThrowsHrException()
    {
        const string entry = """{"$type":"intern","Id":"@ID@","FullName":"A","Email":"a@x.com","BaseSalary":{"Amount":1},"Contract":{"$type":"indefinite","StartDate":"2024-01-01"}}""";
        WriteEmployeeJson("[" + entry + "," + entry + "]");

        Assert.Throws<HrException>(() => NewEmployeeRepo());
    }

    [Fact]
    public void Load_NullElement_ThrowsHrException()
    {
        File.WriteAllText(EmployeeFile, "[null]");

        Assert.Throws<HrException>(() => NewEmployeeRepo());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   \n ")]
    [InlineData("null")]
    public void Load_EmptyFileOrNullLiteral_GivesEmptyRepository(string content)
    {
        File.WriteAllText(EmployeeFile, content);

        Assert.Empty(NewEmployeeRepo().GetAll());
    }

    [Fact]
    public void Add_UnregisteredDerivedType_ThrowsHrExceptionAndKeepsFileUntouched()
    {
        var repo = NewEmployeeRepo();
        repo.Add(TestData.FullTime());
        var before = File.ReadAllText(EmployeeFile);

        var ex = Assert.Throws<HrException>(() => repo.Add(new UnregisteredEmployee()));

        Assert.Contains("JsonDerivedType", ex.Message);
        Assert.Equal(before, File.ReadAllText(EmployeeFile));
        Assert.Single(repo.GetAll());
    }

    // ===== 2. Nhất quán khi Add / Update / Delete thất bại =====

    [Fact]
    public void Update_WhenSavingFails_KeepsStoredDataUnchanged()
    {
        var repo = NewEmployeeRepo();
        var original = TestData.FullTime();
        repo.Add(original);
        var before = File.ReadAllText(EmployeeFile);
        var sameIdButUnsavable = TestData.WithId(new UnregisteredEmployee(), original.Id);

        Assert.Throws<HrException>(() => repo.Update(sameIdButUnsavable));

        Assert.Equal(before, File.ReadAllText(EmployeeFile));
        Assert.IsType<FullTimeEmployee>(repo.GetById(original.Id));
    }

    [Fact]
    public void Add_WhenWritingToDiskFails_ThrowsHrExceptionAndLeavesNoTempFile()
    {
        // Biến đường dẫn file dữ liệu thành một thư mục để việc ghi chắc chắn thất bại.
        Directory.CreateDirectory(EmployeeFile);
        var repo = NewEmployeeRepo();

        Assert.Throws<HrException>(() => repo.Add(TestData.FullTime()));

        Assert.Empty(Directory.GetFiles(_dir.Path, "*.tmp"));
    }

    [Fact]
    public void Add_DuplicateId_ThrowsAndStoresOnlyOneCopy()
    {
        var repo = NewEmployeeRepo();
        var employee = TestData.FullTime();
        repo.Add(employee);

        Assert.Throws<HrException>(() => repo.Add(employee));

        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void Update_UnknownId_ThrowsEntityNotFound()
    {
        var repo = NewEmployeeRepo();

        Assert.Throws<EntityNotFoundException>(() => repo.Update(TestData.FullTime()));
    }

    [Fact]
    public void Delete_UnknownId_ThrowsAndKeepsOtherData()
    {
        var repo = NewEmployeeRepo();
        repo.Add(TestData.FullTime());
        var before = File.ReadAllText(EmployeeFile);

        Assert.Throws<EntityNotFoundException>(() => repo.Delete(Guid.NewGuid()));

        Assert.Equal(before, File.ReadAllText(EmployeeFile));
    }

    [Fact]
    public void Update_ReplacesStoredEntity_AndDelete_RemovesIt()
    {
        var repo = NewEmployeeRepo();
        var employee = TestData.FullTime();
        repo.Add(employee);

        var copy = repo.GetById(employee.Id)!;
        copy.FullName = "Tên mới";
        repo.Update(copy);
        Assert.Equal("Tên mới", NewEmployeeRepo().GetById(employee.Id)!.FullName);

        repo.Delete(employee.Id);
        Assert.Empty(NewEmployeeRepo().GetAll());
    }

    // ===== 3. Dữ liệu trả về từ GetById / GetAll =====

    [Fact]
    public void GetById_ReturnsIndependentCopy_ChangesOnlyPersistThroughUpdate()
    {
        var repo = NewEmployeeRepo();
        var employee = TestData.FullTime();
        repo.Add(employee);

        var first = repo.GetById(employee.Id)!;
        first.FullName = "Sửa bên ngoài repository";

        Assert.Equal("Trần Thị Bình", repo.GetById(employee.Id)!.FullName);
        Assert.NotSame(repo.GetById(employee.Id), repo.GetById(employee.Id));
    }

    [Fact]
    public void GetAll_ReturnsIndependentCopies()
    {
        var repo = NewEmployeeRepo();
        repo.Add(TestData.FullTime());

        var snapshot = repo.GetAll();
        snapshot[0].FullName = "Sửa bên ngoài repository";

        Assert.Equal("Trần Thị Bình", repo.GetAll()[0].FullName);
    }

    [Fact]
    public void Add_StoresSnapshot_LaterChangesToTheArgumentAreNotStored()
    {
        var repo = NewEmployeeRepo();
        var employee = TestData.FullTime();
        repo.Add(employee);

        employee.FullName = "Đổi tên sau khi Add";

        Assert.Equal("Trần Thị Bình", repo.GetById(employee.Id)!.FullName);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(NewEmployeeRepo().GetById(Guid.NewGuid()));
    }

    // ===== 4. Đồng bộ nhiều repository / luồng / tiến trình =====

    [Fact]
    public void TwoRepositoriesOnSameFile_DoNotOverwriteEachOther()
    {
        var repoA = NewEmployeeRepo();
        var repoB = NewEmployeeRepo();

        repoA.Add(TestData.FullTime());
        repoB.Add(TestData.PartTime()); // B được tạo trước khi A ghi, nhưng vẫn phải thấy dữ liệu của A

        Assert.Equal(2, NewEmployeeRepo().GetAll().Count);
        Assert.Equal(2, repoA.GetAll().Count);
        Assert.Equal(2, repoB.GetAll().Count);
    }

    [Fact]
    public void ParallelAddsFromManyRepositories_AreAllPersisted()
    {
        var tasks = Enumerable.Range(0, 8)
            .Select(worker => Task.Run(() =>
            {
                var repo = new JsonRepository<AttendanceRecord>(_dir.Path);
                for (var i = 0; i < 10; i++)
                    repo.Add(new AttendanceRecord(Guid.NewGuid(), new DateOnly(2026, 1, 1).AddDays(worker * 10 + i), 8m));
            }))
            .ToArray();

        Task.WaitAll(tasks);

        Assert.Equal(80, new JsonRepository<AttendanceRecord>(_dir.Path).GetAll().Count);
    }

    [Fact]
    public void Operations_WaitWhileAnotherHolderOwnsTheFileLock()
    {
        var repo = NewEmployeeRepo();
        var lockFile = _dir.FileIn("Employee.json.lock");
        var held = new FileStream(lockFile, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

        var read = Task.Run(() => repo.GetAll());
        Assert.False(read.Wait(300)); // đang bị chặn bởi khóa file

        held.Dispose();

        Assert.True(read.Wait(5000));
        Assert.Empty(read.Result);
    }

    // ===== Khởi tạo =====

    [Fact]
    public void Constructor_CreatesMissingDirectory()
    {
        var nested = Path.Combine(_dir.Path, "a", "b");

        new JsonRepository<Employee>(nested);

        Assert.True(Directory.Exists(nested));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyDirectory_ThrowsHrException(string directory)
    {
        Assert.Throws<HrException>(() => new JsonRepository<Employee>(directory));
    }

    [Fact]
    public void Constructor_DirectoryPathIsExistingFile_ThrowsHrException()
    {
        var file = _dir.FileIn("not-a-directory");
        File.WriteAllText(file, "x");

        Assert.Throws<HrException>(() => new JsonRepository<Employee>(file));
    }
}
