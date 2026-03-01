using Microsoft.EntityFrameworkCore;
using SohoTavern.Api.Data;
using SohoTavern.Api.Models;

namespace SohoTavern.Api.Repositories;

public class ChecklistRepository : IChecklistRepository
{
    private readonly AppDbContext _db;

    public ChecklistRepository(AppDbContext db) => _db = db;

    private IQueryable<Checklist> WithIncludes() => _db.Checklists
        .Include(c => c.OpeningChecks)
        .Include(c => c.ClosingChecks)
        .Include(c => c.Dishwasher)
        .Include(c => c.Fridges).ThenInclude(f => f.Readings)
        .Include(c => c.Deliveries)
        .Include(c => c.Cooking)
        .Include(c => c.Wastage)
        .Include(c => c.Incidents);

    public async Task<Checklist?> GetByIdAsync(Guid id) => await WithIncludes().FirstOrDefaultAsync(c => c.Id == id);
    public async Task<Checklist?> GetByDateAsync(string date) => await WithIncludes().FirstOrDefaultAsync(c => c.Date == date);
    public async Task<IEnumerable<Checklist>> GetByCuratorAsync(string curatorName)
                                                                   => await WithIncludes().Where(c => c.CuratorName == curatorName).ToListAsync();

    public async Task AddAsync(Checklist checklist)
    {
        await _db.Checklists.AddAsync(checklist);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Checklist checklist)
    {
        _db.Checklists.Update(checklist);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var checklist = await _db.Checklists.FindAsync(id);
        if (checklist is not null)
        {
            _db.Checklists.Remove(checklist);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Checklist>> GetByCreatedByAsync(Guid userId)
    {
        var checklists = await _db.Checklists.Where(c => c.CreatedBy == userId).ToListAsync();
        return checklists;
    }

    public async Task<IEnumerable<Checklist>> GetAllAsync()
    {
        var checklists = await _db.Checklists.ToListAsync();
        return checklists;
    }
}