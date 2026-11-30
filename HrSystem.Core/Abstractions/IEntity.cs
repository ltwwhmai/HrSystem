namespace HrSystem.Core.Abstractions;

/// <summary>Mọi thực thể lưu trữ được đều có định danh duy nhất.</summary>
public interface IEntity
{
    Guid Id { get; }
}
