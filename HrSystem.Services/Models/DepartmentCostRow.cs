using HrSystem.Core.Common;

namespace HrSystem.Services.Models;

/// <summary>Một dòng báo cáo: chi phí lương thực nhận của một phòng ban trong một kỳ.</summary>
public sealed record DepartmentCostRow(string Department, int Headcount, Money TotalNet);
