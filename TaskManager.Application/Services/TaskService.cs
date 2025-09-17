using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Application.Services
{
    public class TaskService
    {
        private readonly TaskRepository _taskRepository;

        public TaskService(TaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskItem>> GetTasks(int userId, string role)
        {
            return await _taskRepository.GetByUserAsync(userId, role);
        }

        public async Task<TaskItem> CreateTask(TaskDto dto, int userId)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                UserId = userId
            };

            await _taskRepository.AddAsync(task);
            return task;
        }

        public async Task<TaskItem?> UpdateTask(int id, TaskDto dto, int userId, string role)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return null;

            if (task.UserId != userId && role != "Admin") return null;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;

            await _taskRepository.UpdateAsync(task);
            return task;
        }

        public async Task<bool> DeleteTask(int id, int userId, string role)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return false;

            if (task.UserId != userId && role != "Admin") return false;

            await _taskRepository.DeleteAsync(task);
            return true;
        }
    }
}