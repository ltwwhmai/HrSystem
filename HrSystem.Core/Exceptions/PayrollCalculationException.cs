namespace HrSystem.Core.Exceptions;

public sealed class PayrollCalculationException : HrException
{
    public PayrollCalculationException(string message) : base(message) { }
}
