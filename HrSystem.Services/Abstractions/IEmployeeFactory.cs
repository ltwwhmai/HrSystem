using HrSystem.Core.Models;
using HrSystem.Services.Models;

namespace HrSystem.Services.Abstractions;

/// <summary>FACTORY: tạo đúng lớp con của Employee từ dữ liệu đầu vào.</summary>
public interface IEmployeeFactory
{
    Employee Create(NewEmployeeData data);
}
