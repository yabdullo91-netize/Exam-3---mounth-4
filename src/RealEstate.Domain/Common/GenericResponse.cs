namespace RealEstate.Domain.Common;

public class GenericResponse<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }
    public int StatusCode { get; set; }

    public static GenericResponse<T> Success(T data, int statusCode = 200, string message = "Успешно")
    {
        return new GenericResponse<T>
        {
            IsSuccess = true,
            Data = data,
            Message = message,
            StatusCode = statusCode,
            Errors = new List<string>()
        };
    }

    public static GenericResponse<T> Failure(string error, int statusCode = 400)
    {
        return new GenericResponse<T>
        {
            IsSuccess = false,
            Data = default,
            Message = "Произошла ошибка",
            Errors = new List<string> { error },
            StatusCode = statusCode
        };
    }

    public static GenericResponse<T> Failure(List<string> errors, int statusCode = 400)
    {
        return new GenericResponse<T>
        {
            IsSuccess = false,
            Data = default,
            Message = "Произошло несколько ошибок",
            Errors = errors,
            StatusCode = statusCode
        };
    }

    public static GenericResponse<T> NotFound(string message = "Не найдено")
    {
        return new GenericResponse<T>
        {
            IsSuccess = false,
            Data = default,
            Message = message,
            StatusCode = 404,
            Errors = new List<string> { message }
        };
    }
}
