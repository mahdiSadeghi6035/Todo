namespace Application.Commons.Responses;

public record PaginationResponse<T>
{
    public List<T>? Data { get; set; }
    public int TotalPage { get; set; }
}
