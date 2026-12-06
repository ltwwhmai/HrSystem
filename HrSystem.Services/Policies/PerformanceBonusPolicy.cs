using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Models;

namespace HrSystem.Services.Policies;

/// <summary>STRATEGY (cụ thể): thưởng hiệu suất theo tỉ lệ lương gộp, chỉ áp dụng cho Manager.</summary>
public sealed class PerformanceBonusPolicy : IBonusPolicy
{
    private readonly PayrollSettings _settings;

    public PerformanceBonusPolicy(PayrollSettings settings) => _settings = settings;

    public string Name => "Thưởng hiệu suất";

    public bool AppliesTo(Employee employee) => employee is Manager;

    public Money CalculateBonus(Employee employee, Money gross) =>
        (gross * _settings.PerformanceBonusRate).Round();
}
