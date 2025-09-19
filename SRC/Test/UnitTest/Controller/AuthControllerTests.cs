using Xunit;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TODO.API.Controllers;
using TOTO.Application.Query.Auth;
using MediatR;
using TOTO.Application.Dto;
using FluentAssertions;
using Auth;

public class AuthControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new AuthController(_mediatorMock.Object);
    }

    [Fact]
    public async Task Login_ShouldReturnOk_WhenCredentialsAreValid()
    {
        // Arrange
        var query = new AuthQuery { UserName = "admin", Password = "1234" };
        var fakeToken = new JsonWebToken
        {
            Token = "fake-jwt-token",
            Expires = 3600
        };

        _mediatorMock
            .Setup(m => m.Send(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(fakeToken);

        // Act
        var result = await _controller.Login(query);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();

        var apiResult = okResult.Value as ApiResult<JsonWebToken>;
        apiResult.Should().NotBeNull();
        apiResult.IsSuccess.Should().BeTrue();
        apiResult.Data.Should().BeEquivalentTo(fakeToken);
    }

    [Fact]
    public async Task Login_ShouldReturnNotFound_WhenCredentialsAreInvalid()
    {
        // Arrange
        var query = new AuthQuery { UserName = "wrong", Password = "wrong" };

        _mediatorMock
            .Setup(m => m.Send(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync((JsonWebToken)null);

        // Act
        var result = await _controller.Login(query);

        // Assert
        var notFound = result as NotFoundObjectResult;
        notFound.Should().NotBeNull();

        var apiResult = notFound.Value as ApiResult<AuthQuery>;
        apiResult.Should().NotBeNull();
        apiResult.IsSuccess.Should().BeFalse();
        apiResult.Message.Should().Contain("نام کاربری یا رمز عبور");
    }

    [Fact]
    public async Task Login_ShouldReturnBadRequest_WhenModelStateIsInvalid()
    {
        // Arrange
        var query = new AuthQuery(); // بدون مقداردهی
        _controller.ModelState.AddModelError("UserName", "Required");

        // Act
        var result = await _controller.Login(query);

        // Assert
        var badRequest = result as BadRequestObjectResult;
        badRequest.Should().NotBeNull();

        var apiResult = badRequest.Value as ApiResult<AuthQuery>;
        apiResult.Should().NotBeNull();
        apiResult.IsSuccess.Should().BeFalse();
    }
}
