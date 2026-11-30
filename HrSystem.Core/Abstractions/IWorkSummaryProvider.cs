using HrSystem.Core.Common;
using HrSystem.Core.Models;

namespace HrSystem.Core.Abstractions;

/// <summary>
/// Cung cấp dữ liệu làm việc (giờ làm, ngày nghỉ không lương) cho PayrollService.
/// Nhờ interface này PayrollService không phụ thuộc trực tiếp vào chấm công/nghỉ phép
/// và dễ test bằng một lớp giả (fake).
/// </summary>
public interface IWorkSummaryProvider
{
    WorkSummary GetWorkSummary(Employee employee, PayPeriod period);
}
