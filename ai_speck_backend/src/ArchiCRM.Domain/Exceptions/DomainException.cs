namespace ArchiCRM.Domain.Exceptions;

public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message, string code = "BUSINESS_ERROR")
        : base(message)
    {
        Code = code;
    }
}
