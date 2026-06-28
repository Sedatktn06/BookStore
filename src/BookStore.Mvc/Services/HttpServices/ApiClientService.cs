namespace BookStore.Mvc.Services.HttpServices;

public sealed class ApiClientService : IApiClientService
{
    private readonly HttpClient _httpClient;

    public ApiClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<TResponse?> DeleteAsync<TResponse>(string endpoint, CancellationToken cancellationToken = default)
    {
        var httpResponse = await _httpClient.DeleteAsync(endpoint, cancellationToken);

        return await ReadResponseAsync<TResponse>(httpResponse, cancellationToken);
    }

    public async Task<TResponse?> GetAsync<TResponse>(string endpoint, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<TResponse>(endpoint, cancellationToken);
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest request, CancellationToken cancellationToken = default)
    {
        var httpResponse = await _httpClient.PostAsJsonAsync(endpoint, request, cancellationToken);

        return await ReadResponseAsync<TResponse>(httpResponse, cancellationToken);
    }

    public async Task<TResponse?> PutAsync<TRequest, TResponse>(string endpoint, TRequest request, CancellationToken cancellationToken = default)
    {
        var httpResponse = await _httpClient.PutAsJsonAsync(endpoint, request, cancellationToken);

        return await ReadResponseAsync<TResponse>(httpResponse, cancellationToken);
    }

    private static async Task<TResponse?> ReadResponseAsync<TResponse>(
        HttpResponseMessage httpResponse,
        CancellationToken cancellationToken = default)
    {
        if (!httpResponse.IsSuccessStatusCode)
        {
            return default;
        }

        return await httpResponse.Content.ReadFromJsonAsync<TResponse>(
            cancellationToken: cancellationToken);
    }
}
