namespace HolisticRanching.Services;

public class AuthService : IAuthService
{
    private readonly Dictionary<string, DateTime> _activeSessions = new();
    private readonly object _lock = new();

    public Task<(string Token, DateTime ExpiresAt)?> LoginAsync(string username, string password)
    {
        if (username == "admin" && password == "admin")
        {
            lock (_lock)
            {
                var token = Guid.NewGuid().ToString();
                var expiresAt = DateTime.UtcNow.AddHours(24);
                _activeSessions[token] = expiresAt;
                
                return Task.FromResult<(string Token, DateTime ExpiresAt)?>(((token, expiresAt)));
            }
        }

        return Task.FromResult<(string Token, DateTime ExpiresAt)?>(null);
    }

    public Task<bool> LogoutAsync(string token)
    {
        lock (_lock)
        {
            return Task.FromResult(_activeSessions.Remove(token));
        }
    }

    public Task<bool> ValidateTokenAsync(string token)
    {
        lock (_lock)
        {
            if (_activeSessions.TryGetValue(token, out var expiresAt))
            {
                if (expiresAt > DateTime.UtcNow)
                {
                    return Task.FromResult(true);
                }
                
                _activeSessions.Remove(token);
            }

            return Task.FromResult(false);
        }
    }
}
