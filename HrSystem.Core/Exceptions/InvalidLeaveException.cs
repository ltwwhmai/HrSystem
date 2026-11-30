namespace HrSystem.Core.Exceptions;

public sealed class InvalidLeaveException : HrException
{
    public InvalidLeaveException(string message) : base(message) { }
}
