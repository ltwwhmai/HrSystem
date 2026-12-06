using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;

namespace HrSystem.Services;

/// <summary>UC3: ghi nhận giờ làm việc.</summary>
public sealed class AttendanceService : IAttendanceService
{
    private readonly IRepository<AttendanceRecord> _records;
    private readonly IRepository<Employee> _employees;

    public AttendanceService(IRepository<AttendanceRecord> records, IRepository<Employee> employees)
    {
        _records = records;
        _employees = employees;
    }

    /// <summary>
    /// Quy tắc: nhân viên phải có hợp đồng hiệu lực vào ngày đó (R9)
    /// và mỗi ngày chỉ được chấm công một lần (R10). Giờ làm 0 đến 24 do AttendanceRecord kiểm tra (R3).
    /// </summary>
    public AttendanceRecord Record(Guid employeeId, DateOnly date, decimal hoursWorked)
    {
        var employee = _employees.GetById(employeeId) ?? throw new EmployeeNotFoundException(employeeId);

        if (!employee.Contract.IsActiveOn(date))
            throw new AttendanceException($"Hợp đồng của {employee.FullName} không có hiệu lực vào ngày {date:dd/MM/yyyy}.");

        if (_records.GetAll().Any(r => r.EmployeeId == employeeId && r.Date == date))
            throw new AttendanceException($"{employee.FullName} đã được chấm công ngày {date:dd/MM/yyyy}.");

        var record = new AttendanceRecord(employeeId, date, hoursWorked);
        _records.Add(record);
        return record;
    }

    public IReadOnlyList<AttendanceRecord> GetByPeriod(Guid employeeId, PayPeriod period) =>
        _records.GetAll()
            .Where(r => r.EmployeeId == employeeId && r.Date >= period.Start && r.Date <= period.End)
            .OrderBy(r => r.Date)
            .ToList();
}
