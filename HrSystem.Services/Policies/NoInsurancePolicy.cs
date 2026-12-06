using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Services.Policies;

/// <summary>STRATEGY (mặc định): không đóng bảo hiểm. Đặt cuối danh sách để làm phương án dự phòng.</summary>
public sealed class NoInsurancePolicy : IInsurancePolicy
{
    public string Name => "Không bảo hiểm";

    public bool AppliesTo(Employee employee) => true;

    public Money CalculateInsurance(Employee employee, Money gross) => Money.Zero;
}
