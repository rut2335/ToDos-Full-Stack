using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;

namespace server.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _db;

    public AuthRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<User?> GetUserByEmailAndPasswordAsync(string email, string password)
    {
        return await _db.Users.FirstOrDefaultAsync(u => 
            u.Email == email && u.Password == password);
    }
}