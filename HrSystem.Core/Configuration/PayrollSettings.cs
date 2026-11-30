namespace HrSystem.Core.Configuration;

/// <summary>Các thông số tính lương, tách ra file cấu hình để đổi mà không sửa code.</summary>
public sealed class PayrollSettings
{
    public decimal InsuranceRate { get; set; } = 0.105m;
    public decimal FlatTaxRate { get; set; } = 0.10m;
    public decimal PersonalDeduction { get; set; } = 11_000_000m;
    public decimal PerformanceBonusRate { get; set; } = 0.10m;

    public List<TaxBracket> TaxBrackets { get; set; } = new()
    {
        new TaxBracket { UpTo = 5_000_000m, Rate = 0.05m },
        new TaxBracket { UpTo = 10_000_000m, Rate = 0.10m },
        new TaxBracket { UpTo = 18_000_000m, Rate = 0.15m },
        new TaxBracket { UpTo = 32_000_000m, Rate = 0.20m },
        new TaxBracket { UpTo = 52_000_000m, Rate = 0.25m },
        new TaxBracket { UpTo = 80_000_000m, Rate = 0.30m },
        new TaxBracket { UpTo = null, Rate = 0.35m }
    };
}
