using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TODO.Infra.Data;
using TOTO.Domain.Entities;
using TODO.Infra.Repository.Command.TODO;
using Xunit;
using System.Linq;

public class ToDoCommandRepositoryTests
{
    private ToDoDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ToDoDbContext>()
            .UseInMemoryDatabase("TestDb_" + System.Guid.NewGuid().ToString())
            .Options;

        return new ToDoDbContext(options);
    }

    [Fact]
    public async Task Insert_Should_Add_Todo()
    {
        // Arrange
        var dbContext = GetInMemoryDbContext();
        var repository = new ToDoCommandRepository(dbContext);
        var todo = new ToDo { ID = 1, Title = "Test Task", Description = "", Status = 0 };

        // Act
        var result = await repository.Insert(todo);

        // Assert
        Assert.True(result);
        Assert.Single(dbContext.Tbl_ToDo);
        Assert.Equal("Test Task", dbContext.Tbl_ToDo.First().Title);
    }

    [Fact]
    public async Task Update_Should_Modify_Todo()
    {
        // Arrange
        var dbContext = GetInMemoryDbContext();
        var todo = new ToDo { ID = 1, Title = "Old Title",Description="",Status=0 };
        dbContext.Tbl_ToDo.Add(todo);
        dbContext.SaveChanges();

        var repository = new ToDoCommandRepository(dbContext);
        todo.Title = "Updated Title";

        // Act
        var result = await repository.Update(todo);

        // Assert
        Assert.True(result);
        Assert.Equal("Updated Title", dbContext.Tbl_ToDo.First().Title);
    }

    [Fact]
    public async Task Delete_Should_Remove_Todo()
    {
        // Arrange
        var dbContext = GetInMemoryDbContext();
        var todo = new ToDo { ID = 1, Title = "Delete Me" , Description = "", Status = 0 };
        dbContext.Tbl_ToDo.Add(todo);
        dbContext.SaveChanges();

        var repository = new ToDoCommandRepository(dbContext);

        // Act
        var result = await repository.Delete(todo);

        // Assert
        Assert.True(result);
        Assert.Empty(dbContext.Tbl_ToDo);
    }

    [Fact]
    public async Task GetToDoById_Should_Return_Correct_Todo()
    {
        // Arrange
        var dbContext = GetInMemoryDbContext();
        var todo = new ToDo { ID = 123, Title = "Test Find",Description = "", Status = 0 };
        dbContext.Tbl_ToDo.Add(todo);
        dbContext.SaveChanges();

        var repository = new ToDoCommandRepository(dbContext);

        // Act
        var result = await repository.GetToDoById(123);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Find", result.Title);
    }
}
