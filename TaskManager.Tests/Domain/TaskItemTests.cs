using TaskManager.Domain.Entities;
using Xunit;

namespace TaskManager.Tests.Domain
{
    public class TaskItemTests
    {
        [Fact]
        public void TaskItem_DefaultStatus_IsPendente()
        {
            var task = new TaskItem();
            Assert.Equal("Pendente", task.Status);
        }
    }
}