using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;

namespace HrSystem.ConsoleApp.Common;

/// <summary>
/// Cho người dùng chọn một nhân viên từ danh sách (không phải gõ Guid).
/// Dùng chung cho nhiều menu để tránh lặp code.
/// </summary>
public sealed class EmployeePicker
{
    private readonly ConsoleIO _io;
    private readonly IEmployeeService _employees;

    public EmployeePicker(ConsoleIO io, IEmployeeService employees)
    {
        _io = io;
        _employees = employees;
    }

    /// <summary>Lọc theo từ khóa rồi chọn. Trả về null nếu không có ai hoặc người dùng hủy.</summary>
    public Employee? Pick(string prompt)
    {
        var keyword = _io.ReadString("Từ khóa lọc theo tên/email/phòng (Enter = tất cả)", allowEmpty: true);
        var matches = _employees.Search(keyword);

        if (matches.Count == 0)
        {
            _io.Error("Không có nhân viên phù hợp.");
            return null;
        }

        return PickFrom(matches, prompt);
    }

    public Employee? PickFrom(IReadOnlyList<Employee> candidates, string prompt)
    {
        var index = _io.ChooseIndex(prompt, candidates.Select(DisplayFormat.FormatEmployeeRow).ToList());
        return index < 0 ? null : candidates[index];
    }
}
