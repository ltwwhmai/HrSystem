namespace HrSystem.Core.Configuration;

/// <summary>Một bậc thuế lũy tiến. UpTo = null nghĩa là bậc cuối (không giới hạn trên).</summary>
public sealed class TaxBracket
{
    public decimal? UpTo { get; set; }
    public decimal Rate { get; set; }
}
