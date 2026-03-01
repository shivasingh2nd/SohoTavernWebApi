using SohoTavern.Api.Models;
using SohoTavern.Api.Repositories;
using SohoTavern.Api.Shared;

namespace SohoTavern.Api.Services;

public class ChecklistService : IChecklistService
{
    private readonly IChecklistRepository _repo;

    public ChecklistService(IChecklistRepository repo) => _repo = repo;

    public async Task<IEnumerable<ChecklistResponseDto>> GetAllAsync(Guid userId, UserRole role)
    {
        var checklists = role == UserRole.Curator
            ? await _repo.GetByCreatedByAsync(userId)
            : await _repo.GetAllAsync();

        return checklists.Select(ToDto);
    }

    public async Task<ChecklistResponseDto> GetByIdAsync(Guid id)
    {
        var checklist = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Checklist not found");
        return ToDto(checklist);
    }

    public async Task<ChecklistResponseDto> CreateAsync(CreateChecklistDto dto, Guid userId, string curatorName)
    {
        var checklist = new Checklist
        {
            CuratorName = curatorName,
            Date = dto.Date,
            CreatedBy = userId,
            OpeningComment = dto.Opening.Comment,
            ClosingComment = dto.Closing.Comment,
            OpeningChecks = dto.Opening.Checks.Select(c => new OpeningCheck { Label = c.Label, Yes = c.Yes }).ToList(),
            ClosingChecks = dto.Closing.Checks.Select(c => new ClosingCheck { Label = c.Label, Yes = c.Yes }).ToList(),
            Dishwasher = dto.Monitoring.Dishwasher.Select(d => new DishwasherEntry
            {
                Period = d.Period,
                Time = d.Time,
                Temp = d.Temp,
                CleansingOk = d.CleansingOk,
                ChemicalSufficient = d.ChemicalSufficient,
                Initial = d.Initial,
            }).ToList(),
            Fridges = dto.Monitoring.Fridges.Select(f => new FridgeEntry
            {
                Time = f.Time,
                Comment = f.Comment,
                Readings = f.Readings.Select(r => new FridgeReading { Value = r }).ToList(),
            }).ToList(),
            Deliveries = dto.Logs.Deliveries.Select(d => new DeliveryEntry
            {
                Supplier = d.Supplier,
                Product = d.Product,
                Time = d.Time,
                Temp = d.Temp,
                Rejected = d.Rejected,
                Sign = d.Sign,
            }).ToList(),
            Cooking = dto.Logs.Cooking.Select(c => new CookingEntry
            {
                ItemCooked = c.ItemCooked,
                EndCookingTemperature = c.EndCookingTemperature,
                Time = c.Time,
                ChillingMethod = c.ChillingMethod,
                ChillingDuration = c.ChillingDuration,
                EndTemperature = c.EndTemperature,
            }).ToList(),
            Wastage = dto.Logs.Wastage.Select(w => new WastageEntry
            {
                Item = w.Item,
                Session = w.Session,
                Reason = w.Reason,
                Qty = w.Qty,
                Sign = w.Sign,
            }).ToList(),
            Incidents = dto.Logs.Incidents.Select(i => new IncidentEntry
            {
                Nature = i.Nature,
                Action = i.Action,
            }).ToList(),
        };

        await _repo.AddAsync(checklist);
        return ToDto(checklist);
    }

