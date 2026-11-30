namespace Rango.Business.DTOs;

public record ResponseData<T>(string message, T? data, bool isValid) where T : class
{ }
