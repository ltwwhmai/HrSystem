namespace HrSystem.Core.Abstractions;

/// <summary>
/// Repository generic. Service chỉ phụ thuộc interface này (Dependency Inversion),
/// nên đổi nơi lưu (JSON, SQLite, bộ nhớ khi test) không phải sửa Service.
/// </summary>
public interface IRepository<T> where T : IEntity
{
    T? GetById(Guid id);

    /// <summary>Trả về bản sao danh sách tại thời điểm gọi.</summary>
    IReadOnlyList<T> GetAll();

    void Add(T entity);
    void Update(T entity);
    void Delete(Guid id);
}
