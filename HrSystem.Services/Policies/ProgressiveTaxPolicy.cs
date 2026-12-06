using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Models;

namespace HrSystem.Services.Policies;

/// <summary>
/// STRATEGY (cụ thể): thuế thu nhập lũy tiến theo bậc, áp dụng cho nhân viên chính thức và quản lý.
/// Quy tắc R7: thu nhập tính thuế = thu nhập - giảm trừ bản thân, sau đó tính theo từng bậc.
/// Các bậc và mức giảm trừ đọc từ cấu hình, không gán cứng.
/// </summary>
public sealed class ProgressiveTaxPolicy : ITaxPolicy
{
    private readonly PayrollSettings _settings;

    public ProgressiveTaxPolicy(PayrollSettings settings) => _settings = settings;

    public string Name => "Thuế lũy tiến";

    public bool AppliesTo(Employee employee) => employee is FullTimeEmployee;

    public Money CalculateTax(Money income)
    {
        var taxable = income.Amount - _settings.PersonalDeduction;
        if (taxable <= 0)
            return Money.Zero;

        decimal tax = 0;
        decimal lower = 0;

        foreach (var bracket in _settings.TaxBrackets.OrderBy(b => b.UpTo ?? decimal.MaxValue))
        {
            var upper = bracket.UpTo ?? decimal.MaxValue;
            tax += (Math.Min(taxable, upper) - lower) * bracket.Rate;

            if (taxable <= upper)
                break;

            lower = upper;
        }

        return new Money(tax).Round();
    }
}
