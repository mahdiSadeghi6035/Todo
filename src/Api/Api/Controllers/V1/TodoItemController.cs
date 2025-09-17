using Application.Commons.Api;
using Application.Commons.Responses;
using Application.Features.TodoItems.Commands;
using Application.Features.TodoItems.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace Api.Controllers.V1;

[ApiVersion("1")]
[Route("api/v{version:apiVersion}/todo-item")]
[ApiController]
public class TodoItemController : ControllerBase
{
    private readonly IMediator _mediator;

    public TodoItemController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] AddTodoItemRequest request)
    {
        var result = await _mediator.Send(request);
        return result.ToResult();
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetailsAsync(int id)
    {
        var result = await _mediator.Send(new GetDetailsTodoItemRequest() { Id = id });
        return result.ToResult();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveAsync(int id)
    {
        var result = await _mediator.Send(new RemoveTodoItemRequest() { Id = id });
        return result.ToResult();
    }
    [HttpPut("done")]
    public async Task<IActionResult> DoneAsync([FromBody] DoneStatusTodoItemRequest request)
    {
        var result = await _mediator.Send(request);
        return result.ToResult();
    }
    [HttpGet]
    public async Task<IActionResult> GetListAsync([FromQuery] GetListTodoItemsRequest request)
    {
        return Ok(await _mediator.Send(request));
    }
    [HttpPut]
    public async Task<IActionResult> UpdateAsync([FromBody] UpdateTodoItemRequest request)
    {
        var result = await _mediator.Send(request);
        return result.ToResult();
    }
}
