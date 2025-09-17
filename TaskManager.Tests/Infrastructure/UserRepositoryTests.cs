using Xunit;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace TaskManager.Tests.Infrastructure
{
    public class UserRepositoryTests
    {
        [Fact]
        public async Task AddUser_SavesUserToDatabase()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "AddUser_SavesUserToDatabase")
                .Options;

            using (var context = new AppDbContext(options))
            {
                var repo = new UserRepository(context);
                var user = new User { Username = "test", PasswordHash = "hash" };
                await repo.AddAsync(user);
            }

            using (var context = new AppDbContext(options))
            {
                Assert.Single(context.Users);
                Assert.Equal("test", context.Users.First().Username);
            }
        }
    }
}