using System.Text.Json.Serialization;
using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>Hợp đồng không thời hạn: có hiệu lực từ ngày bắt đầu trở đi.</summary>
public sealed class IndefiniteContract : Contract
{
    [JsonIgnore]
    public override ContractType Type => ContractType.Indefinite;

    public override bool IsActiveOn(DateOnly date) => date >= StartDate;

    public override bool IsActiveDuring(PayPeriod period) => StartDate <= period.End;
}
