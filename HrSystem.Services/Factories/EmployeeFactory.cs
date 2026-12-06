using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;
using HrSystem.Services.Models;

namespace HrSystem.Services.Factories;

/// <summary>
/// FACTORY: nơi duy nhất biết cách chọn và dựng từng lớp con của Employee.
/// Muốn thêm loại nhân viên mới (ví dụ Freelancer): thêm một lớp con, một giá trị enum
/// và một dòng trong switch dưới đây, các Service khác không phải sửa.
/// </summary>
public sealed class EmployeeFactory : IEmployeeFactory
{
    public Employee Create(NewEmployeeData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (data.Allowance.Amount < 0)
            throw new InvalidEmployeeDataException("Phụ cấp không được âm.");

        var contract = CreateContract(data);

        Employee employee = data.Type switch
        {
            EmployeeType.FullTime => new FullTimeEmployee(data.FullName, data.Email, data.BaseSalary, contract)
            {
                Allowance = data.Allowance
            },
            EmployeeType.Manager => new Manager(data.FullName, data.Email, data.BaseSalary, contract)
            {
                Allowance = data.Allowance
            },
            EmployeeType.PartTime => new PartTimeEmployee(data.FullName, data.Email, data.BaseSalary, contract),
            EmployeeType.Intern => new Intern(data.FullName, data.Email, data.BaseSalary, contract),
            _ => throw new InvalidEmployeeDataException($"Loại nhân viên '{data.Type}' chưa được hỗ trợ.")
        };

        if (!string.IsNullOrWhiteSpace(data.Department))
            employee.DepartmentName = data.Department.Trim();
        employee.Address = data.Address;

        return employee;
    }

    private static Contract CreateContract(NewEmployeeData data)
    {
        switch (data.ContractType)
        {
            case ContractType.Indefinite:
                return new IndefiniteContract { StartDate = data.ContractStart };

            case ContractType.FixedTerm:
                if (data.ContractEnd is null)
                    throw new InvalidEmployeeDataException("Hợp đồng có thời hạn phải có ngày kết thúc.");
                if (data.ContractEnd < data.ContractStart)
                    throw new InvalidEmployeeDataException("Ngày kết thúc hợp đồng phải sau ngày bắt đầu.");
                return new FixedTermContract { StartDate = data.ContractStart, EndDate = data.ContractEnd.Value };

            default:
                throw new InvalidEmployeeDataException($"Loại hợp đồng '{data.ContractType}' chưa được hỗ trợ.");
        }
    }
}
