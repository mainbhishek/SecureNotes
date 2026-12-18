using System.Net.Http.Json;
using System.Text.Json;
using SecureNotes.Web.Models;

namespace SecureNotes.Web.Services;

public sealed class SecureNotesApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;

    public SecureNotesApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterFormModel model)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", new
        {
            model.Email,
            model.Password,
            model.DisplayName
        });
        return await ReadAsync<AuthResponseDto>(response);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginFormModel model)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", new
        {
            model.Email,
            model.Password
        });
        return await ReadAsync<AuthResponseDto>(response);
    }

    public async Task<IReadOnlyList<NoteDto>> GetNotesAsync(bool includeArchived = false, string? search = null)
    {
        var url = $"api/notes?includeArchived={includeArchived.ToString().ToLowerInvariant()}";
        if (!string.IsNullOrWhiteSpace(search))
        {
            url += $"&q={Uri.EscapeDataString(search)}";
        }

        var response = await _http.GetAsync(url);
        return await ReadAsync<List<NoteDto>>(response);
    }

    public async Task<NoteDto> CreateNoteAsync(NoteFormModel model)
    {
        var response = await _http.PostAsJsonAsync("api/notes", new
        {
            model.Title,
            model.Content,
            model.Tags,
            model.IsPinned,
            ReminderAtUtc = ToUtc(model.ReminderLocal)
        });
        return await ReadAsync<NoteDto>(response);
    }

    public async Task<NoteDto> UpdateNoteAsync(Guid id, NoteFormModel model)
    {
        var response = await _http.PutAsJsonAsync($"api/notes/{id}", new
        {
            model.Title,
            model.Content,
            model.Tags,
            model.IsPinned,
            model.IsArchived,
            ReminderAtUtc = ToUtc(model.ReminderLocal)
        });
        return await ReadAsync<NoteDto>(response);
    }

    public async Task DeleteNoteAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/notes/{id}");
        await EnsureSuccessAsync(response);
    }

    public async Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync()
    {
        var response = await _http.GetAsync("api/notifications");
        return await ReadAsync<List<NotificationDto>>(response);
    }

    public async Task<int> GetUnreadCountAsync()
    {
        var response = await _http.GetAsync("api/notifications/unread-count");
        var dto = await ReadAsync<UnreadCountDto>(response);
        return dto.Count;
    }

    public async Task MarkNotificationReadAsync(Guid id)
    {
        var response = await _http.PostAsync($"api/notifications/{id}/read", null);
        await EnsureSuccessAsync(response);
    }

    public async Task MarkAllNotificationsReadAsync()
    {
        var response = await _http.PostAsync("api/notifications/read-all", null);
        await EnsureSuccessAsync(response);
    }

    public async Task<IReadOnlyList<RetroBoardDto>> GetRetrosAsync()
    {
        var response = await _http.GetAsync("api/retros");
        return await ReadAsync<List<RetroBoardDto>>(response);
    }

    public async Task<RetroBoardDto> CreateRetroAsync(string title)
    {
        var response = await _http.PostAsJsonAsync("api/retros", new { Title = title });
        return await ReadAsync<RetroBoardDto>(response);
    }

    public async Task<RetroBoardDto> GetRetroByCodeAsync(string code)
    {
        var response = await _http.GetAsync($"api/retros/code/{Uri.EscapeDataString(code)}");
        return await ReadAsync<RetroBoardDto>(response);
    }

    public async Task<RetroBoardDto> LockRetroAsync(string code)
    {
        var response = await _http.PostAsync($"api/retros/code/{Uri.EscapeDataString(code)}/lock", null);
        return await ReadAsync<RetroBoardDto>(response);
    }

    private static DateTime? ToUtc(DateTime? local)
        => local.HasValue
            ? DateTime.SpecifyKind(local.Value, DateTimeKind.Local).ToUniversalTime()
            : null;

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        await EnsureSuccessAsync(response);
        var payload = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        return payload ?? throw new InvalidOperationException("Empty API response.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync();
        var message = TryExtractError(body);
        if (string.IsNullOrWhiteSpace(message))
        {
            message = (int)response.StatusCode == 401
                ? "Your session is no longer valid. Please sign out and sign in again."
                : $"Request failed ({(int)response.StatusCode}).";
        }

        throw new ApiClientException(message, (int)response.StatusCode);
    }

    private static string? TryExtractError(string body)
    {
        try
        {
            var error = JsonSerializer.Deserialize<ApiErrorDto>(body, JsonOptions);
            if (!string.IsNullOrWhiteSpace(error?.Error))
            {
                return error.Error;
            }

            if (error?.Errors is { Count: > 0 })
            {
                return string.Join(" ", error.Errors.SelectMany(x => x.Value));
            }

            return error?.Title;
        }
        catch
        {
            return null;
        }
    }
}

public sealed class ApiClientException : Exception
{
    public ApiClientException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}