using SohoTavern.Api.Models;
using SohoTavern.Api.Models.DTOs;
using SohoTavern.Api.Repositories;
using SohoTavern.Api.Shared;

namespace SohoTavern.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;
    private readonly TokenService _tokenService;

    public UserService(IUserRepository userRepo, TokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<UserResponseDto> RegisterAsync(RegisterDto dto)
    {
        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.ToLowerInvariant(),
            Password = dto.Password,
            Role = Enum.Parse<UserRole>(dto.Role, ignoreCase: true),
        };

        await _userRepo.AddAsync(user);
        return user.ToUserResponseDto();
    }

    public async Task<(UserResponseDto User, string Token)> LoginAsync(LoginDto dto)
    {
        if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            throw new BadRequestException("Please provide email and password");

        var isValid = await _userRepo.ValidatePasswordAsync(dto.Email, dto.Password);
        if (!isValid) throw new UnauthorizedException("Incorrect email or password");

        var user = await _userRepo.GetByEmailAsync(dto.Email) ?? throw new NotFoundException("User not found");
        var token = _tokenService.GenerateToken(user);
        return (user.ToUserResponseDto(), token);
    }

    public async Task<UserResponseDto> GetByIdAsync(Guid id)
    {
        var user = await _userRepo.GetByIdAsync(id) ?? throw new NotFoundException("User not found");
        return user.ToUserResponseDto();
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        var users = await _userRepo.GetAllAsync();
        return users.Select(u => u.ToUserResponseDto());
    }

    public async Task<UserResponseDto> UpdateAsync(Guid targetId, Guid currentUserId, UserRole currentUserRole, UpdateUserDto dto)
    {
        if (currentUserRole != UserRole.Admin && currentUserId != targetId)
            throw new UnauthorizedException("You are only authorized to update your own account.");

        var user = await _userRepo.GetByIdAsync(targetId) ?? throw new NotFoundException("No user found with that ID");

        if (dto.Name is not null) user.Name = dto.Name.Trim();
        if (dto.Email is not null) user.Email = dto.Email.ToLowerInvariant();

        if (dto.Role is not null)
        {
            if (currentUserRole != UserRole.Admin)
                throw new UnauthorizedException("You do not have permission to change user roles.");
            user.Role = Enum.Parse<UserRole>(dto.Role, ignoreCase: true);
        }

        await _userRepo.UpdateAsync(user, dto.Password);
        return user.ToUserResponseDto();
    }

    public async Task DeleteAsync(Guid id)
    {
        _ = await _userRepo.GetByIdAsync(id) ?? throw new NotFoundException("No user found with that ID");
        await _userRepo.DeleteAsync(id);
    }
}