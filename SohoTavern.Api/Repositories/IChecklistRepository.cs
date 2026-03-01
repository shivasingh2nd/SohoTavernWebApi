using SohoTavern.Api.Models;

namespace SohoTavern.Api.Repositories;

public interface IChecklistRepository
{
    Task<Checklist?> GetByIdAsync(Guid id);
    Task<Checklist?> GetByDateAsync(string date);
    Task<IEnumerable<Checklist>> GetByCuratorAsync(string curatorName);
    Task AddAsync(Checklist checklist);
    Task UpdateAsync(Checklist checklist);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<Checklist>> GetByCreatedByAsync(Guid userId);
    Task<IEnumerable<Checklist>> GetAllAsync();
}