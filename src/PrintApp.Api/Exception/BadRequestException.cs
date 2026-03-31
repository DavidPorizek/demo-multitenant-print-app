namespace PrintApp.Api.Exception;

public sealed class BadRequestException(string message) : System.Exception(message);
