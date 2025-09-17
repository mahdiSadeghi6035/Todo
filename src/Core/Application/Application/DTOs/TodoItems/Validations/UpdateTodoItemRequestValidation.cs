using Application.Features.TodoItems.Commands;
using FluentValidation;

namespace Application.DTOs.TodoItems.Validations;

public class UpdateTodoItemRequestValidation : AbstractValidator<UpdateTodoItemRequest>
{
    public UpdateTodoItemRequestValidation()
    {
        RuleFor(t => t.Id).NotEmpty();
        RuleFor(t => t.Title).NotEmpty().MaximumLength(150);
        RuleFor(t => t.Description).NotEmpty().MaximumLength(350);
    }
}
