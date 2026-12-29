using System.Text.Json.Serialization;

namespace Shared;

public class ResponseDTO<T>
{
    public T? Data { get; set; }
    public string? Message { get; set; }
    [JsonIgnore]
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    // ResponseDTO<List<Product>>.Success(products, "Başarılı", 200);
    public static ResponseDTO<T> Success(T data, string? message = null, int statusCode = 200)
    {
        return new ResponseDTO<T>
        {
            Data = data,
            Message = message,
            StatusCode = statusCode,
            IsSuccess = true
        };
    }

    public static ResponseDTO<T> Fail(string? message = null, int statusCode = 400)
    {
        return new ResponseDTO<T>
        {
            Data = default,
            Message = message,
            StatusCode = statusCode,
            IsSuccess = false
        };
    }
}
