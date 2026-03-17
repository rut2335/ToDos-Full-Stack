using server.DTOs;
using server.Models;
using server.Repositories;

namespace server.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepo;

    public TaskService(ITaskRepository taskRepo)
    {
        _taskRepo = taskRepo;
    }

    public async Task<IEnumerable<TaskDto>> GetUserTasksAsync(int userId)
    {
        var tasks = await _taskRepo.GetTasksByUserIdAsync(userId);
        
        return tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            IsCompleted = t.IsCompleted,
            CreatedAt = t.CreatedAt
        });
    }

    public async Task<TaskDto?> CreateTaskAsync(int userId, TaskCreateDto request)
    {
        var newTask = new TodoItem
        {
            Title = request.Title,
            IsCompleted = false,
            CreatedAt = DateTime.Now,
            UserId = userId
        };

        var createdTask = await _taskRepo.CreateTaskAsync(newTask);

        return new TaskDto
        {
            Id = createdTask.Id,
            Title = createdTask.Title,
            IsCompleted = createdTask.IsCompleted,
            CreatedAt = createdTask.CreatedAt
        };
    }

    public async Task<TaskDto?> UpdateTaskStatusAsync(int id, int userId, TaskUpdateStatusDto request)
    {
        var task = await _taskRepo.GetTaskByIdAndUserIdAsync(id, userId);
        if (task == null) return null;

        task.IsCompleted = request.IsCompleted;
        await _taskRepo.UpdateTaskAsync(task);

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt
        };
    }

    public async Task<bool> DeleteTaskAsync(int id, int userId)
    {
        var task = await _taskRepo.GetTaskByIdAndUserIdAsync(id, userId);
        if (task == null) return false;

        await _taskRepo.DeleteTaskAsync(task);
        return true;
    }
}