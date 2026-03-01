using System.Text.Json.Serialization;

public record CheckItemDto(
    string Label,
    bool Yes
);

public record OpeningDto(
    List<CheckItemDto> Checks,
    string Comment
);

public record ClosingDto(
    List<CheckItemDto> Checks,
    string Comment
);

public record DishwasherEntryDto(
    string Period,
    string Time,
    double Temp,
    string CleansingOk,
    string ChemicalSufficient,
    string Initial
);

public record FridgeEntryDto(
    string Time,
    List<double> Readings,
    string Comment
);

public record MonitoringDto(
    List<DishwasherEntryDto> Dishwasher,
    List<FridgeEntryDto> Fridges
);

public record DeliveryEntryDto(
    string Supplier,
    string Product,
    string Time,
    double Temp,
    bool Rejected,
    string Sign
);

public record CookingEntryDto(
    string ItemCooked,
    double EndCookingTemperature,
    string Time,
    string ChillingMethod,
    string ChillingDuration,
    double EndTemperature
);

public record WastageEntryDto(
    string Item,
    string Session,
    string Reason,
    string Qty,
    string Sign
);

public record IncidentEntryDto(
    string Nature,
    string Action,
    string? CreatedAt
);

public record LogsDto(
    List<DeliveryEntryDto> Deliveries,
    List<CookingEntryDto> Cooking,
    List<WastageEntryDto> Wastage,
    List<IncidentEntryDto> Incidents
);

public record ChecklistResponseDto(
    [property: JsonPropertyName("_id")] string Id,
    string CuratorName,
    string CreatedBy,
    string Date,
    OpeningDto Opening,
    ClosingDto Closing,
    MonitoringDto Monitoring,
    LogsDto Logs
);

public record CreateChecklistDto(
    string CuratorName,
    string Date,
    OpeningDto Opening,
    ClosingDto Closing,
    MonitoringDto Monitoring,
    LogsDto Logs
);