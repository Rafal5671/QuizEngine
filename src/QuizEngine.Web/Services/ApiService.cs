using System.Net.Http.Json;
using Microsoft.JSInterop;
using QuizEngine.Web.Models;

namespace QuizEngine.Web.Services;

public class ApiService(HttpClient http, JwtAuthStateProvider authProvider)
{
    private async Task SetAuthHeader()
    {
        var token = await authProvider.GetTokenAsync();
        http.DefaultRequestHeaders.Authorization = token is null
            ? null
            : new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest req) =>
        await http.PostAsJsonAsync("/api/auth/register", req)
            .ContinueWith(t => t.Result.Content.ReadFromJsonAsync<AuthResponse>()).Unwrap();

    public async Task<AuthResponse?> LoginAsync(LoginRequest req) =>
        await http.PostAsJsonAsync("/api/auth/login", req)
            .ContinueWith(t => t.Result.Content.ReadFromJsonAsync<AuthResponse>()).Unwrap();

    public async Task<PagedResult<QuizSummary>?> GetQuizzesAsync(int page = 1, int pageSize = 10, string? search = null)
    {
        await SetAuthHeader();
        var url = $"/api/quizzes?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(search)) url += $"&search={Uri.EscapeDataString(search)}";
        return await http.GetFromJsonAsync<PagedResult<QuizSummary>>(url);
    }

    public async Task<QuizDetail?> GetQuizAsync(Guid id)
    {
        await SetAuthHeader();
        return await http.GetFromJsonAsync<QuizDetail>($"/api/quizzes/{id}");
    }

    public async Task<Guid?> CreateQuizAsync(CreateQuizRequest req)
    {
        await SetAuthHeader();
        var resp = await http.PostAsJsonAsync("/api/quizzes", req);
        if (!resp.IsSuccessStatusCode) return null;
        var result = await resp.Content.ReadFromJsonAsync<IdResponse>();
        return result?.Id;
    }

    public async Task<bool> PublishQuizAsync(Guid id)
    {
        await SetAuthHeader();
        var resp = await http.PostAsync($"/api/quizzes/{id}/publish", null);
        return resp.IsSuccessStatusCode;
    }
    public async Task<StartAttemptResponse?> StartAttemptAsync(Guid quizId)
    {
        await SetAuthHeader();
        var resp = await http.PostAsync($"/api/attempts/start/{quizId}", null);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<StartAttemptResponse>();
    }

    public async Task<AttemptResult?> SubmitAttemptAsync(Guid attemptId, SubmitAttemptRequest req)
    {
        await SetAuthHeader();
        var resp = await http.PostAsJsonAsync($"/api/attempts/{attemptId}/submit", req);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<AttemptResult>();
    }
    public string GetCertificateDownloadUrl(Guid certId) => $"/api/certificates/{certId}/download";
    public async Task<PagedResult<LeaderboardEntry>?> GetLeaderboardAsync(Guid quizId, int page = 1, int pageSize = 20)
    {
        await SetAuthHeader();
        return await http.GetFromJsonAsync<PagedResult<LeaderboardEntry>>(
            $"/api/attempts/leaderboard/{quizId}?page={page}&pageSize={pageSize}");
    }
    public async Task DownloadCertificateAsync(Guid certId, IJSRuntime js)
    {
        await SetAuthHeader();
        var response = await http.GetAsync($"/api/certificates/{certId}/download");
        if (!response.IsSuccessStatusCode) return;

        var bytes = await response.Content.ReadAsByteArrayAsync();
        var base64 = Convert.ToBase64String(bytes);

        await js.InvokeVoidAsync("downloadFileFromBase64", base64, $"certyfikat-{certId}.pdf", "application/pdf");
    }

    private record IdResponse(Guid Id);

    public async Task<QuizEditDto?> GetQuizForEditAsync(Guid id)
    {
        var response = await http.GetAsync($"api/quizzes/{id}/edit");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<QuizEditDto>();
    }

    public async Task<bool> UpdateQuizAsync(Guid id, CreateQuizRequest request)
    {
        var response = await http.PutAsJsonAsync($"api/quizzes/{id}", request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteQuizAsync(Guid id)
    {
        await SetAuthHeader();
        var resp = await http.DeleteAsync($"api/quizzes/{id}");
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> SaveDraftAsync(Guid id, UpdateQuizRequest request)
    {
        await SetAuthHeader();
        var resp = await http.PutAsJsonAsync($"api/quizzes/{id}/draft", request);
        return resp.IsSuccessStatusCode;
    }

}

