using System.Reflection;
using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Tests.Support;

/// <summary>Dữ liệu mẫu dùng chung cho các test.</summary>
internal static class TestData
{
    public static readonly DateOnly ContractStart = new(2024, 1, 1);

    public static Contract Indefinite() => new IndefiniteContract { StartDate = ContractStart };

    public static Contract FixedTerm() =>
        new FixedTermContract { StartDate = ContractStart, EndDate = new DateOnly(2027, 12, 31) };

    public static FullTimeEmployee FullTime(string email = "binh.tran@company.com") =>
        new("Trần Thị Bình", email, new Money(20_000_000m), Indefinite())
        {
            Allowance = new Money(1_000_000m),
            DepartmentName = "Engineering"
        };

    public static PartTimeEmployee PartTime(string email = "em.hoang@company.com") =>
        new("Hoàng Văn Em", email, new Money(80_000m), FixedTerm()) { DepartmentName = "Sales" };

    public static Intern Intern(string email = "dung.pham@company.com") =>
        new("Phạm Thị Dung", email, new Money(4_000_000m), FixedTerm());

    public static Manager Manager(string email = "an.nguyen@company.com") =>
        new("Nguyễn Văn An", email, new Money(30_000_000m), Indefinite())
        {
            Allowance = new Money(3_000_000m),
            DepartmentName = "Engineering"
        };

    /// <summary>Gán Id cho thực thể (Id có private set) để dựng tình huống "cùng Id, khác kiểu".</summary>
    public static T WithId<T>(T employee, Guid id) where T : Employee
    {
        typeof(Employee).GetProperty(nameof(Employee.Id), BindingFlags.Public | BindingFlags.Instance)!
            .SetValue(employee, id);
        return employee;
    }
}
