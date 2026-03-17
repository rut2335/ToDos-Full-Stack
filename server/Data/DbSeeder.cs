using server.Models;

namespace server.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        var user1 = db.Users.FirstOrDefault(u => u.Email == "test@test.com");
        if (user1 == null)
        {
            user1 = new User
            {
                Name = "Yehudit",
                Email = "test@test.com",
                Password = "1234" 
            };
            db.Users.Add(user1);
            db.SaveChanges(); 
        }

        var user2 = db.Users.FirstOrDefault(u => u.Email == "other@test.com");
        if (user2 == null)
        {
            user2 = new User
            {
                Name = "Ruti",
                Email = "other@test.com",
                Password = "1234"
            };
            db.Users.Add(user2);
            db.SaveChanges(); 
        }

        if (!db.TodoItems.Any())
        {
            db.TodoItems.AddRange(
                new TodoItem
                {
                    Title = "Study Minimal API",
                    IsCompleted = false,
                    CreatedAt = DateTime.Now,
                    UserId = user1.Id
                },
                new TodoItem
                {
                    Title = "Practice Angular",
                    IsCompleted = true,
                    CreatedAt = DateTime.Now.AddMinutes(-20),
                    UserId = user1.Id
                },

                new TodoItem
                {
                    Title = "Buy groceries",
                    IsCompleted = false,
                    CreatedAt = DateTime.Now,
                    UserId = user2.Id
                },
                new TodoItem
                {
                    Title = "Clean the house",
                    IsCompleted = true,
                    CreatedAt = DateTime.Now.AddDays(-1),
                    UserId = user2.Id
                }
            );

            db.SaveChanges();
        }
    }
}