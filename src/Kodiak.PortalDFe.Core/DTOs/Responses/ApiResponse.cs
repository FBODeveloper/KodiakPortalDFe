namespace Kodiak.PortalDFe.Core.DTOs.Responses;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();

    public static ApiResponse<T> Ok(T data) => new()
    {
        Success = true,
        Data = data
    };

    public static ApiResponse<T> Fail(string error) => new()
    {
        Success = false,
        Errors = { error }
    };

    public static ApiResponse<T> Fail(List<string> errors) => new()
    {
        Success = false,
        Errors = errors
    };
}

public class ApiResponse
{
    public bool Success { get; set; }
    public List<string> Errors { get; set; } = new();

    public static ApiResponse Ok() => new()
    {
        Success = true
    };

    public static ApiResponse Fail(string error) => new()
    {
        Success = false,
        Errors = { error }
    };

    public static ApiResponse Fail(List<string> errors) => new()
    {
        Success = false,
        Errors = errors
    };
}
