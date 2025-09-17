namespace Application.Commons.Responses;

public static class StatusCode
{
    public const int OK = 200;
    public const int BadRequest = 400;
    public const int NotFound = 404;
    public const int UnprocessableEntity = 422;
    public const int UnAuthorized = 401;
    public const int Forbidden = 403;
    public const int InternalServerError = 500;
}
