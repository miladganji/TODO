using System.Threading;
using System.Threading.Tasks;
using Moq;
using TOTO.Application.Command.User;
using TOTO.Application.Handler.Command.User;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;
using TOTO.Domain.IRepository.Query;
using Xunit;
using TOTO.Application.Handler.Command.User;

public class DeleteUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnTrue_WhenDeleteSucceeds()
    {
        // Arrange
        var mockUserCommandRepo = new Mock<IUserCommandRepository>();
        var mockUserQueryRepo = new Mock<IUSerQueryRepository>();

        var command = new TOTO.Application.Command.User.DeletUserCommand { Id = 1 };

        var user = new User { ID = 1, UserName = "testuser", Password = "pass",Fullname="",NationalCode="" };

        // تنظیم Query repository برای بازگرداندن کاربر
        mockUserQueryRepo.Setup(q => q.GetUserById(command.Id)).ReturnsAsync(user);

        // تنظیم Command repository برای حذف موفق
        mockUserCommandRepo.Setup(c => c.Delete(user)).ReturnsAsync(true);

        var handler = new TOTO.Application.Handler.Command.User.DeletUserCommandHandler(mockUserCommandRepo.Object, mockUserQueryRepo.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);

        mockUserQueryRepo.Verify(q => q.GetUserById(command.Id), Times.Once);
        mockUserCommandRepo.Verify(c => c.Delete(user), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenUserNotFound()
    {
        // Arrange
        var mockUserCommandRepo = new Mock<IUserCommandRepository>();
        var mockUserQueryRepo = new Mock<IUSerQueryRepository>();

        var command = new TOTO.Application.Command.User.DeletUserCommand { Id = 1 };

        // شبیه‌سازی کاربر پیدا نشدن (null)
        mockUserQueryRepo.Setup(q => q.GetUserById(command.Id)).ReturnsAsync((User?)null);

        var handler = new TOTO.Application.Handler.Command.User.DeletUserCommandHandler(mockUserCommandRepo.Object, mockUserQueryRepo.Object);

        // Act & Assert
        await Assert.ThrowsAsync<System.NullReferenceException>(() => handler.Handle(command, CancellationToken.None));

        mockUserQueryRepo.Verify(q => q.GetUserById(command.Id), Times.Once);
        mockUserCommandRepo.Verify(c => c.Delete(It.IsAny<User>()), Times.Never);
    }
}
