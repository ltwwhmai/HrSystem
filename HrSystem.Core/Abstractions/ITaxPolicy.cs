using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Core.Abstractions;

/// <summary>
/// STRATEGY: chính sách thuế. PayrollService chọn chính sách đầu tiên có
/// AppliesTo(employee) == true, nên thêm chính sách mới = thêm một lớp,
/// không sửa PayrollService (Open/Closed).
/// </summary>
public interface ITaxPolicy
{
    string Name { get; }
    bool AppliesTo(Employee employee);

    /// <param name="income">Thu nhập tính thuế (gross + thưởng - bảo hiểm), trước giảm trừ.</param>
    Money CalculateTax(Money income);
}
