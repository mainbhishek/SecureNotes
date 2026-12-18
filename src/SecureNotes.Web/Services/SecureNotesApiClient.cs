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

    public async Task<IReadOnlyList<NoteDto>> GetNotesAsync()
    {
        var response = await _http.GetAsync("api/notes");
        return await ReadAsync<List<NoteDto>>(response);
    }

    public async Task<NoteDto> CreateNoteAsync(NoteFormModel model)
    {
        var response = await _http.PostAsJsonAsync("api/notes", new
        {
            model.Title,
            model.Content
        });
        return await ReadAsync<NoteDto>(response);
    }

    public async Task<NoteDto> UpdateNoteAsync(Guid id, NoteFormModel model)
    {
        var response = await _http.PutAsJsonAsync($"api/notes/{id}", new
        {
            model.Title,
            model.Content
        });
        return await ReadAsync<NoteDto>(response);
    }

    public async Task DeleteNoteAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/notes/{id}");
        await EnsureSuccessAsync(response);
    }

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
                ? "Unauthorized. Please sign out and sign in again."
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