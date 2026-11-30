using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Core.Abstractions;

/// <summary>STRATEGY: chính sách thưởng.</summary>
public interface IBonusPolicy
{
    string Name { get; }
    bool AppliesTo(Employee employee);
    Money CalculateBonus(Employee employee, Money gross);
}
