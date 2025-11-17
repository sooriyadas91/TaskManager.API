namespace TaskManager.Application.Common.Exceptions;
public sealed class ForbiddenAccessException : Exception
{
    public string Code { get; }

    public ForbiddenAccessException(string message, string code = "403")
        : base(message)
    {
        Code = code;
    }
}