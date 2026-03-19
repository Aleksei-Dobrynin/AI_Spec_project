namespace ArchiCRM.Domain.Exceptions;

public class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "Нет прав доступа")
        : base(message, "FORBIDDEN")
    {
    }
}
