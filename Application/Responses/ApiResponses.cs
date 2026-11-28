using System.Net;

namespace Application.Responses;

public class ApiResponses<T>
{
    public HttpStatusCode StatusCode { get; set; }
    public string Message { get; set; } = null!;
    public T? Data { get; set; }

    public ApiResponses(HttpStatusCode code, string message, T? data)
    {
        StatusCode = code;
        Message = message;
        Data = data;
    }
}
