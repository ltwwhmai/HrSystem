using System.Net.Mail;
using System.Text.Json.Serialization;
using HrSystem.Core.Abstractions;
using HrSystem.Core.Common;
using HrSystem.Core.Exceptions;

namespace HrSystem.Core.Models;

/// <summary>
/// Lớp trừu tượng gốc của cây kế thừa nhân viên.
///
/// Thể hiện:
/// - Trừu tượng: abstract class, không tạo trực tiếp được.
/// - Đóng gói: FullName/Email/BaseSalary có validate, Id chỉ gán một lần (private set).
/// - Đa hình: CalculateGrossSalary() là abstract, mỗi lớp con tính một kiểu.
/// - Composition: Employee có Contract và Address.
///
/// Ý nghĩa của BaseSalary tùy loại nhân viên (xem từng lớp con):
/// lương tháng (FullTime, Manager), lương theo giờ (PartTime), trợ cấp tháng (Intern).
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(FullTimeEmployee), "fullTime")]
[JsonDerivedType(typeof(PartTimeEmployee), "partTime")]
[JsonDerivedType(typeof(Intern), "intern")]
[JsonDerivedType(typeof(Manager), "manager")]
public abstract class Employee : IEntity
{
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private Money _baseSalary;

    /// <summary>Constructor cho bộ deserialize JSON (lớp con gọi lại). Không dùng trong nghiệp vụ.</summary>
    protected Employee() { }

    protected Employee(string fullName, string email, Money baseSalary, Contract contract)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Email = email;
        BaseSalary = baseSalary;
        Contract = contract ?? throw new InvalidEmployeeDataException("Nhân viên phải có hợp đồng.");
    }

    // [JsonRequired]: file JSON thiếu trường này thì báo lỗi ngay khi đọc, thay vì tạo ra
    // nhân viên "rỗng" (tên trống, không có hợp đồng) rồi lỗi NullReference ở chỗ khác.
    [JsonInclude, JsonRequired]
    public Guid Id { get; private set; }

    [JsonRequired]
    public string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidEmployeeDataException("Họ tên không được để trống.");
            _fullName = value.Trim();
        }
    }

    [JsonRequired]
    public string Email
    {
        get => _email;
        set
        {
            if (!IsValidEmail(value))
                throw new InvalidEmployeeDataException($"Email '{value}' không hợp lệ.");
            _email = value.Trim().ToLowerInvariant();
        }
    }

    [JsonRequired]
    public Money BaseSalary
    {
        get => _baseSalary;
        set
        {
            if (value.Amount < 0)
                throw new InvalidEmployeeDataException("Lương cơ sở không được âm.");
            _baseSalary = value;
        }
    }

    [JsonRequired]
    public Contract Contract { get; set; } = null!;
    public Address? Address { get; set; }
    public string DepartmentName { get; set; } = "Chưa phân phòng";

    /// <summary>Lương gộp (trước thưởng, bảo hiểm, thuế) trong một kỳ. Mỗi lớp con tự định nghĩa.</summary>
    public abstract Money CalculateGrossSalary(WorkSummary work);

    /// <summary>Chức danh hiển thị. virtual: lớp con có thể override, không bắt buộc.</summary>
    public virtual string GetRoleTitle() => "Nhân viên";

    public override string ToString() =>
        $"[{GetRoleTitle()}] {FullName} <{Email}> - {DepartmentName}";

    private static bool IsValidEmail(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        var text = value.Trim();
        return MailAddress.TryCreate(text, out var addr) && addr.Address == text;
    }
}
