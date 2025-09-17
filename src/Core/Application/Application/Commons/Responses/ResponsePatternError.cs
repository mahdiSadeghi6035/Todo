namespace Application.Commons.Responses;

public record ResponsePatternError(
     string PropertyName,
     string Message);