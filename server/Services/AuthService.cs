using server.DTOs;
using server.Repositories;

namespace server.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepo;
    private readonly TokenService _tokenService;

    // מזריקים גם את ה-DB (דרך ה-Repo) וגם את שירות ה-Token
    public AuthService(IAuthRepository authRepo, TokenService tokenService)
    {
        _authRepo = authRepo;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        // 1. קריאה ל-Repository כדי לחפש את המשתמש
        var user = await _authRepo.GetUserByEmailAndPasswordAsync(request.Email, request.Password);

        // 2. אם לא נמצא, מחזירים null (ה-Endpoint יתרגם את זה ל-401)
        if (user == null)
        {
            return null;
        }

        // 3. אם נמצא, יוצרים לו Token
        var token = _tokenService.CreateToken(user);

        // 4. בונים ומחזירים את ה-DTO של התשובה
        return new LoginResponseDto
        {
            Success = true,
            Message = "Login successful",
            UserName = user.Name,
            Email = user.Email,
            Token = token
        };
    }
}