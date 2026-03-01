namespace SohoTavern.Api.Models.DTOs;

public record UpdateUserDto(string? Name, string? Email, string? Password, string? Role);