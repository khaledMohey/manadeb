namespace WDMS.Application.Exceptions;

public class AppException : Exception
{
    public AppException(string message) : base(message) { }
}

public class NotFoundException : AppException
{
    public NotFoundException(string entity, int id)
        : base($"{entity} برقم {id} غير موجود") { }
}

public class ValidationException : AppException
{
    public ValidationException(string message) : base(message) { }
}

public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message) { }
}
