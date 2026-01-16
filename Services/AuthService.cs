using Blazored.LocalStorage;
using RestaurantCRM.Client.Models;
using System.Net.Http.Json;

namespace RestaurantCRM.Client.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public event Action? OnAuthStateChanged;

    public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("/auth/api/auth/login", request);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (result != null)
            {
                await _localStorage.SetItemAsync("token", result.Token);
                await _localStorage.SetItemAsync("username", result.Username);
                await _localStorage.SetItemAsync("role", result.Role);
                OnAuthStateChanged?.Invoke();
            }
            return result;
        }

        return null;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("/auth/api/auth/register", new
        {
            Username = request.Username,
            Password = request.Password
        });

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (result != null)
            {
                await _localStorage.SetItemAsync("token", result.Token);
                await _localStorage.SetItemAsync("username", result.Username);
                await _localStorage.SetItemAsync("role", result.Role);
                OnAuthStateChanged?.Invoke();
            }
            return result;
        }

        return null;
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("token");
        await _localStorage.RemoveItemAsync("username");
        await _localStorage.RemoveItemAsync("role");
        OnAuthStateChanged?.Invoke();
    }

    public async Task<string?> GetTokenAsync()
    {
        return await _localStorage.GetItemAsync<string>("token");
    }

    public async Task<string?> GetUsernameAsync()
    {
        return await _localStorage.GetItemAsync<string>("username");
    }

    public async Task<string?> GetRoleAsync()
    {
        return await _localStorage.GetItemAsync<string>("role");
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrEmpty(token);
    }
}
