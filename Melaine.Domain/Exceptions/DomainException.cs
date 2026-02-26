namespace Melaine.Domain.Exceptions;

public class DomainException : Exception
{
    public string Code { get; }
    public IEnumerable<string>? Details { get; }

    public DomainException(string message, string code = "VALIDATION_ERROR")
        : base(message)
    {
        Code = code;
    }

    public DomainException(string message, IEnumerable<string> details, string code = "VALIDATION_ERROR")
        : base(message)
    {
        Code = code;
        Details = details;
    }
}