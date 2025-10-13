namespace TaskManager.Application.Exceptions;


public class NotFoundException : BusinessException
{
    public NotFoundException(string entityName, object id)
        : base($"{entityName} with id {id} was not found", "NOT_FOUND", 404) { }
}
