using System.Text.Json.Serialization;
using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>
/// Quản lý: cấp kế thừa thứ 3 (Employee -> FullTimeEmployee -> Manager).
/// Tái sử dụng cách tính của lớp cha qua base.CalculateGrossSalary() rồi cộng
/// phụ cấp quản lý, thay vì chép lại công thức.
/// Manager thay thế được FullTimeEmployee ở mọi nơi (nguyên lý Liskov).
/// </summary>
public class Manager : FullTimeEmployee
{
    public static readonly Money AllowancePerReport = new(500_000m);

    [JsonConstructor]
    protected Manager() { }

    public Manager(string fullName, string email, Money baseSalary, Contract contract)
        : base(fullName, email, baseSalary, contract) { }

    /// <summary>Số người cùng phòng. Do DepartmentService tự đồng bộ, không nhập tay.</summary>
    public int TeamSize { get; set; }

    public override Money CalculateGrossSalary(WorkSummary work) =>
        base.CalculateGrossSalary(work) + AllowancePerReport * TeamSize;

    public override string GetRoleTitle() => "Quản lý";
}
