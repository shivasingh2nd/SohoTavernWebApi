using SohoTavern.Api.Models;
using SohoTavern.Api.Models.DTOs;

namespace SohoTavern.Api.Services;

public interface IUserService
{
    Task DeleteAsync(Guid id);
    Task<IEnumerable<UserResponseDto>> GetAllAsync();
    Task<UserResponseDto> GetByIdAsync(Guid id);
    Task<(UserResponseDto User, string Token)> LoginAsync(LoginDto dto);
    Task<UserResponseDto> RegisterAsync(RegisterDto dto);
    Task<UserResponseDto> UpdateAsync(Guid targetId, Guid currentUserId, UserRole currentUserRole, UpdateUserDto dto);
}