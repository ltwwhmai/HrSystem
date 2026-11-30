# HrSystem - Hệ thống quản lý nhân sự và tiền lương

Bài tập lớn môn Lập trình hướng đối tượng. Ngôn ngữ: **C# / .NET 10**, giao diện **console**.

> **Trạng thái: đã xong phân tích và thiết kế, chưa cài đặt.** Tài liệu này là bản thiết kế làm căn cứ để viết code.
> Mọi tên lớp, interface và quy tắc dưới đây là **dự kiến**, sẽ được cập nhật nếu thiết kế thay đổi khi cài đặt.

---

## 1. Bài toán

Một công ty vừa và nhỏ cần quản lý hồ sơ nhân viên, chấm công, nghỉ phép và tính lương hằng tháng. Việc này hiện làm
thủ công bằng bảng tính nên dễ sai công thức thuế, bảo hiểm và khoản trừ lương nghỉ không phép.

**Phạm vi:** một công ty, nhiều phòng ban, 4 loại nhân viên, tính lương theo kỳ tháng.
**Ngoài phạm vi:** đăng nhập có mật khẩu (chỉ chọn vai trò khi mở chương trình), giao diện đồ họa, cơ sở dữ liệu quan hệ.

## 2. Tác nhân (Actor)

| Actor | Vai trò | Quyền chính |
|---|---|---|
| HR Admin | Bộ phận nhân sự | Toàn bộ chức năng; gửi đơn thay nhân viên; duyệt mọi đơn |
| Manager | Quản lý phòng | Gửi đơn của mình; duyệt đơn người cùng phòng (không tự duyệt); xem phiếu lương của mình; xem báo cáo |
| Nhân viên | Người lao động | Gửi đơn nghỉ; xem đơn và phiếu lương của mình |

## 3. Use Case

| UC | Tên | Actor |
|---|---|---|
| UC1 | Quản lý nhân viên (thêm, sửa, xóa, tìm, xem) | HR Admin |
| UC2 | Quản lý phòng ban và điều chuyển nhân viên | HR Admin |
| UC3 | Chấm công | HR Admin |
| UC4 | Gửi đơn nghỉ phép | HR Admin, Manager, Nhân viên |
| UC5 | Duyệt hoặc từ chối đơn nghỉ phép | HR Admin, Manager |
| UC6 | Tính lương và xem phiếu lương | HR Admin (mọi người), Manager và Nhân viên (của mình) |
| UC7 | Báo cáo thống kê | HR Admin, Manager |

## 4. Thực thể (Entity)

| Thực thể | Ý nghĩa | Thuộc tính chính |
|---|---|---|
| `Employee` (abstract) | Người lao động | Id, FullName, Email, BaseSalary, Contract, Address, DepartmentName |
| `FullTimeEmployee` | Nhân viên chính thức | Allowance; BaseSalary = lương tháng |
| `PartTimeEmployee` | Nhân viên bán thời gian | BaseSalary = lương theo giờ |
| `Intern` | Thực tập sinh | BaseSalary = trợ cấp tháng |
| `Manager` | Quản lý | TeamSize (tự đồng bộ theo phòng ban) |
| `Contract` (abstract) | Hợp đồng lao động | StartDate |
| `IndefiniteContract`, `FixedTermContract` | Không thời hạn / có thời hạn | EndDate (loại có thời hạn) |
| `LeaveRequest` (abstract) | Đơn nghỉ phép | Id, EmployeeId, From, To, Reason, Status, IsPaid |
| `AnnualLeave`, `SickLeave`, `UnpaidLeave` | Ba loại phép | IsPaid khác nhau |
| `AttendanceRecord` | Một ngày công | EmployeeId, Date, HoursWorked |
| `Department` | Phòng ban (dựng từ dữ liệu, không lưu file) | Name, danh sách nhân viên |
| `Payslip` | Phiếu lương (kết quả tính, không lưu) | Gross, Bonus, Insurance, Tax, Net |

**Value object:** `Money`, `PayPeriod`, `Address`, `WorkSummary`.
**Enum (Core):** `EmployeeType`, `ContractType`, `LeaveKind`, `LeaveStatus`.
`UserRole` chỉ thuộc tầng giao diện (ConsoleApp) vì vai trò đăng nhập là khái niệm của giao diện, không phải của miền nghiệp vụ.

**Quan hệ:**
- Employee *có một* Contract và Address (hợp thành).
- Department *gồm nhiều* Employee (kết tập): lớp `Department` giữ `List<Employee>`, được dựng lại lúc chạy bằng cách
  gom nhân viên theo `Employee.DepartmentName`. Dữ liệu lưu trữ chỉ có `DepartmentName` (khóa liên kết dạng chuỗi),
  còn quan hệ kết tập chỉ tồn tại ở bộ nhớ khi chương trình chạy.
- LeaveRequest và AttendanceRecord tham chiếu Employee qua `EmployeeId` (liên kết, không phải kết tập).

## 5. Quy tắc nghiệp vụ

