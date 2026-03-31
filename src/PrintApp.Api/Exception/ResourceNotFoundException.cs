namespace PrintApp.Api.Exception;

public sealed class ResourceNotFoundException(string message) : System.Exception(message);
