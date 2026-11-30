namespace HrSystem.Core.Exceptions;

/// <summary>Lớp cha chung cho mọi lỗi nghiệp vụ. Tầng giao diện chỉ cần catch HrException.</summary>
public class HrException : Exception
{
    public HrException(string message) : base(message) { }
    public HrException(string message, Exception inner) : base(message, inner) { }
}