| # | Quy tắc | Dự kiến cài ở |
|---|---|---|
| R1 | Email đúng định dạng, chuẩn hóa chữ thường | `Employee.Email` |
| R2 | Lương cơ sở không âm | `Employee.BaseSalary` |
| R3 | Giờ làm trong ngày từ 0 đến 24 | `AttendanceRecord` |
| R4 | Ngày kết thúc nghỉ ≥ ngày bắt đầu; chỉ đơn đang chờ mới được duyệt/từ chối | `LeaveRequest` |
| R5 | Nghỉ không lương bị trừ `lương / 22` mỗi ngày làm việc | `FullTimeEmployee` |
| R6 | Email không được trùng | `EmployeeService` |
| R7 | Thuế lũy tiến: (thu nhập − 11 triệu giảm trừ) tính theo 7 bậc, 5% đến 35% | `ProgressiveTaxPolicy` |
| R8 | Chỉ tính lương khi hợp đồng có hiệu lực trong kỳ | `PayrollService` |
| R9 | Chỉ chấm công vào ngày hợp đồng còn hiệu lực | `AttendanceService` |
| R10 | Mỗi nhân viên chỉ chấm công một lần mỗi ngày | `AttendanceService` |
| R11 | Đơn nghỉ không trùng ngày với đơn khác chưa bị từ chối; phải có lý do | `LeaveService` |
| R12 | Phép năm không vượt quỹ 12 ngày làm việc mỗi năm (cấu hình được) | `LeaveService` |
| R13 | HR Admin duyệt mọi đơn; Manager chỉ duyệt đơn cùng phòng và không tự duyệt đơn của mình | `SimpleApprovalPolicy` |
| R14 | TeamSize của Manager = số người khác cùng phòng, tự cập nhật khi thêm/xóa/chuyển | `TeamSizeSynchronizer` |

**Công thức lương:**

```
Gross     = employee.CalculateGrossSalary(work)      (đa hình theo loại nhân viên)
Bonus     = bonusPolicy.CalculateBonus(Gross)
Insurance = insurancePolicy.CalculateInsurance(Gross)
Tax       = taxPolicy.CalculateTax(Gross + Bonus - Insurance)
Net       = Gross + Bonus - Insurance - Tax
```

| Loại nhân viên | Lương gộp |
|---|---|
| Chính thức | `BaseSalary + Allowance - BaseSalary × (ngày nghỉ không lương / 22)` |
| Bán thời gian | `BaseSalary (theo giờ) × tổng giờ làm trong kỳ` |
| Thực tập sinh | `BaseSalary` cố định |
| Quản lý | Lương chính thức `+ 500.000 × TeamSize` |

| Chính sách | Áp dụng cho |
|---|---|
| Thuế lũy tiến | Chính thức, Quản lý |
| Thuế đồng giá 10% | Bán thời gian, Thực tập sinh |
| Thưởng hiệu suất 10% gross | Quản lý |
| Bảo hiểm 10,5% gross | Chính thức, Quản lý |

## 6. Kiến trúc phân tầng (dự kiến)

```mermaid
flowchart LR
    UI["ConsoleApp<br/>(giao diện, nhập/xuất)"] --> SV["Services<br/>(nghiệp vụ)"]
    SV --> CORE["Core<br/>(model, interface, exception)"]
    UI --> INF["Infrastructure<br/>(lưu JSON, đọc cấu hình)"]
    INF --> CORE
```

| Project | Trách nhiệm |
|---|---|
| `HrSystem.Core` | Model, interface, exception, cấu hình. Không phụ thuộc project nào |
| `HrSystem.Services` | Nghiệp vụ, factory, các chính sách. Chỉ biết interface trong Core |
| `HrSystem.Infrastructure` | Lưu trữ JSON, đọc `appsettings.json` |
| `HrSystem.ConsoleApp` | Menu, nhập/xuất. Là nơi duy nhất tạo các lớp cụ thể (composition root) |
| `HrSystem.Tests` | Kiểm thử xUnit |

`Services` không biết `Infrastructure`: các lớp phụ thuộc nhau qua interface (Dependency Inversion).

## 7. Danh sách lớp dự kiến

**Core**
- Models: `Employee`, `FullTimeEmployee`, `PartTimeEmployee`, `Intern`, `Manager`, `Contract`, `IndefiniteContract`, `FixedTermContract`, `LeaveRequest`, `AnnualLeave`, `SickLeave`, `UnpaidLeave`, `AttendanceRecord`, `Department`, `Payslip`
- Common: `Money`, `PayPeriod`, `Address`, `WorkSummary`, `EmployeeType`, `ContractType`, `LeaveKind`, `LeaveStatus`
- Interface: `IEntity`, `IRepository<T>`, `IOrgUnit`, `ITaxPolicy`, `IBonusPolicy`, `IInsurancePolicy`, `ILeaveApprovalPolicy`, `IWorkSummaryProvider`
- Cấu hình: `AppSettings`, `StorageSettings`, `PayrollSettings`, `TaxBracket`, `LeaveSettings`
- Exception: `HrException` và các lớp con (`EntityNotFoundException`, `EmployeeNotFoundException`, `DuplicateEmployeeException`, `InvalidEmployeeDataException`, `InvalidLeaveException`, `PayrollCalculationException`, `AttendanceException`)

