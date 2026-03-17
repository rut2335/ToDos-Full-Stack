using server.Models;

namespace server.Repositories;

public interface ITaskRepository
{
    Task<IEnumerable<TodoItem>> GetTasksByUserIdAsync(int userId);
    
    Task<TodoItem?> GetTaskByIdAndUserIdAsync(int id, int userId);
    
    Task<TodoItem> CreateTaskAsync(TodoItem task);
    
    Task UpdateTaskAsync(TodoItem task);
    
    Task DeleteTaskAsync(TodoItem task);
}