using System.Text.Json.Serialization;
using HrSystem.Core.Abstractions;
using HrSystem.Core.Exceptions;

namespace HrSystem.Core.Models;

/// <summary>Một bản ghi chấm công: nhân viên X làm bao nhiêu giờ vào ngày Y.</summary>
public sealed class AttendanceRecord : IEntity
{
    [JsonConstructor]
    private AttendanceRecord() { }

    public AttendanceRecord(Guid employeeId, DateOnly date, decimal hoursWorked)
    {
        if (hoursWorked is < 0 or > 24)
            throw new AttendanceException("Số giờ làm phải trong khoảng 0 đến 24.");

        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        Date = date;
        HoursWorked = hoursWorked;
    }

    [JsonInclude] public Guid Id { get; private set; }
    [JsonInclude] public Guid EmployeeId { get; private set; }
    [JsonInclude] public DateOnly Date { get; private set; }
    [JsonInclude] public decimal HoursWorked { get; private set; }
}
