namespace Rango.Business.DTOs;

public record ResponseData<T>(string message, T? data, bool isValid) where T : class
{
    public static ResponseData<T> Success(string message, T? data) => new ResponseData<T>(message, data, true);
    public static ResponseData<T> Fail(string message) => new ResponseData<T>(message, null, false);
}
