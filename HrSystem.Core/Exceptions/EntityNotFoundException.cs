namespace HrSystem.Core.Exceptions;

/// <summary>Không tìm thấy thực thể theo Id (nhân viên, đơn phép...).</summary>
public class EntityNotFoundException : HrException
{
    public EntityNotFoundException(string entityName, Guid id)
        : base($"Không tìm thấy {entityName} có Id = {id}.") { }
}
