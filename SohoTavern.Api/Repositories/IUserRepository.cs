using SohoTavern.Api.Models;

namespace SohoTavern.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllAsync();
    Task AddAsync(User user);
    Task UpdateAsync(User user, string? newPlainTextPassword = null);
    Task DeleteAsync(Guid id);
    Task<bool> ValidatePasswordAsync(string email, string candidatePassword); // add this
}