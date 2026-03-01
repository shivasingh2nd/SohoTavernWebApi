using SohoTavern.Api.Models;

namespace SohoTavern.Api.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}