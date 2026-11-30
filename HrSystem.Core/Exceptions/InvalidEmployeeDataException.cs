namespace HrSystem.Core.Exceptions;

public sealed class InvalidEmployeeDataException : HrException
{
    public InvalidEmployeeDataException(string message) : base(message) { }
}
