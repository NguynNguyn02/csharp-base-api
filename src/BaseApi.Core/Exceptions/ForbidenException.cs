namespace BaseApi.Core.Exceptions;

public class ForbidenException : Exception
{
    public ForbidenException(string? message) : base(message)
    {
    }
}
