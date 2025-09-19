using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using TOTO.Application.Command.User;
using TOTO.Application.Handler.Command.User;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;
using Xunit;

public class UpdateUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnTrue_WhenUpdateSucceeds()
    {
        // Arrange
        var mockRepo = new Mock<IUserCommandRepository>();
        var mockMapper = new Mock<IMapper>();

        var command = new UpdateUserCommand
        {
            // مقداردهی به پراپرتی‌های لازم
           
            Password = "newPassword",
            Fullname= "Fullname",
            NationalCode="3920395895"
            // ... هر فیلد دیگری که UpdateUserCommand داره
        };

        var mappedUser = new User
        {
            ID = 1,
            UserName = "newUserName",
            Password = "newPassword",
            Fullname = "Fullname",
            NationalCode = "3920395895"
        };

        // تنظیم Mapper mock برای تبدیل command به User
        mockMapper.Setup(m => m.Map<User>(command)).Returns(mappedUser);

        // تنظیم Repository mock برای Update موفق
        mockRepo.Setup(r => r.Update(mappedUser)).ReturnsAsync(true);

        var handler = new UpdateUserCommandHandler(mockRepo.Object, mockMapper.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);

        // بررسی اینکه Mapper و Repository دقیقاً یک بار صدا زده شدند
        mockMapper.Verify(m => m.Map<User>(command), Times.Once);
        mockRepo.Verify(r => r.Update(mappedUser), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenRepositoryThrows()
    {
        // Arrange
        var mockRepo = new Mock<IUserCommandRepository>();
        var mockMapper = new Mock<IMapper>();

        var command = new UpdateUserCommand
        {
            Fullname = "Fullname",
            NationalCode = "3920395895",
            Password = "test",
        };

        var mappedUser = new User { ID = 1,
            Fullname = "Fullname",
            NationalCode = "3920395895",
            UserName="",
            Password=""
        };

        mockMapper.Setup(m => m.Map<User>(command)).Returns(mappedUser);

        // شبیه‌سازی Exception در متد Update
        mockRepo.Setup(r => r.Update(mappedUser)).ThrowsAsync(new System.Exception("Update failed"));

        var handler = new UpdateUserCommandHandler(mockRepo.Object, mockMapper.Object);

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => handler.Handle(command, CancellationToken.None));
    }
}
