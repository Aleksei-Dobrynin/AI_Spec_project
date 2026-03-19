namespace ArchiCRM.Domain.Exceptions;

public class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityName, object id)
        : base($"{entityName} с ID={id} не найден", "NOT_FOUND")
    {
    }
}
