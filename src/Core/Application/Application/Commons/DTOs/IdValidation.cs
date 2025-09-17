using FluentValidation;

namespace Application.Commons.DTOs;

public class IdValidation : AbstractValidator<int>
{
    public IdValidation()
    {
        RuleFor(t => t).NotEmpty().OverridePropertyName("Id");
    }
}
