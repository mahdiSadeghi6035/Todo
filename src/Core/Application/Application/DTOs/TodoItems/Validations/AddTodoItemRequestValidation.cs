using Application.Features.TodoItems.Commands;
using FluentValidation;

namespace Application.DTOs.TodoItems.Validations;

public class AddTodoItemRequestValidation : AbstractValidator<AddTodoItemRequest>
{
    public AddTodoItemRequestValidation()
    {
        RuleFor(t => t.Title).NotEmpty().MaximumLength(150);
        RuleFor(t => t.Description).NotEmpty().MaximumLength(350);
    }
}
