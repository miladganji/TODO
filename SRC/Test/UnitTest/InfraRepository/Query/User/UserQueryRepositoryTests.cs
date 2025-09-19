using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TODO.Infra.Data;
using TOTO.Domain.Entities;
using TODO.Infra.Repository.Query.User;
using Xunit;

public class UserQueryRepositoryTests
{
    private ToDoDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ToDoDbContext>()
            .UseInMemoryDatabase("TestDb_" + System.Guid.NewGuid())
            .Options;

        return new ToDoDbContext(options);
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllUsers()
    {
        // Arrange
        var db = GetInMemoryDbContext();
        db.Tbl_User.AddRange(
            new User { ID = 1, Fullname = "Alice", UserName = "alice", Password = "123" ,NationalCode = "3920395905" },
            new User { ID = 2, Fullname = "Bob", UserName = "bob", Password = "456" , NationalCode = "3920395905" }
        );
        db.SaveChanges();

        var repo = new UserQueryRepository(db);

        // Act
        var users = await repo.GetAll();

        // Assert
        Assert.Equal(2, users.Count);
        Assert.Contains(users, u => u.UserName == "alice");
        Assert.Contains(users, u => u.UserName == "bob");
    }

    [Fact]
    public async Task GetUserById_ShouldReturnCorrectUser()
    {
        // Arrange
        var db = GetInMemoryDbContext();
        db.Tbl_User.Add(new User { ID = 10, Fullname = "Charlie", UserName = "charlie", Password = "789" ,NationalCode="3920395905"});
        db.SaveChanges();

        var repo = new UserQueryRepository(db);

        // Act
        var user = await repo.GetUserById(10);

        // Assert
        Assert.NotNull(user);
        Assert.Equal("Charlie", user.Fullname);
    }

    [Fact]
    public async Task GetUserById_ShouldReturnNull_WhenUserNotFound()
    {
        // Arrange
        var db = GetInMemoryDbContext();
        var repo = new UserQueryRepository(db);

        // Act
        var user = await repo.GetUserById(999);

        // Assert
        Assert.Null(user);
    }

    [Fact]
    public async Task GetUserByUserNamePassword_ShouldReturnCorrectUser()
    {
        // Arrange
        var db = GetInMemoryDbContext();
        db.Tbl_User.Add(new User { ID = 1, Fullname = "Dana", UserName = "dana", Password = "pass",NationalCode="3920395905" });
        db.SaveChanges();

        var repo = new UserQueryRepository(db);

        // Act
        var user = await repo.GetUserByUserNamePassword("dana", "pass");

        // Assert
        Assert.NotNull(user);
        Assert.Equal("Dana", user.Fullname);
    }

    [Fact]
    public async Task GetUserByUserNamePassword_ShouldReturnNull_WhenCredentialsWrong()
    {
        // Arrange
        var db = GetInMemoryDbContext();
        db.Tbl_User.Add(new User { ID = 1, Fullname = "Eve", UserName = "eve", Password = "secret" ,NationalCode="3920395905"});
        db.SaveChanges();

        var repo = new UserQueryRepository(db);

        // Act
        var user = await repo.GetUserByUserNamePassword("eve", "wrong");

        // Assert
        Assert.Null(user);
    }
}
