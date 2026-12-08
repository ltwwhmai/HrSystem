using System.Text.Json;
using HrSystem.Core.Abstractions;

namespace HrSystem.Tests.Support;

/// <summary>
/// Kho trong bộ nhớ cho test Services. Giống JsonRepository thật ở điểm quan trọng nhất:
/// mọi thứ đi vào và đi ra đều là BẢN SAO (qua JSON), nên sửa object đang cầm mà quên gọi Update
/// thì dữ liệu trong kho không đổi và test sẽ đỏ, thay vì pass nhờ dùng chung tham chiếu.
/// </summary>
internal sealed class FakeRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<string> _items = new();

    public T? GetById(Guid id)
    {
        var json = _items.FirstOrDefault(j => Clone(j).Id == id);
        return json is null ? default : Clone(json);
    }

    public IReadOnlyList<T> GetAll() => _items.Select(Clone).ToList();

    public void Add(T entity) => _items.Add(Snapshot(entity));

    public void Update(T entity)
    {
        var index = _items.FindIndex(j => Clone(j).Id == entity.Id);
        if (index < 0) throw new InvalidOperationException($"Không có Id {entity.Id} trong kho giả.");
        _items[index] = Snapshot(entity);
    }

    public void Delete(Guid id) => _items.RemoveAll(j => Clone(j).Id == id);

    // Serialize theo kiểu T (lớp cha) để giữ "$type" của các lớp con.
    private static string Snapshot(T entity) => JsonSerializer.Serialize<T>(entity);

    private static T Clone(string json) => JsonSerializer.Deserialize<T>(json)!;
}
