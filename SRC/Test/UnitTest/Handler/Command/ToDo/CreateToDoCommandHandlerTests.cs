using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using TOTO.Application.Command.TODO;
using TOTO.Application.Handler.Command.TODO;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;

public class CreateToDoCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnTrue_WhenInsertSucceeds()
    {
        // Arrange
        var mockRepo = new Mock<IToDoCommandRepository>();

        var command = new CreateToDoCommand
        {
            Title = "New Task",
            Description = "Do something important",
            Status = ToDoStatus.Active
        };

        mockRepo
            .Setup(r => r.Insert(It.IsAny<ToDo>()))
            .ReturnsAsync(true);

        var handler = new CreateToDoCommandHandler(mockRepo.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);

        mockRepo.Verify(r => r.Insert(It.Is<ToDo>(t =>
            t.Title == command.Title &&
            t.Description == command.Description &&
            t.Status == command.Status
        )), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFalse_WhenInsertFails()
    {
        // Arrange
        var mockRepo = new Mock<IToDoCommandRepository>();

        var command = new CreateToDoCommand
        {
            Title = "Task",
            Description = "Test insert failure",
            Status = ToDoStatus.Close
        };

        mockRepo
            .Setup(r => r.Insert(It.IsAny<ToDo>()))
            .ReturnsAsync(false);

        var handler = new CreateToDoCommandHandler(mockRepo.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result);
    }
}
