using Microsoft.EntityFrameworkCore;
using StudentRegister.Api.Data;
using StudentRegister.Api.Dtos;
using StudentRegister.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=student_register.db"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("Frontend");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Users.Any(u => u.Username == "admin"))
    {
        db.Users.Add(new User { Username = "admin", Password = "admin123" });
    }

    if (!db.Users.Any(u => u.Username == "student"))
    {
        db.Users.Add(new User { Username = "student", Password = "student123" });
    }

    db.SaveChanges();
}

app.MapGet("/", () => Results.Ok(new
{
    message = "StudentRegister API is running",
    health = "/api/health",
    login = "/api/auth/login"
}));

app.MapPost("/api/auth/login", async (LoginRequest request, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u =>
        u.Username == request.Username && u.Password == request.Password);

    if (user is null)
    {
        return Results.Unauthorized();
    }

    return Results.Ok(new LoginResponse("Login successful", user.Username));
});

app.MapPost("/api/student/register", async (RegisterStudentRequest request, AppDbContext db) =>
{
    var emailAlreadyExists = await db.StudentRegistrations.AnyAsync(x => x.Email == request.Email);
    if (emailAlreadyExists)
    {
        return Results.BadRequest(new { message = "Email is already registered." });
    }

    var student = new StudentRegistration
    {
        FullName = request.FullName,
        Email = request.Email,
        Phone = request.Phone,
        DateOfBirth = request.DateOfBirth,
        Course = request.Course,
        Address = request.Address
    };

    db.StudentRegistrations.Add(student);
    await db.SaveChangesAsync();

    return Results.Ok(new { message = "Registration successful" });
});

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.Run("http://localhost:5001");
