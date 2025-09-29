namespace Fiap.Admin.Application.Errors;

public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
    
    public ValidationException(string field, string message) : base($"{field}: {message}") { }
}