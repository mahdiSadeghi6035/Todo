using FluentValidation.Results;

namespace Application.Commons.Responses;

public static class ExtensionFluentValidation
{
    public static ResponsePattern ToResult(this ValidationResult validationResult)
    {
        return validationResult.IsValid ?
            ResponsePattern.Success() :
            ResponsePattern.Failed(StatusCode.UnprocessableEntity, validationResult.Errors.Select(v => new ResponsePatternError(v.PropertyName, v.ErrorMessage)).ToArray());
    }
}
