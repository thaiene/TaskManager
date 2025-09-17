using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("tasks")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _taskService;

        public TasksController(TaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var nameIdentifierClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (nameIdentifierClaim == null)
                return Unauthorized("Claim 'nameIdentifierClaim' não encontrada.");
            var userId = int.Parse(nameIdentifierClaim.Value);
            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);            if (roleClaim == null)
                return Unauthorized("Claim 'role' não encontrada.");
            var role = roleClaim.Value;
            var tasks = await _taskService.GetTasks(userId, role);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TaskDto dto)
        {
            var nameIdentifierClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (nameIdentifierClaim == null)
                return Unauthorized("Claim 'nameIdentifierClaim' não encontrada.");
            var userId = int.Parse(nameIdentifierClaim.Value);
            var task = await _taskService.CreateTask(dto, userId);
            return Ok(task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TaskDto dto)
        {
            var nameIdentifierClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (nameIdentifierClaim == null)
                return Unauthorized("Claim 'nameIdentifierClaim' não encontrada.");
            var userId = int.Parse(nameIdentifierClaim.Value);
            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);            if (roleClaim == null)
                return Unauthorized("Claim 'role' não encontrada.");
            var role = roleClaim.Value;
            var task = await _taskService.UpdateTask(id, dto, userId, role);
            if (task == null) return Forbid();
            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var nameIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (nameIdClaim == null)
                return Unauthorized("Claim 'nameid' não encontrada.");
            var userId = int.Parse(nameIdClaim.Value);
            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
            if (roleClaim == null)
                return Unauthorized("Claim 'role' não encontrada.");
            var role = roleClaim.Value;
            var result = await _taskService.DeleteTask(id, userId, role);
            if (!result) return Forbid();
            return Ok();
        }
    }
}