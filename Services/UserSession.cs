using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace EventEase.Services;

/// <summary>Per-user state. Saved to encrypted session storage so it survives a page reload.</summary>
public class UserSession(ProtectedSessionStorage storage)
{
    private const string Key = "eventease-session";
    private bool _loaded;

    public record State(string FullName, string Email, List<int> EventIds);

    public State Current { get; private set; } = new("", "", []);

    public event Action? Changed;

    public async Task LoadAsync()
    {
        if (_loaded) return;
        try
        {
            var result = await storage.GetAsync<State>(Key);
            if (result is { Success: true, Value: not null }) Current = result.Value;
        }
        catch (System.Security.Cryptography.CryptographicException)
        {
            await storage.DeleteAsync(Key); // saved by an earlier server key; start fresh
        }
        _loaded = true;
        Changed?.Invoke();
    }

    public async Task RememberRegistrationAsync(string fullName, string email, int eventId)
    {
        await LoadAsync();
        var ids = Current.EventIds.Append(eventId).Distinct().ToList();
        Current = new State(fullName, email, ids);
        await storage.SetAsync(Key, Current);
        Changed?.Invoke();
    }
}
