using System.Text.Json.Serialization;

namespace SohoTavern.Api.Models.DTOs;

public record UserResponseDto(
    [property: JsonPropertyName("_id")] string Id,
    string Name,
    string Email,
    string Role
);

public static class UserResponseDtoExtensions
{
    public static UserResponseDto ToUserResponseDto(this User user) => new(user.Id.ToString(), user.Name, user.Email, user.Role.ToString().ToLowerInvariant());

}