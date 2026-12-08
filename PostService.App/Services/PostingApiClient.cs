using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using PostService.Dtos;

namespace PostService.App.Services;

/// <summary>Помилка валідації, яку повернув сервер (HTTP 400, ValidationProblem).</summary>
public class ServerValidationException : Exception
{
    public Dictionary<string, string[]> Errors { get; }

    public ServerValidationException(Dictionary<string, string[]> errors)
        : base(string.Join(Environment.NewLine, errors.SelectMany(e => e.Value)))
    {
        Errors = errors;
    }
}

/// <summary>Клієнт REST API PostService.</summary>
public class PostingApiClient
{
    private static readonly HttpClient Http = new() { BaseAddress = new Uri("http://localhost:5211/") };

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<List<PostingGetDto>> GetListAsync() =>
        await Http.GetFromJsonAsync<List<PostingGetDto>>("postings", Json) ?? new List<PostingGetDto>();

    public async Task<PostingGetDto?> GetAsync(int id)
    {
        var response = await Http.GetAsync($"postings/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        await EnsureSuccess(response);
        return await response.Content.ReadFromJsonAsync<PostingGetDto>(Json);
    }

    public async Task<PostingGetDto?> CreateAsync(PostingPostDto dto)
    {
        var response = await Http.PostAsJsonAsync("postings", dto, Json);
        await EnsureSuccess(response);
        return await response.Content.ReadFromJsonAsync<PostingGetDto>(Json);
    }

    public async Task<PostingGetDto?> UpdateAsync(PostingPutDto dto)
    {
        var response = await Http.PutAsJsonAsync($"postings/{dto.Id}", dto, Json);
        await EnsureSuccess(response);
        return await response.Content.ReadFromJsonAsync<PostingGetDto>(Json);
    }

    public async Task DeleteAsync(int id)
    {
        var response = await Http.DeleteAsync($"postings/{id}");
        await EnsureSuccess(response);
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>(Json);
            throw new ServerValidationException(problem?.Errors ?? new() { [""] = ["Сервер відхилив дані."] });
        }
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new InvalidOperationException("Запис не знайдено на сервері (можливо, його вже видалено).");

        throw new InvalidOperationException($"Помилка сервера: HTTP {(int)response.StatusCode}.");
    }

    private class ValidationProblem
    {
        [JsonPropertyName("errors")]
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
