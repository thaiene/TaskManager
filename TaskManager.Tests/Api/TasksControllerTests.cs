using Microsoft.EntityFrameworkCore;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Controllers;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace TaskManager.Tests.Api
{
    public class TasksControllerTests
    {
        [Fact]
        public async Task GetTasks_ReturnsOkResult_WithTasks()
        {
            // Arrange
            var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<TaskManager.Infrastructure.Data.AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TasksControllerTestDb")
                .Options;
            using var context = new TaskManager.Infrastructure.Data.AppDbContext(options);
            var repo = new TaskManager.Infrastructure.Repositories.TaskRepository(context);
            context.Tasks.Add(new TaskManager.Domain.Entities.TaskItem { Id = 1, UserId = 1, Title = "Teste", Status = "Pendente" });
            context.SaveChanges();
            var service = new TaskManager.Application.Services.TaskService(repo);
            var controller = new TaskManager.Api.Controllers.TasksController(service);
            var user = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity(new[]
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "1"),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "User")
            }, "mock"));
            controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = user }
            };

            // Act
            var result = await controller.GetTasks();

            // Assert
            Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
        }
    }
}