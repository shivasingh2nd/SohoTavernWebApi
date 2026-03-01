using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SohoTavern.Api.Models;

[Table("checklists")]
[Index(nameof(Date), nameof(CreatedBy), IsUnique = true)]
public class Checklist
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();

    public string CuratorName { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string OpeningComment { get; set; } = string.Empty;
    public string ClosingComment { get; set; } = string.Empty;
    public Guid? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public List<OpeningCheck> OpeningChecks { get; set; } = new();
    public List<ClosingCheck> ClosingChecks { get; set; } = new();
    public List<DishwasherEntry> Dishwasher { get; set; } = new();
    public List<FridgeEntry> Fridges { get; set; } = new();
    public List<DeliveryEntry> Deliveries { get; set; } = new();
    public List<CookingEntry> Cooking { get; set; } = new();
    public List<WastageEntry> Wastage { get; set; } = new();
    public List<IncidentEntry> Incidents { get; set; } = new();
}

[Table("opening_checks")]
public class OpeningCheck
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ChecklistId { get; set; }
    public string Label { get; set; } = string.Empty;
    public bool Yes { get; set; } = false;
    public Checklist Checklist { get; set; } = null!;
}

[Table("closing_checks")]
public class ClosingCheck
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ChecklistId { get; set; }
    public string Label { get; set; } = string.Empty;
    public bool Yes { get; set; } = false;
    public Checklist Checklist { get; set; } = null!;
}

[Table("dishwasher_entries")]
public class DishwasherEntry
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ChecklistId { get; set; }
    public string Period { get; set; } = string.Empty; // AM | PM
    public string Time { get; set; } = string.Empty;
    public double Temp { get; set; }
    public string CleansingOk { get; set; } = string.Empty;
    public string ChemicalSufficient { get; set; } = string.Empty;
    public string Initial { get; set; } = string.Empty;
    public Checklist Checklist { get; set; } = null!;
}

[Table("fridge_entries")]
public class FridgeEntry
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ChecklistId { get; set; }
    public string Time { get; set; } = string.Empty; // AM | PM
    public string Comment { get; set; } = string.Empty;
    public Checklist Checklist { get; set; } = null!;

    public List<FridgeReading> Readings { get; set; } = new();
}

[Table("fridge_readings")]
public class FridgeReading
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FridgeEntryId { get; set; }
    public double Value { get; set; }
    public FridgeEntry FridgeEntry { get; set; } = null!;
}

[Table("delivery_entries")]
public class DeliveryEntry
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ChecklistId { get; set; }
    public string Supplier { get; set; } = string.Empty;
    public string Product { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public double Temp { get; set; }
    public bool Rejected { get; set; } = false;
    public string Sign { get; set; } = string.Empty;
    public Checklist Checklist { get; set; } = null!;
}

[Table("cooking_entries")]
public class CookingEntry
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ChecklistId { get; set; }
    public string ItemCooked { get; set; } = string.Empty;
    public double EndCookingTemperature { get; set; }
    public string Time { get; set; } = string.Empty;
    public string ChillingMethod { get; set; } = string.Empty;
    public string ChillingDuration { get; set; } = string.Empty;
    public double EndTemperature { get; set; }
    public Checklist Checklist { get; set; } = null!;
}

[Table("wastage_entries")]
public class WastageEntry
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ChecklistId { get; set; }
    public string Item { get; set; } = string.Empty;
    public string Session { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Qty { get; set; } = string.Empty;
    public string Sign { get; set; } = string.Empty;
    public Checklist Checklist { get; set; } = null!;
}

[Table("incident_entries")]
public class IncidentEntry
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ChecklistId { get; set; }
    public string Nature { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Checklist Checklist { get; set; } = null!;
}
