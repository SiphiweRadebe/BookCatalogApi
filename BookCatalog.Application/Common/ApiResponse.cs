namespace BookCatalog.Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public ApiResponse(bool success, string message, T? data)
    {
        Success = success;
        Message = message;
        Data = data;
    }

    public static ApiResponse<T> SuccessResponse(T data, string message = "Request successful") =>
        new(true, message, data);

    public static ApiResponse<T> FailureResponse(string message) =>
        new(false, message, default);
}