    public async Task<ChecklistResponseDto> UpdateAsync(Guid id, Guid userId, UserRole role, CreateChecklistDto dto)
    {
        var checklist = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Checklist not found");

        if (checklist.CreatedBy != userId && role != UserRole.Admin)
            throw new UnauthorizedException("You are only authorized to update your own checklists.");

        checklist.OpeningComment = dto.Opening.Comment;
        checklist.ClosingComment = dto.Closing.Comment;
        checklist.OpeningChecks = dto.Opening.Checks.Select(c => new OpeningCheck { Label = c.Label, Yes = c.Yes, ChecklistId = id }).ToList();
        checklist.ClosingChecks = dto.Closing.Checks.Select(c => new ClosingCheck { Label = c.Label, Yes = c.Yes, ChecklistId = id }).ToList();
        checklist.Dishwasher = dto.Monitoring.Dishwasher.Select(d => new DishwasherEntry
        {
            ChecklistId = id,
            Period = d.Period,
            Time = d.Time,
            Temp = d.Temp,
            CleansingOk = d.CleansingOk,
            ChemicalSufficient = d.ChemicalSufficient,
            Initial = d.Initial,
        }).ToList();
        checklist.Fridges = dto.Monitoring.Fridges.Select(f => new FridgeEntry
        {
            ChecklistId = id,
            Time = f.Time,
            Comment = f.Comment,
            Readings = f.Readings.Select(r => new FridgeReading { Value = r }).ToList(),
        }).ToList();
        checklist.Deliveries = dto.Logs.Deliveries.Select(d => new DeliveryEntry
        {
            ChecklistId = id,
            Supplier = d.Supplier,
            Product = d.Product,
            Time = d.Time,
            Temp = d.Temp,
            Rejected = d.Rejected,
            Sign = d.Sign,
        }).ToList();
        checklist.Cooking = dto.Logs.Cooking.Select(c => new CookingEntry
        {
            ChecklistId = id,
            ItemCooked = c.ItemCooked,
            EndCookingTemperature = c.EndCookingTemperature,
            Time = c.Time,
            ChillingMethod = c.ChillingMethod,
            ChillingDuration = c.ChillingDuration,
            EndTemperature = c.EndTemperature,
        }).ToList();
        checklist.Wastage = dto.Logs.Wastage.Select(w => new WastageEntry
        {
            ChecklistId = id,
            Item = w.Item,
            Session = w.Session,
            Reason = w.Reason,
            Qty = w.Qty,
            Sign = w.Sign,
        }).ToList();
        checklist.Incidents = dto.Logs.Incidents.Select(i => new IncidentEntry
        {
            ChecklistId = id,
            Nature = i.Nature,
            Action = i.Action,
        }).ToList();

        await _repo.UpdateAsync(checklist);
        return ToDto(checklist);
    }

    public async Task DeleteAsync(Guid id, Guid userId, UserRole role)
    {
        var checklist = await _repo.GetByIdAsync(id) ?? throw new NotFoundException("Checklist not found");

        if (checklist.CreatedBy != userId && role != UserRole.Admin)
            throw new UnauthorizedException("You are only authorized to delete your own checklists.");

        await _repo.DeleteAsync(id);
    }

    private static ChecklistResponseDto ToDto(Checklist c) => new(
        Id: c.Id.ToString(),
        CuratorName: c.CuratorName,
        CreatedBy: c.CreatedBy.ToString()!,
        Date: c.Date,
        Opening: new OpeningDto(c.OpeningChecks.Select(x => new CheckItemDto(x.Label, x.Yes)).ToList(), c.OpeningComment),
        Closing: new ClosingDto(c.ClosingChecks.Select(x => new CheckItemDto(x.Label, x.Yes)).ToList(), c.ClosingComment),
        Monitoring: new MonitoringDto(
            c.Dishwasher.Select(d => new DishwasherEntryDto(d.Period, d.Time, d.Temp, d.CleansingOk, d.ChemicalSufficient, d.Initial)).ToList(),
            c.Fridges.Select(f => new FridgeEntryDto(f.Time, f.Readings.Select(r => r.Value).ToList(), f.Comment)).ToList()
        ),
        Logs: new LogsDto(
            c.Deliveries.Select(d => new DeliveryEntryDto(d.Supplier, d.Product, d.Time, d.Temp, d.Rejected, d.Sign)).ToList(),
            c.Cooking.Select(x => new CookingEntryDto(x.ItemCooked, x.EndCookingTemperature, x.Time, x.ChillingMethod, x.ChillingDuration, x.EndTemperature)).ToList(),
            c.Wastage.Select(w => new WastageEntryDto(w.Item, w.Session, w.Reason, w.Qty, w.Sign)).ToList(),
            c.Incidents.Select(i => new IncidentEntryDto(i.Nature, i.Action, i.CreatedAt.ToString("o"))).ToList()
        )
    );
}