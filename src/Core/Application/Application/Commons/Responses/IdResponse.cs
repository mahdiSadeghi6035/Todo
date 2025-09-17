namespace Application.Commons.Responses;

public record IdResponse<T> where T : struct
{
    public T Id { get; set; }
}
