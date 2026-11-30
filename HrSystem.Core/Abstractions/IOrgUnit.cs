using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Core.Abstractions;

/// <summary>
/// ĐIỂM NEO cho Composite pattern.
/// Bản lõi chỉ có Department implement. Khi mở rộng: thêm Company và Team cùng
/// implement IOrgUnit, Department/Company giữ danh sách IOrgUnit con và
/// GetHeadcount()/GetTotalCost() gọi đệ quy xuống con. Lớp Employee không phải sửa.
/// </summary>
public interface IOrgUnit
{
    string Name { get; }
    int GetHeadcount();
    Money GetTotalCost(Func<Employee, Money> costOf);
}
