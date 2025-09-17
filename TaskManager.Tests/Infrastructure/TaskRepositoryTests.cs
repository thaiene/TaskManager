using Xunit;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace TaskManager.Tests.Infrastructure
{
    public class TaskRepositoryTests
    {
        [Fact]
        public async Task AddAndGetByUserAsync_WorksCorrectly()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TaskRepositoryTestDb")
                .Options;

            using (var context = new AppDbContext(options))
            {
                var repo = new TaskRepository(context);
                var task = new TaskItem { Title = "Nova Tarefa", UserId = 42, Status = "Pendente" };
                await repo.AddAsync(task);
            }

            using (var context = new AppDbContext(options))
            {
                var repo = new TaskRepository(context);
                var tasks = await repo.GetByUserAsync(42, "User");
                Assert.Single(tasks);
                Assert.Equal("Nova Tarefa", tasks.First().Title);
                Assert.Equal(42, tasks.First().UserId);
            }
        }
    }
}
