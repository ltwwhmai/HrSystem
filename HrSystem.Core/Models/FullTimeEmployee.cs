using System.Text.Json.Serialization;
using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>Nhân viên chính thức. BaseSalary = lương tháng.</summary>
public class FullTimeEmployee : Employee
{
    /// <summary>Số ngày công chuẩn dùng để trừ lương nghỉ không lương.</summary>
    public const int StandardWorkDays = 22;

    [JsonConstructor]
    protected FullTimeEmployee() { }

    public FullTimeEmployee(string fullName, string email, Money baseSalary, Contract contract)
        : base(fullName, email, baseSalary, contract) { }

    public Money Allowance { get; set; } = Money.Zero;

    /// <summary>Quy tắc: nghỉ không lương bị trừ theo (lương / 22) mỗi ngày.</summary>
    public override Money CalculateGrossSalary(WorkSummary work)
    {
        // Nhân trước, chia sau để không mất độ chính xác; làm tròn đồng.
        var unpaidDeduction = new Money(BaseSalary.Amount * work.UnpaidLeaveDays / StandardWorkDays).Round();
        return BaseSalary + Allowance - unpaidDeduction;
    }

    public override string GetRoleTitle() => "Nhân viên chính thức";
}
