using System.Text.Json.Serialization;
using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>
/// Thực tập sinh. BaseSalary = trợ cấp tháng cố định.
/// sealed: không cho kế thừa tiếp (ví dụ minh họa từ khóa sealed khi bảo vệ).
/// </summary>
public sealed class Intern : Employee
{
    [JsonConstructor]
    private Intern() { }

    public Intern(string fullName, string email, Money monthlyStipend, Contract contract)
        : base(fullName, email, monthlyStipend, contract) { }

    public override Money CalculateGrossSalary(WorkSummary work) => BaseSalary;

    public override string GetRoleTitle() => "Thực tập sinh";
}
