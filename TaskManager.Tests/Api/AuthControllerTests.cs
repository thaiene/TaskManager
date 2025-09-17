using Microsoft.EntityFrameworkCore;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Controllers;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Repositories;
using System.Threading.Tasks;

namespace TaskManager.Tests.Api
{
    public class AuthControllerTests
    {
        [Fact]
        public async Task Register_ReturnsOkResult_WhenUserIsCreated()
        {
            // Arrange
            var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<TaskManager.Infrastructure.Data.AppDbContext>()
                .UseInMemoryDatabase(databaseName: "AuthControllerTestDb")
                .Options;
            using var context = new TaskManager.Infrastructure.Data.AppDbContext(options);
            var repo = new TaskManager.Infrastructure.Repositories.UserRepository(context);
            var config = new FakeConfig();
            var authService = new TaskManager.Application.Services.AuthService(repo, config);
            var controller = new TaskManager.Api.Controllers.AuthController(authService);
            var dto = new TaskManager.Application.DTOs.RegisterDto { Username = "test", Password = "123" };

            // Act
            var result = await controller.Register(dto);

            // Assert
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
        }
    }
}

// FakeConfig para IConfiguration
public class FakeConfig : Microsoft.Extensions.Configuration.IConfiguration
{
    public string? this[string key]
    {
        get => "secret";
        set { }
    }
    public IEnumerable<Microsoft.Extensions.Configuration.IConfigurationSection> GetChildren() => new List<Microsoft.Extensions.Configuration.IConfigurationSection>();
    public Microsoft.Extensions.Configuration.IConfigurationSection GetSection(string key) => new FakeSection();
    public Microsoft.Extensions.Primitives.IChangeToken GetReloadToken() => new FakeChangeToken();
}

public class FakeSection : Microsoft.Extensions.Configuration.IConfigurationSection
{
    public string Key => string.Empty;
    public string Path => string.Empty;
    public string? Value { get; set; }
    string Microsoft.Extensions.Configuration.IConfiguration.this[string key]
    {
        get => string.Empty;
        set { }
    }
    public IEnumerable<Microsoft.Extensions.Configuration.IConfigurationSection> GetChildren() => new List<Microsoft.Extensions.Configuration.IConfigurationSection>();
    public Microsoft.Extensions.Configuration.IConfigurationSection GetSection(string key) => this;
    public Microsoft.Extensions.Primitives.IChangeToken GetReloadToken() => new FakeChangeToken();
}

public class FakeChangeToken : Microsoft.Extensions.Primitives.IChangeToken
{
    public bool ActiveChangeCallbacks => false;
    public bool HasChanged => false;
    public IDisposable RegisterChangeCallback(Action<object?> callback, object? state) => new FakeDisposable();
}

public class FakeDisposable : IDisposable
{
    public void Dispose() { }
}