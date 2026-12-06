using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Models;

namespace HrSystem.Services.Policies;

/// <summary>STRATEGY (cụ thể): thuế đồng giá cho nhân viên bán thời gian và thực tập sinh.</summary>
public sealed class FlatTaxPolicy : ITaxPolicy
{
    private readonly PayrollSettings _settings;

    public FlatTaxPolicy(PayrollSettings settings) => _settings = settings;

    public string Name => "Thuế đồng giá";

    public bool AppliesTo(Employee employee) => employee is PartTimeEmployee or Intern;

    public Money CalculateTax(Money income) =>
        income.Amount <= 0 ? Money.Zero : (income * _settings.FlatTaxRate).Round();
}
