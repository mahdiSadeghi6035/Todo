using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.Features.TodoItems.Commands;
using Domain.Test.Unit.Entities.TodoItems;
using FluentAssertions;
using Moq;

namespace Application.Test.Unit.Features.TodoItems.Commands;

public class UpdateTodoItemHandlerTest
{
    private readonly Mock<ITodoItemRepository> _todoItemRepository;
    private readonly UpdateTodoItemHandler _updateTodoItemHandler;
    private readonly TodoItemBuilder _todoItemBuilder;
    public UpdateTodoItemHandlerTest()
    {
        _todoItemRepository = new Mock<ITodoItemRepository>();
        _updateTodoItemHandler = new UpdateTodoItemHandler(_todoItemRepository.Object);
        _todoItemBuilder = new TodoItemBuilder();
    }
    [Fact]
    public async Task Should_RequiredValidationError()
    {
        //arrange
        UpdateTodoItemRequest request = new();

        //act
        var result = await _updateTodoItemHandler.Handle(request, new());

        //assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(nameof(request.Id), $"'{nameof(request.Id)}' must not be empty."),
            new ResponsePatternError(nameof(request.Title), $"'{nameof(request.Title)}' must not be empty."),
            new ResponsePatternError(nameof(request.Description), $"'{nameof(request.Description)}' must not be empty."),
        });
    }
    [Fact]
    public async Task Should_MaxLengthValidationError()
    {
        //arrange
        UpdateTodoItemRequest request = new()
        {
            Id = 1,
            Title = Faker.StringFaker.Alpha(160),
            Description = Faker.StringFaker.Alpha(360)
        };

        //act
        var result = await _updateTodoItemHandler.Handle(request, new());

        //assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(nameof(request.Title), $"The length of '{nameof(request.Title)}' must be 150 characters or fewer. You entered 160 characters."),
            new ResponsePatternError(nameof(request.Description), $"The length of '{nameof(request.Description)}' must be 350 characters or fewer. You entered 360 characters."),
        });
    }
    [Fact]
    public async Task Should_NotFoundRecordError()
    {
        //arrange
        UpdateTodoItemRequest request = new()
        {
            Id = 1,
            Title = Faker.StringFaker.Alpha(100),
            Description = Faker.StringFaker.Alpha(300)
        };

        //act
        var result = await _updateTodoItemHandler.Handle(request, new());

        //assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Record not found.")
        });
    }
    [Fact]
    public async Task Should_SuccessUpdateTodoItem()
    {
        //arrange

        UpdateTodoItemRequest request = new()
        {
            Id = 1,
            Title = Faker.StringFaker.Alpha(100),
            Description = Faker.StringFaker.Alpha(300)
        };
        var newTodoItem = _todoItemBuilder.SetId(request.Id).Build();
        _todoItemRepository.Setup(t => t.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(newTodoItem);

        //act
        var result = await _updateTodoItemHandler.Handle(request, new());

        //assert
        _todoItemRepository.Verify(t => t.GetByIdAsync(It.Is<int>(t => t == request.Id)));
        _todoItemRepository.Verify(t => t.SaveChangesAsync());

        newTodoItem.Title.Should().Be(request.Title); 
        newTodoItem.Description.Should().Be(request.Description);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(StatusCode.OK);
    }
}
