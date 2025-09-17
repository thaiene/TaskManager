using TaskManager.Domain.Entities;
using Xunit;

namespace TaskManager.Tests.Domain
{
    public class UserTests
    {
        [Fact]
        public void User_DefaultRole_IsUser()
        {
            var user = new User();
            Assert.Equal("User", user.Role);
        }
    }
}