using System.Text.Json.Serialization;
using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>Nhân viên bán thời gian. BaseSalary = lương theo giờ.</summary>
public class PartTimeEmployee : Employee
{
    [JsonConstructor]
    protected PartTimeEmployee() { }

    public PartTimeEmployee(string fullName, string email, Money hourlyRate, Contract contract)
        : base(fullName, email, hourlyRate, contract) { }

    public override Money CalculateGrossSalary(WorkSummary work) =>
        BaseSalary * work.HoursWorked;

    public override string GetRoleTitle() => "Nhân viên bán thời gian";
}
