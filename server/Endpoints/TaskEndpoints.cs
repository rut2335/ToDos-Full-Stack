using Microsoft.AspNetCore.Authorization;
using server.DTOs;
using server.Services;
using System.Security.Claims;

namespace server.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        var tasksGroup = app.MapGroup("/tasks").RequireAuthorization();

        // פונקציית עזר קטנה לחילוץ ה-ID של המשתמש כדי לא לשכפל קוד
        int? GetUserId(ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId)) return userId;
            return null;
        }

        tasksGroup.MapGet("/", async (ITaskService taskService, ClaimsPrincipal user) =>
        {
            var userId = GetUserId(user);
            if (userId == null) return Results.Unauthorized();

            var tasks = await taskService.GetUserTasksAsync(userId.Value);
            return Results.Ok(tasks);
        });

        tasksGroup.MapPost("/", async (ITaskService taskService, TaskCreateDto request, ClaimsPrincipal user) =>
        {
            var userId = GetUserId(user);
            if (userId == null) return Results.Unauthorized();

            var result = await taskService.CreateTaskAsync(userId.Value, request);
            return Results.Created($"/tasks/{result?.Id}", result);
        });

        tasksGroup.MapPut("/{id}/status", async (int id, ITaskService taskService, TaskUpdateStatusDto request, ClaimsPrincipal user) =>
        {
            var userId = GetUserId(user);
            if (userId == null) return Results.Unauthorized();

            var result = await taskService.UpdateTaskStatusAsync(id, userId.Value, request);
            if (result == null) return Results.NotFound(new { message = "Task not found or access denied" });

            return Results.Ok(result);
        });

        tasksGroup.MapDelete("/{id}", async (int id, ITaskService taskService, ClaimsPrincipal user) =>
        {
            var userId = GetUserId(user);
            if (userId == null) return Results.Unauthorized();

            var success = await taskService.DeleteTaskAsync(id, userId.Value);
            if (!success) return Results.NotFound(new { message = "Task not found or access denied" });

            return Results.Ok(new { message = "Task deleted successfully" });
        });
    }
}