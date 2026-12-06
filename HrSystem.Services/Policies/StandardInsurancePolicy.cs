using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Configuration;
using HrSystem.Core.Models;

namespace HrSystem.Services.Policies;

/// <summary>STRATEGY (cụ thể): bảo hiểm bắt buộc theo tỉ lệ lương gộp, áp dụng cho nhân viên chính thức và quản lý.</summary>
public sealed class StandardInsurancePolicy : IInsurancePolicy
{
    private readonly PayrollSettings _settings;

    public StandardInsurancePolicy(PayrollSettings settings) => _settings = settings;

    public string Name => "Bảo hiểm bắt buộc";

    public bool AppliesTo(Employee employee) => employee is FullTimeEmployee;

    public Money CalculateInsurance(Employee employee, Money gross) =>
        (gross * _settings.InsuranceRate).Round();
}
