namespace HrSystem.Core.Exceptions;

public sealed class DuplicateEmployeeException : HrException
{
    public DuplicateEmployeeException(string email)
        : base($"Email '{email}' đã tồn tại.") { }
}
