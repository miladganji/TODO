using Xunit;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TODO.API.Controllers;
using TOTO.Application.Command.User;
using MediatR;
using TOTO.Domain.Entities;
using TOTO.Application.Dto;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using FluentAssertions;

public class UserControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly UserController _controller;

    public UserControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new UserController(_mediatorMock.Object);
    }

    [Fact]
    public async Task Insert_ShouldReturnOk_WhenModelStateIsValid()
    {
        // Arrange
        var command = new CreateUserCommand
        {
            Name = "Test",
            NationalCode = "1234567890",
            Password = "password",
            UserName = "user123"
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Insert(command);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var apiResult = Assert.IsType<ApiResult<User>>(okResult.Value);
        apiResult.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Insert_ShouldReturnBadRequest_WhenModelStateIsInvalid()
    {
        // Arrange
        var command = new CreateUserCommand();
        _controller.ModelState.AddModelError("UserName", "Required");

        // Act
        var result = await _controller.Insert(command);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var apiResult = Assert.IsType<ApiResult<object>>(badRequest.Value);
        apiResult.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task GetAll_ShouldReturnListOfUsers()
    {
        // Arrange
        var fakeUsers = new List<TOTO.Application.Dto.User.GetAllUserDto>
    {
        new() {  Fullname = "Ali", UserName = "ali123", NationalCode = "1234567890" }
    };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<TOTO.Application.Query.User.GetAllUserQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(fakeUsers);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var apiResult = Assert.IsType<ApiResult<List<TOTO.Application.Dto.User.GetAllUserDto>>>(okResult.Value);
        apiResult.IsSuccess.Should().BeTrue();
        apiResult.Data.Should().HaveCount(1);
    }
    [Fact]
    public async Task Delete_ShouldReturnOk_WhenValid()
    {
        // Arrange
        var command = new TOTO.Application.Command.User.DeletUserCommand { Id = 1 };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(command);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var apiResult = Assert.IsType<ApiResult<User>>(okResult.Value);
        apiResult.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task GetUserById_ShouldReturnUser_WhenIdIsValid()
    {
        // Arrange
        var userId = 1;
        var fakeUser = new TOTO.Application.Dto.User.GetUserByIdDto
        {
            
            Fullname = "Ali Test",
            UserName = "ali",
            NationalCode = "1234567890"
        };

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<TOTO.Application.Query.User.GetUserByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(fakeUser);

        // Act
        var result = await _controller.GetUserById(userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var apiResult = Assert.IsType<ApiResult<TOTO.Application.Dto.User.GetUserByIdDto>>(okResult.Value);
        apiResult.IsSuccess.Should().BeTrue();
        apiResult.Data.Should().NotBeNull();
    }

}
