using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SohoTavern.Api.Data;
using SohoTavern.Api.Models;

namespace SohoTavern.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public UserRepository(AppDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<User?> GetByIdAsync(Guid id) => await _db.Users.FindAsync(id);
    public async Task<User?> GetByEmailAsync(string email) => await _db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant());
    public async Task<IEnumerable<User>> GetAllAsync() => await _db.Users.ToListAsync();

    public async Task AddAsync(User user)
    {
        user.Password = _hasher.HashPassword(user, user.Password);
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user, string? newPlainTextPassword = null)
    {
        _db.Users.Update(user); // attach first

        if (!string.IsNullOrWhiteSpace(newPlainTextPassword))
        {
            user.Password = _hasher.HashPassword(user, newPlainTextPassword);
            _db.Entry(user).Property(u => u.Password).IsModified = true;
        }
        else
        {
            _db.Entry(user).Property(u => u.Password).IsModified = false; // then exclude
        }

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is not null)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<bool> ValidatePasswordAsync(string email, string candidatePassword)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant());

        if (user is null) return false;

        return _hasher.VerifyHashedPassword(user, user.Password, candidatePassword)
               == PasswordVerificationResult.Success;
    }
}