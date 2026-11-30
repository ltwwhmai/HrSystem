namespace HrSystem.Core.Common;

/// <summary>
/// Value object cho tiền tệ. Dùng struct bất biến thay vì decimal "trần"
/// để code nghiệp vụ có ngữ nghĩa rõ ràng (Money, không phải một con số bất kỳ).
/// </summary>
public readonly record struct Money(decimal Amount) : IComparable<Money>
{
    public static Money Zero => new(0m);

    public static Money Sum(IEnumerable<Money> items) => new(items.Sum(m => m.Amount));

    public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);
    public static Money operator -(Money a, Money b) => new(a.Amount - b.Amount);
    public static Money operator *(Money a, decimal factor) => new(a.Amount * factor);

    /// <summary>Làm tròn về đồng (không lẻ).</summary>
    public Money Round() => new(Math.Round(Amount, 0, MidpointRounding.AwayFromZero));

    public int CompareTo(Money other) => Amount.CompareTo(other.Amount);

    public override string ToString() => $"{Amount:N0} VND";
}
