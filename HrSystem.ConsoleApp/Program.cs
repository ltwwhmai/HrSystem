using System.Text;
using HrSystem.ConsoleApp;
using HrSystem.ConsoleApp.Common;
using HrSystem.ConsoleApp.Menus;
using HrSystem.ConsoleApp.Session;
using HrSystem.Core.Abstractions;
using HrSystem.Core.Exceptions;
using HrSystem.Core.Models;
using HrSystem.Infrastructure.Configuration;
using HrSystem.Infrastructure.Persistence;
using HrSystem.Services;
using HrSystem.Services.Factories;
using HrSystem.Services.Policies;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

try
{
    // ===== COMPOSITION ROOT: nơi DUY NHẤT biết các lớp cụ thể và nối chúng lại với nhau =====

    // Cấu hình: đọc từ appsettings.json cạnh file chạy, không gán cứng đường dẫn.
    var settings = AppSettingsLoader.Load(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
    var dataDirectory = DataPathResolver.Resolve(settings.Storage.DataDirectory);

    // Tầng lưu trữ. Muốn đổi sang SQLite chỉ cần thay 4 dòng này.
    IRepository<Employee> employeeRepo = new JsonRepository<Employee>(dataDirectory);
    IRepository<AttendanceRecord> attendanceRepo = new JsonRepository<AttendanceRecord>(dataDirectory);
    IRepository<LeaveRequest> leaveRepo = new JsonRepository<LeaveRequest>(dataDirectory);

    // Các chính sách (Strategy). Thứ tự = độ ưu tiên: chính sách cụ thể trước, mặc định sau cùng.
    var payroll = settings.Payroll;
    var taxPolicies = new ITaxPolicy[] { new ProgressiveTaxPolicy(payroll), new FlatTaxPolicy(payroll) };
    var bonusPolicies = new IBonusPolicy[] { new PerformanceBonusPolicy(payroll), new NoBonusPolicy() };
    var insurancePolicies = new IInsurancePolicy[] { new StandardInsurancePolicy(payroll), new NoInsurancePolicy() };

    // Tầng nghiệp vụ.
    var employeeService = new EmployeeService(employeeRepo, new EmployeeFactory());
    var departmentService = new DepartmentService(employeeRepo);
    var attendanceService = new AttendanceService(attendanceRepo, employeeRepo);
    var leaveService = new LeaveService(leaveRepo, employeeRepo, new SimpleApprovalPolicy(), settings.Leave);
    var payrollService = new PayrollService(
        employeeRepo, new WorkSummaryProvider(attendanceRepo, leaveRepo),
        taxPolicies, bonusPolicies, insurancePolicies);
    var reportService = new ReportService(payrollService, departmentService, employeeService);
    var seeder = new DemoDataSeeder(employeeService, attendanceService, leaveService);

    // Tầng giao diện.
    var io = new ConsoleIO(new SystemConsole());
    var picker = new EmployeePicker(io, employeeService);
    var menus = new IMenu[]
    {
        new EmployeeMenu(io, employeeService, picker),
        new DepartmentMenu(io, departmentService, picker),
        new AttendanceMenu(io, attendanceService, picker),
        new LeaveMenu(io, leaveService, employeeService, picker),
        new PayrollMenu(io, payrollService, picker),
        new ReportMenu(io, reportService),
        new DataMenu(io, seeder)
    };

    new HrApplication(io, new RoleSelector(io, employeeService, picker), new MainMenu(io, menus),
        employeeService, seeder).Run();

    return 0;
}
catch (OperationCanceledException)
{
    // Hết dữ liệu nhập (Ctrl+D / Ctrl+Z): thoát êm.
    return 0;
}
catch (HrException ex)
{
    Console.Error.WriteLine($"Không thể khởi động chương trình: {ex.Message}");
    return 1;
}
