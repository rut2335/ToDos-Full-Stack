using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using server.Data;
using server.Endpoints;
using server.Services;
using Microsoft.OpenApi.Models;
using server.Repositories;

// ==============================================================================
// שלב 1: שלב ההגדרות (Builder)
// כאן אנחנו מכינים את כל הכלים והשירותים שהשרת יצטרך עוד לפני שהוא מתחיל לרוץ
// ==============================================================================

// 1. יצירת האובייקט שבונה את השרת (אוסף את ההגדרות מקבצי ה-JSON ומהסביבה)
var builder = WebApplication.CreateBuilder(args);

// שלב א': הגדרת הכלל (Policy)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // הכתובת של האנגולר
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 2. חיבור מסד הנתונים (DB): אומרים לשרת להשתמש ב-SQLite עם ההגדרות מ-appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. שליפת הגדרות ה-JWT (המפתח הסודי, מי הנפיק, למי מיועד) מתוך קובץ ה-appsettings.json
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = jwtSettings["Key"];

// 4. הגדרת מערכת האבטחה (Authentication & Authorization)
builder.Services.AddAuthentication(options =>
{
    // מגדירים שברירת המחדל לאימות משתמשים תהיה באמצעות מנגנון JWT
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // הגדרת החוקים לבדיקת הטוקן: האם פג תוקפו? האם הוא חתום עם המפתח הנכון שלנו?
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!))
    };
});

// מאפשר שימוש בהרשאות (כמו פקודת RequireAuthorization שהוספנו למשימות)
builder.Services.AddAuthorization();

// 5. הזרקת תלויות (Dependency Injection): 
// כאן אנחנו מלמדים את השרת את הארכיטקטורה הנקייה שלנו.
// AddScoped אומר: "בכל פעם שנכנסת בקשת HTTP חדשה, תייצר עותק חדש של המחלקות האלו"
builder.Services.AddScoped<TokenService>(); // שירות יצירת הטוקנים
builder.Services.AddScoped<ITaskRepository, TaskRepository>(); // גישה לנתוני משימות
builder.Services.AddScoped<ITaskService, TaskService>();       // לוגיקה של משימות
builder.Services.AddScoped<IAuthRepository, AuthRepository>(); // גישה לנתוני משתמשים 
builder.Services.AddScoped<IAuthService, AuthService>();       // לוגיקת התחברות

// 6. הגדרת Swagger (ממשק בדיקת ה-API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // הקוד הזה מוסיף את כפתור ה-"Authorize" בפינה הימנית העליונה של Swagger
    // כדי שנוכל להדביק את ה-Token ולבדוק בקשות מוגנות
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ==============================================================================
// שלב 2: בניית האפליקציה וצינור הבקשות (Pipeline / Middlewares)
// כאן השרת כבר בנוי, ואנחנו מגדירים מה קורה מרגע שבקשה נכנסת ועד שהיא יוצאת
// ==============================================================================
var app = builder.Build();

// שלב ב': הפעלת המאבטח שישתמש בכלל שהגדרנו
app.UseCors("AllowAngular");

// 7. הפעלת ה-Seeder (הזנת נתונים התחלתית)
// פותחים "Scope" זמני רק כדי לשלוף את מסד הנתונים ולהריץ את פונקציית ה-Seed שלנו
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

// 8. הפעלת ה-Swagger (רק אם אנחנו בסביבת פיתוח - Development, ולא בשרת אמיתי באוויר)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 9. סדר הפעלת השומרים (חשוב מאוד שהסדר יהיה בדיוק ככה!):
app.UseAuthentication(); // קודם כל: "מי אתה?" (בודק את ה-Token)
app.UseAuthorization();  // אחר כך: "האם מותר לך לעשות את הפעולה הזו?"

// 10. חיבור הראוטים (Endpoints):
app.MapGet("/", () => "API is running"); // ראוט לבדיקה מהירה שהשרת עובד
app.MapAuthEndpoints(); // טוען את כל הראוטים של ההתחברות מקובץ AuthEndpoints
app.MapTaskEndpoints(); // טוען את כל הראוטים של המשימות מקובץ TaskEndpoints

// 11. הפעלת השרת והאזנה לבקשות
app.Run();