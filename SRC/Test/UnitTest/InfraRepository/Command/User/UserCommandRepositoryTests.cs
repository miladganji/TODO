using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TODO.Infra.Data;
using TOTO.Domain.Entities;
using TODO.Infra.Repository.Command.User;
using Xunit;
using TOTO.Domain.Entities;

public class UserCommandRepositoryTests
{
    private ToDoDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ToDoDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb_" + System.Guid.NewGuid().ToString()) // هر تست دیتابیس جدا
            .Options;

        return new ToDoDbContext(options);
    }

    [Fact]
    public async Task Insert_Should_Add_User_To_Database()
    {
        // Arrange
        var dbContext = GetInMemoryDbContext();
        var repository = new UserCommandRepository(dbContext);
        var user = new User { ID = 1, Fullname = "Test User",UserName="Test",NationalCode="3920395905",Password="Milad123456?" };

        // Act
        var result = await repository.Insert(user);

        // Assert
        Assert.True(result);
        Assert.Single(dbContext.Tbl_User); // باید فقط یک کاربر ثبت شده باشه
        Assert.Equal("Test User", dbContext.Tbl_User.First().Fullname);
    }

    [Fact]
    public async Task Update_Should_Modify_User()
    {
        // Arrange
        var dbContext = GetInMemoryDbContext();
        var user = new User { ID = 1, Fullname = "Old Name", UserName = "old Test", NationalCode = "3920395905", Password = "Milad123456?" };
        dbContext.Tbl_User.Add(user);
        dbContext.SaveChanges();

        var repository = new UserCommandRepository(dbContext);
        user.Fullname = "New Name";

        // Act
        var result = await repository.Update(user);

        // Assert
        Assert.True(result);
        Assert.Equal("New Name", dbContext.Tbl_User.First().Fullname);
    }

    [Fact]
    public async Task Delete_Should_Remove_User_From_Database()
    {
        // Arrange
        var dbContext = GetInMemoryDbContext();
        var user = new User { ID = 1, Fullname = "Delete Me", UserName = "Test", NationalCode = "3920395905", Password = "Milad123456?" };
        dbContext.Tbl_User.Add(user);
        dbContext.SaveChanges();

        var repository = new UserCommandRepository(dbContext);

        // Act
        var result = await repository.Delete(user);

        // Assert
        Assert.True(result);
        Assert.Empty(dbContext.Tbl_User);
    }
}
