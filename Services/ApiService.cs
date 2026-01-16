using Blazored.LocalStorage;
using RestaurantCRM.Client.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RestaurantCRM.Client.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public ApiService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    private async Task SetAuthHeaderAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("token");
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    // RESERVATIONS - FULL CRUD

    public async Task<List<Reservation>> GetReservationsAsync()
    {
        await SetAuthHeaderAsync();
        var result = await _httpClient.GetFromJsonAsync<List<Reservation>>("/api/reservations");
        return result ?? new List<Reservation>();
    }

    public async Task<Reservation?> GetReservationAsync(int id)
    {
        await SetAuthHeaderAsync();
        return await _httpClient.GetFromJsonAsync<Reservation>($"/api/reservations/{id}");
    }

    public async Task<Reservation?> CreateReservationAsync(Reservation reservation)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PostAsJsonAsync("/api/reservations", new
        {
            CustomerName = reservation.CustomerName,
            CustomerEmail = reservation.CustomerEmail,
            CustomerPhone = reservation.CustomerPhone,
            ReservationDate = reservation.ReservationDate,
            ReservationTime = reservation.ReservationTime.ToString(@"hh\:mm"),
            NumberOfGuests = reservation.NumberOfGuests,
            TableNumber = reservation.TableNumber,
            Notes = reservation.Notes
        });

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<Reservation>();
        }
        return null;
    }

    public async Task<Reservation?> UpdateReservationAsync(Reservation reservation)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.PutAsJsonAsync($"/api/reservations/{reservation.Id}", new
        {
            CustomerName = reservation.CustomerName,
            CustomerEmail = reservation.CustomerEmail,
            CustomerPhone = reservation.CustomerPhone,
            ReservationDate = reservation.ReservationDate,
            ReservationTime = reservation.ReservationTime.ToString(@"hh\:mm"),
            NumberOfGuests = reservation.NumberOfGuests,
            TableNumber = reservation.TableNumber,
            Notes = reservation.Notes,
            Status = reservation.Status
        });

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<Reservation>();
        }
        return null;
    }

    public async Task<bool> DeleteReservationAsync(int id)
    {
        await SetAuthHeaderAsync();
        var response = await _httpClient.DeleteAsync($"/api/reservations/{id}");
        return response.IsSuccessStatusCode;
    }

    // LOGS

    public async Task<List<LogEntry>> GetLogsAsync()
    {
        await SetAuthHeaderAsync();
        try
        {
            var result = await _httpClient.GetFromJsonAsync<List<LogEntry>>("/logs/api/logs");
            return result ?? new List<LogEntry>();
        }
        catch
        {
            return new List<LogEntry>();
        }
    }
}
