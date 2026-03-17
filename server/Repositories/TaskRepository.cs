using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;

namespace server.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TodoItem>> GetTasksByUserIdAsync(int userId)
    {
        return await _db.TodoItems
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<TodoItem?> GetTaskByIdAndUserIdAsync(int id, int userId)
    {
        return await _db.TodoItems
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task<TodoItem> CreateTaskAsync(TodoItem task)
    {
        _db.TodoItems.Add(task);
        await _db.SaveChangesAsync();
        return task;
    }

    public async Task UpdateTaskAsync(TodoItem task)
    {
        _db.TodoItems.Update(task);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteTaskAsync(TodoItem task)
    {
        _db.TodoItems.Remove(task);
        await _db.SaveChangesAsync();
    }
}