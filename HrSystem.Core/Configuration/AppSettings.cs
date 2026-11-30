namespace HrSystem.Core.Configuration;

/// <summary>Gốc của cấu hình, ánh xạ 1-1 với file appsettings.json.</summary>
public sealed class AppSettings
{
    public StorageSettings Storage { get; set; } = new();
    public PayrollSettings Payroll { get; set; } = new();
    public LeaveSettings Leave { get; set; } = new();
}
