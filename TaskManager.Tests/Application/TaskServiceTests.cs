using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Threading.Tasks;
using System.Collections.Generic;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Tests.Application
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task GetTasks_ReturnsTasksForUser()
        {
            // Arrange
            var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<TaskManager.Infrastructure.Data.AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TaskServiceTestDb")
                .Options;
            using var context = new TaskManager.Infrastructure.Data.AppDbContext(options);
            var repo = new TaskManager.Infrastructure.Repositories.TaskRepository(context);
            // Adiciona uma task para o usuário
            context.Tasks.Add(new TaskManager.Domain.Entities.TaskItem { Id = 1, UserId = 1, Title = "Teste", Status = "Pendente" });
            context.SaveChanges();
            var service = new TaskManager.Application.Services.TaskService(repo);

            // Act
            var result = await service.GetTasks(1, "User");

            // Assert
            Assert.Single(result);
            Assert.Equal(1, ((List<TaskManager.Domain.Entities.TaskItem>)result)[0].UserId);
        }
    }
}