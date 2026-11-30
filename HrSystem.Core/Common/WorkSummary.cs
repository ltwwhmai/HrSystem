namespace HrSystem.Core.Common;

/// <summary>
/// Dữ liệu làm việc của một nhân viên trong một kỳ lương.
/// Được truyền vào CalculateGrossSalary() để Employee không phải biết gì về
/// chấm công hay nghỉ phép (giảm phụ thuộc giữa các lớp).
/// </summary>
public readonly record struct WorkSummary(PayPeriod Period, decimal HoursWorked, int UnpaidLeaveDays);
