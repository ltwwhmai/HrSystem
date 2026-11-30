namespace HrSystem.Core.Common;

/// <summary>Địa chỉ: value object bất biến (record). Employee "có" Address (composition).</summary>
public sealed record Address(string Street, string City);
