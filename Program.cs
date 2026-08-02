using System.Text;
using KenzGhranata.API.Data;
using KenzGhranata.API.Models;
using KenzGhranata.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<JwtService>();

// OpenAPI
builder.Services.AddOpenApi();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=kenz.db"));


// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    "KenzGhranataSecretKey12345678901234567890"))
        };
    });


builder.Services.AddAuthorization();


var app = builder.Build();


// ===========================
// Seed Roles
// ===========================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!db.Roles.Any(r => r.Name == "Admin"))
    {
        db.Roles.Add(new Role
        {
            Name = "Admin"
        });
    }

    if (!db.Roles.Any(r => r.Name == "User"))
    {
        db.Roles.Add(new Role
        {
            Name = "User"
        });
    }

    db.SaveChanges();
}


// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


// ===========================
// Frontend (AdminLTE)
// ===========================
app.UseHttpsRedirection();

app.UseDefaultFiles();

app.UseStaticFiles();


// ===========================
// Security
// ===========================
app.UseAuthentication();

app.UseAuthorization();


// ===========================
// API Controllers
// ===========================
app.MapControllers();


app.Run();