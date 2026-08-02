using KenzGhranata.API.Data;
using KenzGhranata.API.DTOs;
using KenzGhranata.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KenzGhranata.API.Services;

public class AuthService
{
    private readonly ApplicationDbContext _context;

    public AuthService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> Register(RegisterDto dto)
    {
        var exists = await _context.Users
            .AnyAsync(x => x.Email == dto.Email);

        if (exists)
            return null;

        // أي مستخدم جديد هيتسجل كـ User
        var userRole = await _context.Roles
            .FirstAsync(r => r.Name == "User");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = dto.Password,
            RoleId = userRole.Id
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    public async Task<User?> Login(LoginDto dto)
    {
        return await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u =>
                u.Email == dto.Email &&
                u.PasswordHash == dto.Password);
    }
}