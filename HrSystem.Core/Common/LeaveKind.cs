namespace HrSystem.Core.Common;

/// <summary>Loại nghỉ phép, dùng khi gửi đơn để LeaveService tạo đúng lớp con của LeaveRequest.</summary>
public enum LeaveKind
{
    Annual,
    Sick,
    Unpaid
}
