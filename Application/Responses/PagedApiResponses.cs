using System.Net;

namespace Application.Responses;

public class PagedApiResponses<T> : ApiResponses<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }

    public PagedApiResponses(HttpStatusCode code, string message, T? data, int totalRecords, int pageNumber, int pageSize)
        : base(code, message, data)
    {
        TotalRecords = totalRecords;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }
}