**Services**
- Service: `EmployeeService`, `DepartmentService`, `AttendanceService`, `LeaveService`, `PayrollService`, `ReportService`, `WorkSummaryProvider`
- Factory: `EmployeeFactory`
- Policy: `ProgressiveTaxPolicy`, `FlatTaxPolicy`, `PerformanceBonusPolicy`, `NoBonusPolicy`, `StandardInsurancePolicy`, `NoInsurancePolicy`, `SimpleApprovalPolicy`
- Khác: `NewEmployeeData`, `DepartmentCostRow`, `RoleCountRow`, `TeamSizeSynchronizer`; mỗi service có một interface tương ứng

**Infrastructure:** `JsonRepository<T>`, `AppSettingsLoader`, `DataPathResolver`

**ConsoleApp:** `ConsoleIO`, `DisplayFormat`, `EmployeePicker`, `UserRole`, `UserSession`, `RoleSelector`, `IMenu`, `MainMenu`, `EmployeeMenu`, `DepartmentMenu`, `AttendanceMenu`, `LeaveMenu`, `PayrollMenu`, `ReportMenu`, `HrApplication`

## 8. Quan hệ giữa các lớp

| Loại | Ví dụ |
|---|---|
| Kế thừa | `Manager → FullTimeEmployee → Employee`; `AnnualLeave/SickLeave/UnpaidLeave → LeaveRequest`; `IndefiniteContract/FixedTermContract → Contract`; `EmployeeNotFoundException → EntityNotFoundException → HrException` |
| Thực thi interface | `JsonRepository<T> : IRepository<T>`; `ProgressiveTaxPolicy : ITaxPolicy`; `Department : IOrgUnit` |
| Hợp thành | `Employee` ◆→ `Contract`, `Address` |
| Kết tập | `Department` ◇→ `Employee` (qua `List<Employee>` dựng lúc chạy, xem mục 4); `PayrollService` ◇→ các policy |
| Phụ thuộc | Service → `IRepository<T>`; `PayrollService` → `IWorkSummaryProvider`; `LeaveService` → `ILeaveApprovalPolicy` |

## 9. Design Pattern

| Pattern | Vai trò | Lý do chọn |
|---|---|---|
| **Strategy** | `ITaxPolicy`, `IBonusPolicy`, `IInsurancePolicy` và các cài đặt; `PayrollService` là Context | Luật thuế, bảo hiểm, thưởng hay đổi: thêm chính sách chỉ cần thêm một lớp, không sửa `PayrollService` |
| **Factory** | `EmployeeFactory` tạo đúng lớp con của `Employee` | Gom logic chọn lớp con vào một chỗ; thêm loại nhân viên không ảnh hưởng nơi khác |
| **Repository** | `IRepository<T>`, `JsonRepository<T>` | Đổi nơi lưu (JSON, SQLite, bộ nhớ khi test) mà không sửa Service |
| Điểm neo mở rộng | `IOrgUnit` (Composite), `ILeaveApprovalPolicy` (Chain of Responsibility) | Chừa sẵn chỗ gắn thêm tính năng sau |

## 10. Cách thể hiện các nguyên lý OOP (dự kiến)

| Nguyên lý | Thể hiện |
|---|---|
| Đóng gói | Thuộc tính private, setter kiểm tra dữ liệu (`Email`, `BaseSalary`); `Id` chỉ gán một lần; `Status` chỉ đổi qua `Approve()/Reject()` |
| Kế thừa | Cây `Employee` 3 cấp, `LeaveRequest`, `Contract` |
| Đa hình | `CalculateGrossSalary()`, `IsPaid`, `IsActiveOn()` được override ở từng lớp con |
| Trừu tượng | Abstract class `Employee`, `Contract`, `LeaveRequest`; các interface Strategy và Repository |
| Composition | `Employee` có `Contract`, `Address`; `PayrollService` có các policy |

## 11. Lộ trình thực hiện

- [x] Phân tích bài toán, actor, use case, entity, quy tắc nghiệp vụ
- [x] Thiết kế kiến trúc và danh sách lớp
- [ ] Cài đặt tầng Core
- [ ] Cài đặt tầng Infrastructure (JSON, cấu hình)
- [ ] Cài đặt tầng Services
- [ ] Cài đặt giao diện console
- [ ] Viết kiểm thử (tối thiểu 10 test case) và dữ liệu mẫu
- [ ] Vẽ sơ đồ lớp, sơ đồ tuần tự
- [ ] Đóng gói thành file chạy, viết hướng dẫn cài đặt và chạy
- [ ] Hoàn thiện báo cáo và slide
