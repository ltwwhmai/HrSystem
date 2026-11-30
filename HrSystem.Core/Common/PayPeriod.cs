namespace HrSystem.Core.Common;

/// <summary>Kỳ lương (tháng/năm). Bất biến, tự kiểm tra hợp lệ khi tạo.</summary>
public readonly record struct PayPeriod
{
    public int Year { get; }
    public int Month { get; }

    public PayPeriod(int year, int month)
    {
        if (month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month), "Tháng phải từ 1 đến 12.");
        Year = year;
        Month = month;
    }

    public DateOnly Start => new(Year, Month, 1);
    public DateOnly End => Start.AddMonths(1).AddDays(-1);

    public override string ToString() => $"{Month:00}/{Year}";
}
