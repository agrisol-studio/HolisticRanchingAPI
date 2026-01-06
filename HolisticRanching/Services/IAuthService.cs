namespace HolisticRanching.Services;

public interface IAuthService
{
    Task<(string Token, DateTime ExpiresAt)?> LoginAsync(string username, string password);
    Task<bool> LogoutAsync(string token);
    Task<bool> ValidateTokenAsync(string token);
}
