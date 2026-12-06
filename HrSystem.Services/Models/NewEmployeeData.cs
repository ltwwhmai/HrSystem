using HrSystem.Core.Common;

namespace HrSystem.Services.Models;

/// <summary>
/// Dữ liệu đầu vào để tạo nhân viên mới (DTO). Giao diện gom dữ liệu vào đây rồi giao cho
/// EmployeeService, nên tầng giao diện không phải biết cách dựng từng lớp con.
/// </summary>
public sealed record NewEmployeeData(
    EmployeeType Type,
    string FullName,
    string Email,
    Money BaseSalary,
    ContractType ContractType,
    DateOnly ContractStart,
    DateOnly? ContractEnd,
    string Department,
    Money Allowance = default,
    Address? Address = null);
