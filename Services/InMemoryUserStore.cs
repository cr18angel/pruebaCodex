using System.Collections.Concurrent;
using PruebaCodex.AuthApi.Models;

namespace PruebaCodex.AuthApi.Services;

public sealed class InMemoryUserStore
{
    private readonly ConcurrentDictionary<string, User> _usersByEmail = new(StringComparer.OrdinalIgnoreCase);

    public bool TryCreateUser(string email, string password, out User? user)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        user = new User
        {
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        return _usersByEmail.TryAdd(normalizedEmail, user);
    }

    public User? FindByEmail(string email)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return _usersByEmail.TryGetValue(normalizedEmail, out var user) ? user : null;
    }
}
