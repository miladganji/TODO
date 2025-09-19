using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TODO.Infra.Data;
using TOTO.Domain.Entities;
using TODO.Infra.Repository.Query.ToDO;
using Xunit;

public class ToDoQueryRepositoryTests
{
    private ToDoDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ToDoDbContext>()
            .UseInMemoryDatabase(databaseName: "Test_ToDo_" + System.Guid.NewGuid())
            .Options;

        return new ToDoDbContext(options);
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllToDos_WithAllFieldsSet()
    {
        // Arrange
        var db = GetInMemoryDbContext();
        db.Tbl_ToDo.AddRange(
            new ToDo
            {
                ID = 1,
                Title = "Task 1",
                Description = "Description 1",
                Status = ToDoStatus.Active
            },
            new ToDo
            {
                ID = 2,
                Title = "Task 2",
                Description = "Description 2",
                Status = ToDoStatus.Done
            }
        );
        db.SaveChanges();

        var repo = new ToDoQueryRepository(db);

        // Act
        var result = await repo.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);

        var firstTask = result.FirstOrDefault(t => t.ID == 1);
        Assert.NotNull(firstTask);
        Assert.Equal("Task 1", firstTask.Title);
        Assert.Equal("Description 1", firstTask.Description);
        Assert.Equal(ToDoStatus.Active, firstTask.Status);

        var secondTask = result.FirstOrDefault(t => t.ID == 2);
        Assert.NotNull(secondTask);
        Assert.Equal("Task 2", secondTask.Title);
        Assert.Equal("Description 2", secondTask.Description);
        Assert.Equal(ToDoStatus.Done, secondTask.Status);
    }

    [Fact]
    public async Task GetAll_ShouldReturnEmptyList_WhenNoToDosExist()
    {
        // Arrange
        var db = GetInMemoryDbContext();
        var repo = new ToDoQueryRepository(db);

        // Act
        var result = await repo.GetAll();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
}
