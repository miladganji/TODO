using Xunit;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using TODO.API.Controllers;
using TOTO.Application.Command.TODO;
using TOTO.Application.Query.ToDo;
using TOTO.Domain.Entities;
using MediatR;
using TOTO.Application.Dto;
using FluentAssertions;

public class TODOControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly TODOController _controller;

    public TODOControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new TODOController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetToDo_ShouldReturnListOfToDo()
    {
        // Arrange
        var fakeList = new List<ToDo>
        {
            new ToDo { ID = 1, Title = "Test", Description = "Desc", Status = ToDoStatus.Active }
        };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllToDoQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(fakeList);

        // Act
        var result = await _controller.GetToDo();

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();

        var apiResult = okResult.Value as ApiResult<List<ToDo>>;
        apiResult.Should().NotBeNull();
        apiResult.Data.Should().HaveCount(1);
        apiResult.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Insert_ShouldReturnOk_WhenModelStateIsValid()
    {
        // Arrange
        var command = new CreateToDoCommand
        {
            Title = "New",
            Description = "Some",
            Status = ToDoStatus.Active
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Insert(command);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();

        var apiResult = okResult.Value as ApiResult<User>;
        apiResult.Should().NotBeNull();
        apiResult.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Insert_ShouldReturnBadRequest_WhenModelStateInvalid()
    {
        // Arrange
        var command = new CreateToDoCommand(); // خالی
        _controller.ModelState.AddModelError("Title", "Required");

        // Act
        var result = await _controller.Insert(command);

        // Assert
        var badResult = result as BadRequestObjectResult;
        badResult.Should().NotBeNull();

        var apiResult = badResult.Value as ApiResult<object>;
        apiResult.Should().NotBeNull();
        apiResult.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task Update_ShouldReturnOk_WhenValid()
    {
        var command = new UpdateToDoCommand
        {
            ID = 1,
            Title = "Updated",
            Description = "Updated Desc",
            Status = ToDoStatus.Done
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Update(command);

        var ok = result as OkObjectResult;
        ok.Should().NotBeNull();
        (ok.Value as ApiResult<User>).IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Delete_ShouldReturnOk_WhenValid()
    {
        var command = new DeletToDoCommand { Id = 1 };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Delete(command);

        var ok = result as OkObjectResult;
        ok.Should().NotBeNull();
        (ok.Value as ApiResult<User>).IsSuccess.Should().BeTrue();
    }
}
