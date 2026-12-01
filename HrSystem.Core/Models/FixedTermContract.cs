using System.Text.Json.Serialization;
using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>Hợp đồng có thời hạn: chỉ có hiệu lực trong khoảng [StartDate, EndDate].</summary>
public sealed class FixedTermContract : Contract
{
    [JsonRequired]
    public DateOnly EndDate { get; init; }

    [JsonIgnore]
    public override ContractType Type => ContractType.FixedTerm;

    public override bool IsActiveOn(DateOnly date) => date >= StartDate && date <= EndDate;

    public override bool IsActiveDuring(PayPeriod period) =>
        StartDate <= period.End && EndDate >= period.Start;
}
