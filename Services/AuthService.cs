using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AuthSeguridad.Models;

namespace AuthSeguridad.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private const string BaseUrl = "https://dummyjson.com";

    public AuthService(HttpClient http)
    {
        _http = http;
    }

    public async Task<LoginResponse> LoginAsync(string username, string password)
    {
        var request = new LoginRequest { Username = username, Password = password };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _http.PostAsync($"{BaseUrl}/auth/login", content);

        if (!response.IsSuccessStatusCode)
        {
            if ((int)response.StatusCode == 400 || (int)response.StatusCode == 401)
                throw new InvalidOperationException("Credenciales incorrectas.");
            throw new HttpRequestException($"Error del servidor: {(int)response.StatusCode}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<LoginResponse>(responseJson)!;
    }

    public async Task<UserProfile> GetProfileAsync(string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Error al obtener perfil: {(int)response.StatusCode}");

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserProfile>(json)!;
    }
}
