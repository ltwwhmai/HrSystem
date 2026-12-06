using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Services.Policies;

/// <summary>STRATEGY (mặc định): không thưởng. Đặt cuối danh sách để làm phương án dự phòng.</summary>
public sealed class NoBonusPolicy : IBonusPolicy
{
    public string Name => "Không thưởng";

    public bool AppliesTo(Employee employee) => true;

    public Money CalculateBonus(Employee employee, Money gross) => Money.Zero;
}
