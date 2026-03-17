using server.DTOs;

namespace server.Services;

public interface IAuthService
{
    // מקבל את נתוני הבקשה, ומחזיר את תשובת ההתחברות (או null אם נכשל)
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
}