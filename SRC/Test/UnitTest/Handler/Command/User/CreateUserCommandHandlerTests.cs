using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using TOTO.Application.Command.User;
using TOTO.Application.Handler.Command.User;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;

public class CreateUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnTrue_WhenUserIsCreatedSuccessfully()
    {
        // Arrange
        var mockRepo = new Mock<IUserCommandRepository>();

        var command = new CreateUserCommand
        {
            Name = "Ali Rezaei",
            UserName = "alirezaei",
            Password = "123456",
            NationalCode = "1234567890"
        };

        // تنظیم رفتار repository
        mockRepo.Setup(r => r.Insert(It.IsAny<User>())).ReturnsAsync(true);

        var handler = new CreateUserCommandHandler(mockRepo.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        mockRepo.Verify(r => r.Insert(It.Is<User>(
            u => u.Fullname == command.Name &&
                 u.UserName == command.UserName &&
                 u.Password == command.Password &&
                 u.NationalCode == command.NationalCode
        )), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFalse_WhenInsertFails()
    {
        // Arrange
        var mockRepo = new Mock<IUserCommandRepository>();

        var command = new CreateUserCommand
        {
            Name = "Ali",
            UserName = "ali",
            Password = "123",
            NationalCode = "9999999999"
        };

        mockRepo.Setup(r => r.Insert(It.IsAny<User>())).ReturnsAsync(false);

        var handler = new CreateUserCommandHandler(mockRepo.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result);
    }
}
