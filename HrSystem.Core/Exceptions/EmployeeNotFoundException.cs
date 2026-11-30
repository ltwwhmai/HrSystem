namespace HrSystem.Core.Exceptions;

public sealed class EmployeeNotFoundException : EntityNotFoundException
{
    public EmployeeNotFoundException(Guid id) : base("nhân viên", id) { }
}
