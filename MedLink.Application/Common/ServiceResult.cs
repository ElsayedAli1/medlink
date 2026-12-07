namespace MedLink.Application.Common;

public class ServiceResult<T>
{
    public bool Succeeded { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }
    public ServiceError ErrorType { get; private set; }

    public static ServiceResult<T> Success(T data)
        => new() { Succeeded = true, Data = data };

    public static ServiceResult<T> Fail(string error, ServiceError type = ServiceError.BadRequest)
        => new() { Succeeded = false, Error = error, ErrorType = type };
}

public enum ServiceError
{
    BadRequest = 1,
    Forbidden = 2,
    NotFound = 3,
    Conflict = 4,
    TooManyRequests = 5
}