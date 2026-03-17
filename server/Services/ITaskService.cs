using server.DTOs;

namespace server.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetUserTasksAsync(int userId);
    Task<TaskDto?> CreateTaskAsync(int userId, TaskCreateDto request);
    Task<TaskDto?> UpdateTaskStatusAsync(int id, int userId, TaskUpdateStatusDto request);
    Task<bool> DeleteTaskAsync(int id, int userId);
}