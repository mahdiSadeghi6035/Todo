using Application.Commons.Responses;
using Application.DTOs.TodoItems;
using Application.Features.TodoItems.Commands;
using Azure.Core;
using Domain.Entities.TodoItems;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Json;

namespace Api.Test.Integration.Api;

public class TodoItemTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _webApplicationFactory;
    private readonly HttpClient _client;
    private string _url = "/api/v1/todo-item/";
    public TodoItemTest(WebApplicationFactory<Program> webApplicationFactory)
    {
        _webApplicationFactory = webApplicationFactory;
        _client = _webApplicationFactory.CreateClient();
    }

    private async Task<int> AddAsync()
    {
        AddTodoItemRequest request = new()
        {
            Title = Faker.StringFaker.Alpha(140),
            Description = Faker.StringFaker.Alpha(300)
        };

        var apiResult = await _client.PostAsJsonAsync(_url, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();
        var idResponse = JsonConvert.DeserializeObject<IdResponse<int>>(result.Data.ToString());

        return idResponse.Id;
    }
    private async Task<DetailsTodoItemDto?> GetDetailsAsync(int id)
    {
        string path = _url + $"{id}";

        var apiResult = await _client.GetAsync(path);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();
        if (!result.IsSuccess)
            return null;

        var data = JsonConvert.DeserializeObject<DetailsTodoItemDto>(result.Data.ToString());
        return data;
    }

    #region Add
    [Fact]
    public async Task Should_Add_RequiredValidationError()
    {
        //arrange
        AddTodoItemRequest request = new();

        //act
        var apiResult = await _client.PostAsJsonAsync(_url, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
    }


    [Fact]
    public async Task Should_Add_SuccessAddNewTodoItem()
    {
        //arrange
        AddTodoItemRequest request = new()
        {
            Title = Faker.StringFaker.Alpha(140),
            Description = Faker.StringFaker.Alpha(300)
        };

        //act
        var apiResult = await _client.PostAsJsonAsync(_url, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();
        var idResponse = JsonConvert.DeserializeObject<IdResponse<int>>(result.Data.ToString());

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.OK);
        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(StatusCode.OK);
        idResponse.Id.Should().BeGreaterThan(0);
    }
    #endregion

    #region Details
    [Fact]
    public async Task Should_GetDetails_NotFoundError()
    {
        //arrange
        string path = _url + "0";

        //act
        var apiResult = await _client.GetAsync(path);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.NotFound);
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Record not found.")
        });
    }
    [Fact]
    public async Task Should_GetDetails()
    {
        //arrange
        var newTodoItemId = await AddAsync();

        string path = _url + $"{newTodoItemId}";

        //act
        var apiResult = await _client.GetAsync(path);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();
        var data = JsonConvert.DeserializeObject<DetailsTodoItemDto>(result.Data.ToString());

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.OK);
        data.Id.Should().Be(newTodoItemId);
        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(StatusCode.OK);
    }

    #endregion

    #region Remove
    [Fact]
    public async Task Should_Remove_RequiredValidationError()
    {
        //arrange
        string path = _url + "0";

        //act
        var apiResult = await _client.DeleteAsync(path);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError("Id", $"'Id' must not be empty."),
        });
    }

    [Fact]
    public async Task Should_Remove_NotFoundError()
    {
        //arrange
        string path = _url + $"{int.MaxValue}";

        //act
        var apiResult = await _client.DeleteAsync(path);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.NotFound);
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Record not found.")
        });
    }
    [Fact]
    public async Task Should_Remove_Success()
    {
        //arrange
        var newTodoItemId = await AddAsync();

        string path = _url + $"{newTodoItemId}";

        //act
        var apiResult = await _client.DeleteAsync(path);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();
        var getTodoItem = await GetDetailsAsync(newTodoItemId);

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.OK);
        result.StatusCode.Should().Be(StatusCode.OK);
        result.IsSuccess.Should().BeTrue();
        getTodoItem.Should().BeNull();
    }
    #endregion

    #region Done
    [Fact]
    public async Task Should_Done_RequiredValidationError()
    {
        //arrange
        string path = _url + "done";
        DoneStatusTodoItemRequest request = new()
        {
            Id = 0
        };
        //act
        var apiResult = await _client.PutAsJsonAsync(path, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError("Id", $"'Id' must not be empty."),
        });
    }

    [Fact]
    public async Task Should_Done_NotFoundError()
    {
        //arrange
        string path = _url + "done";
        DoneStatusTodoItemRequest request = new()
        {
            Id = int.MaxValue
        };
        //act
        var apiResult = await _client.PutAsJsonAsync(path, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.NotFound);
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Record not found.")
        });
    }
    [Fact]
    public async Task Should_Done_Success()
    {
        //arrange
        var newTodoItemId = await AddAsync();

        string path = _url + "done";
        DoneStatusTodoItemRequest request = new()
        {
            Id = newTodoItemId
        };

        //act
        var apiResult = await _client.PutAsJsonAsync(path, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();
        var getTodoItem = await GetDetailsAsync(newTodoItemId);

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.OK);
        result.StatusCode.Should().Be(StatusCode.OK);
        result.IsSuccess.Should().BeTrue();
        getTodoItem.Status.Should().Be((int)TodoItemStatus.Done);
    }
    #endregion

    #region List
    [Fact]
    public async Task Should_GetListTodoItems()
    {
        //arrange
        int page = 1;
        int pageSize = 10;

        string path = _url + $"?page={page}&pageSize={pageSize}";

        //act
        var apiResult = await _client.GetAsync(path);
        var result = await apiResult.Content.ReadFromJsonAsync<PaginationResponse<ListTodoItemsDto>>();

        //assert
        result.Data.Should().HaveCountLessThanOrEqualTo(pageSize);
    }
    #endregion

    #region Update
    [Fact]
    public async Task Should_Update_RequiredValidationError()
    {
        //arrange
        UpdateTodoItemRequest request = new();

        //act
        var apiResult = await _client.PutAsJsonAsync(_url, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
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
    public async Task Should_Update_NotFoundError()
    {
        //arrange
        UpdateTodoItemRequest request = new()
        {
            Id = int.MaxValue,
            Title = Faker.StringFaker.Alpha(100),
            Description = Faker.StringFaker.Alpha(200)
        };

        //act
        var apiResult = await _client.PutAsJsonAsync(_url, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.NotFound);
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Record not found.")
        });
    }
    [Fact]
    public async Task Should_Update_Success()
    {
        //arrange
        var newTodoItemId = await AddAsync();
        UpdateTodoItemRequest request = new()
        {
            Id = newTodoItemId,
            Title = Faker.StringFaker.Alpha(100),
            Description = Faker.StringFaker.Alpha(200)
        };

        //act
        var apiResult = await _client.PutAsJsonAsync(_url, request);
        var result = await apiResult.Content.ReadFromJsonAsync<ResponsePattern>();

        //assert
        apiResult.StatusCode.Should().Be(HttpStatusCode.OK);
        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(StatusCode.OK);

    }
    #endregion
}

