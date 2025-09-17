using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;
using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace TaskManager.Tests.Application
{
    public class AuthServiceTests
    {
        [Fact]
        public async Task Register_ShouldCreateUser()
        {
            // Arrange
            var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<TaskManager.Infrastructure.Data.AppDbContext>()
                .UseInMemoryDatabase(databaseName: "AuthServiceTestDb")
                .Options;
            using var context = new TaskManager.Infrastructure.Data.AppDbContext(options);
            var repo = new TaskManager.Infrastructure.Repositories.UserRepository(context);
            var config = new FakeConfig();
            var service = new TaskManager.Application.Services.AuthService(repo, config);
            var dto = new TaskManager.Application.DTOs.RegisterDto { Username = "test", Password = "123" };

            // Act
            var user = await service.Register(dto);

            // Assert
            Assert.Equal("test", user.Username);
        }
    }
}

