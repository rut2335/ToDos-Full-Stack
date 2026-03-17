using server.Models;

namespace server.Repositories;

public interface IAuthRepository
{
    // מחפש משתמש לפי אימייל וסיסמה. מחזיר null אם לא נמצא.
    Task<User?> GetUserByEmailAndPasswordAsync(string email, string password);
}