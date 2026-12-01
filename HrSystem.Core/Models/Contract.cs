using System.Text.Json.Serialization;
using HrSystem.Core.Common;

namespace HrSystem.Core.Models;

/// <summary>
/// Hợp đồng lao động. Employee "CÓ MỘT" Contract (composition), không phải "LÀ MỘT".
/// Lý do chọn composition: hợp đồng thay đổi theo thời gian (thử việc -> chính thức)
/// còn loại nhân viên thì không đổi, nên không gộp hai thứ vào một cây kế thừa.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(IndefiniteContract), "indefinite")]
[JsonDerivedType(typeof(FixedTermContract), "fixedTerm")]
public abstract class Contract
{
    [JsonRequired]
    public DateOnly StartDate { get; init; }

    [JsonIgnore]
    public abstract ContractType Type { get; }

    /// <summary>Đa hình: mỗi loại hợp đồng có cách xác định "còn hiệu lực" riêng.</summary>
    public abstract bool IsActiveOn(DateOnly date);

    /// <summary>Hợp đồng có hiệu lực ở bất kỳ ngày nào trong kỳ lương không.</summary>
    public abstract bool IsActiveDuring(PayPeriod period);
}
