namespace Application.Commons.Responses;

public class ResponsePattern
{
    public int StatusCode { get; set; }
    public bool IsSuccess { get; set; }
    public ResponsePatternError[] Errors { get; set; }
    public object? Data { get; set; }
    public ResponsePattern()
    {
        
    }
    private ResponsePattern(int statusCode, bool isSuccess, ResponsePatternError[] errors, object? data)
    {
        StatusCode = statusCode;
        IsSuccess = isSuccess;
        Errors = errors;
        Data = data;
    }

    private ResponsePattern(int statusCode, bool isSuccess, ResponsePatternError[] errors)
    {
        StatusCode = statusCode;
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public static ResponsePattern Success() => new ResponsePattern(Responses.StatusCode.OK, true, Array.Empty<ResponsePatternError>());
    public static ResponsePattern Success(object data) => new ResponsePattern(Responses.StatusCode.OK, true, Array.Empty<ResponsePatternError>(), data);
    public static ResponsePattern Failed(int statusCode, params ResponsePatternError[] errors) => new ResponsePattern(statusCode, false, errors);
}
