using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Core.Abstractions;

/// <summary>STRATEGY: chính sách bảo hiểm bắt buộc.</summary>
public interface IInsurancePolicy
{
    string Name { get; }
    bool AppliesTo(Employee employee);
    Money CalculateInsurance(Employee employee, Money gross);
}
