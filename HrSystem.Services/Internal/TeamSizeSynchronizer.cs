using HrSystem.Core.Abstractions;
using HrSystem.Core.Models;

namespace HrSystem.Services.Internal;

/// <summary>
/// Quy tắc nghiệp vụ: TeamSize của Manager = số người khác cùng phòng ban.
/// Được gọi mỗi khi thêm/xóa/chuyển nhân viên để phụ cấp quản lý luôn đúng.
/// </summary>
internal static class TeamSizeSynchronizer
{
    public static void Sync(IRepository<Employee> employees)
    {
        foreach (var group in employees.GetAll().GroupBy(e => e.DepartmentName))
        {
            var teamSize = group.Count() - 1;
            foreach (var manager in group.OfType<Manager>())
            {
                if (manager.TeamSize == teamSize) continue;
                manager.TeamSize = teamSize;
                employees.Update(manager);
            }
        }
    }
}
