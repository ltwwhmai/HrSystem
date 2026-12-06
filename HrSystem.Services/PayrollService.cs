using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Services.Abstractions;

namespace HrSystem.Services;

/// <summary>
/// UC6: tính lương. Đây là CONTEXT của Strategy: không tự biết công thức thuế/thưởng/bảo hiểm
/// mà ủy quyền cho các policy được tiêm vào. Thêm chính sách mới không phải sửa lớp này.
/// Lương gộp lấy từ employee.CalculateGrossSalary() nên là đa hình (mỗi loại nhân viên tính khác nhau).
/// </summary>
public sealed class PayrollService : IPayrollService
{
    private readonly IRepository<Employee> _employees;
    private readonly IWorkSummaryProvider _workSummary;
    private readonly IReadOnlyList<ITaxPolicy> _taxPolicies;
    private readonly IReadOnlyList<IBonusPolicy> _bonusPolicies;
    private readonly IReadOnlyList<IInsurancePolicy> _insurancePolicies;

    public PayrollService(
        IRepository<Employee> employees,
        IWorkSummaryProvider workSummary,
        IEnumerable<ITaxPolicy> taxPolicies,
        IEnumerable<IBonusPolicy> bonusPolicies,
        IEnumerable<IInsurancePolicy> insurancePolicies)
    {
        _employees = employees;
        _workSummary = workSummary;
        _taxPolicies = taxPolicies.ToList();
        _bonusPolicies = bonusPolicies.ToList();
        _insurancePolicies = insurancePolicies.ToList();
    }

    /// <summary>Quy tắc R8: chỉ tính lương khi hợp đồng có hiệu lực trong kỳ.</summary>
    public Payslip Calculate(Guid employeeId, PayPeriod period)
    {
        var employee = _employees.GetById(employeeId) ?? throw new EmployeeNotFoundException(employeeId);

        if (!employee.Contract.IsActiveDuring(period))
            throw new PayrollCalculationException(
                $"Hợp đồng của {employee.FullName} không có hiệu lực trong kỳ {period}.");

        var work = _workSummary.GetWorkSummary(employee, period);
        var gross = employee.CalculateGrossSalary(work);

        if (gross.Amount < 0)
            throw new PayrollCalculationException($"Lương gộp của {employee.FullName} bị âm trong kỳ {period}.");

        var bonus = Pick(_bonusPolicies, p => p.AppliesTo(employee), "thưởng", employee)
            .CalculateBonus(employee, gross);
        var insurance = Pick(_insurancePolicies, p => p.AppliesTo(employee), "bảo hiểm", employee)
            .CalculateInsurance(employee, gross);

        var income = gross + bonus - insurance;
        var tax = Pick(_taxPolicies, p => p.AppliesTo(employee), "thuế", employee)
            .CalculateTax(income);

        return new Payslip(employee.Id, employee.FullName, period, gross, bonus, insurance, tax);
    }

    public IReadOnlyList<Payslip> CalculateAll(PayPeriod period) =>
        _employees.GetAll()
            .Where(e => e.Contract.IsActiveDuring(period))
            .OrderBy(e => e.FullName)
            .Select(e => Calculate(e.Id, period))
            .ToList();

    /// <summary>Chọn chính sách đầu tiên phù hợp; thứ tự đăng ký quyết định độ ưu tiên.</summary>
    private static T Pick<T>(IReadOnlyList<T> policies, Func<T, bool> appliesTo, string kind, Employee employee)
    {
        foreach (var policy in policies)
        {
            if (appliesTo(policy))
                return policy;
        }

        throw new PayrollCalculationException($"Không có chính sách {kind} nào áp dụng cho {employee.FullName}.");
    }
}
