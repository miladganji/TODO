using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using TOTO.Application.Command.TODO;
using TOTO.Application.Handler.Command.TODO;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;

public class DeleteToDoCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnTrue_WhenDeleteSucceeds()
    {
        // Arrange
        var mockRepo = new Mock<IToDoCommandRepository>();

        var command = new DeletToDoCommand { Id = 1 };

        var todo = new ToDo
        {
            ID = 1,
            Title = "Test",
            Description = "Test Desc",
            Status = ToDoStatus.Active
        };

        mockRepo.Setup(r => r.GetToDoById(command.Id)).ReturnsAsync(todo);
        mockRepo.Setup(r => r.Delete(todo)).ReturnsAsync(true);

        var handler = new DeleteToDoCommandHandler(mockRepo.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        mockRepo.Verify(r => r.GetToDoById(command.Id), Times.Once);
        mockRepo.Verify(r => r.Delete(todo), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenToDoNotFound()
    {
        // Arrange
        var mockRepo = new Mock<IToDoCommandRepository>();

        var command = new DeletToDoCommand { Id = 100 };

        mockRepo.Setup(r => r.GetToDoById(command.Id)).ReturnsAsync((ToDo?)null);

        var handler = new DeleteToDoCommandHandler(mockRepo.Object);

        // Act & Assert
        await Assert.ThrowsAsync<System.NullReferenceException>(() => handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenDeleteFails()
    {
        // Arrange
        var mockRepo = new Mock<IToDoCommandRepository>();

        var command = new DeletToDoCommand { Id = 2 };

        var todo = new ToDo { ID = 2,Description="",Status=0,Title="" };

        mockRepo.Setup(r => r.GetToDoById(command.Id)).ReturnsAsync(todo);
        mockRepo.Setup(r => r.Delete(todo)).ThrowsAsync(new System.Exception("DB error"));

        var handler = new DeleteToDoCommandHandler(mockRepo.Object);

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => handler.Handle(command, CancellationToken.None));
    }
}
