using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Moq;
using TOTO.Application.Command.TODO;
using TOTO.Application.Handler.Command.TODO;
using TOTO.Domain.Entities;
using TOTO.Domain.IRepository.Command;
using Xunit;

public class UpdateToDoCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnTrue_WhenUpdateSucceeds()
    {
        // Arrange
        var mockRepo = new Mock<IToDoCommandRepository>();
        var mockMapper = new Mock<IMapper>();

        var command = new UpdateToDoCommand
        {
            ID = 1,
            Title = "Updated Title",
            Description = "Updated Description",
            Status = ToDoStatus.Done
        };

        var mappedToDo = new ToDo
        {
            ID = 1,
            Title = "Updated Title",
            Description = "Updated Description",
            Status = ToDoStatus.Done
        };

        mockMapper.Setup(m => m.Map<ToDo>(command)).Returns(mappedToDo);
        mockRepo.Setup(r => r.Update(mappedToDo)).ReturnsAsync(true);

        var handler = new UpdateToDoCommandHandler(mockRepo.Object, mockMapper.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result);
        mockMapper.Verify(m => m.Map<ToDo>(command), Times.Once);
        mockRepo.Verify(r => r.Update(mappedToDo), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenRepositoryThrows()
    {
        // Arrange
        var mockRepo = new Mock<IToDoCommandRepository>();
        var mockMapper = new Mock<IMapper>();

        var command = new UpdateToDoCommand
        {
            ID = 2,
            Title = "Throwing Case",
            Description = "Exception",
            Status = ToDoStatus.Close
        };

        var mappedToDo = new ToDo
        {
            ID = 2,
            Title = "Throwing Case",
            Description = "Exception",
            Status = ToDoStatus.Close
        };

        mockMapper.Setup(m => m.Map<ToDo>(command)).Returns(mappedToDo);
        mockRepo.Setup(r => r.Update(mappedToDo)).ThrowsAsync(new System.Exception("DB error"));

        var handler = new UpdateToDoCommandHandler(mockRepo.Object, mockMapper.Object);

        // Act & Assert
        await Assert.ThrowsAsync<System.Exception>(() => handler.Handle(command, CancellationToken.None));
    }
}
