using SohoTavern.Api.Models;

namespace SohoTavern.Api.Services;

public interface IChecklistService
{
    Task<IEnumerable<ChecklistResponseDto>> GetAllAsync(Guid userId, UserRole role);
    Task<ChecklistResponseDto> GetByIdAsync(Guid id);
    Task<ChecklistResponseDto> CreateAsync(CreateChecklistDto dto, Guid userId, string curatorName);
    Task<ChecklistResponseDto> UpdateAsync(Guid id, Guid userId, UserRole role, CreateChecklistDto dto);
    Task DeleteAsync(Guid id, Guid userId, UserRole role);
}