
using System.Net.Http.Json;
using System.Text.Json;
using OrdenCompras.Data;

namespace OrdenCompras.Data;

public class FirebaseAuthService
{
    private readonly HttpClient _httpClient;

    public string? IdToken { get; private set; }
    public string? RefreshToken { get; private set; }
    public string? UserId { get; private set; }

    public FirebaseAuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> RegistrarAsync(string email, string password)
    {
        var url = $"{FirebaseConfig.AuthBaseUrl}accounts:signUp?key={FirebaseConfig.ApiKey}";

        var response = await _httpClient.PostAsJsonAsync(url, new
        {
            email,
            password,
            returnSecureToken = true
        });

        return await ProcesarRespuestaAuthAsync(response);
    }

    public async Task<bool> IniciarSesionAsync(string email, string password)
    {
        var url = $"{FirebaseConfig.AuthBaseUrl}accounts:signInWithPassword?key={FirebaseConfig.ApiKey}";

        var response = await _httpClient.PostAsJsonAsync(url, new
        {
            email,
            password,
            returnSecureToken = true
        });

        return await ProcesarRespuestaAuthAsync(response);
    }

    public async Task<bool> RenovarTokenAsync()
    {
        if (string.IsNullOrWhiteSpace(RefreshToken))
            return false;

        var url = $"{FirebaseConfig.SecureTokenUrl}token?key={FirebaseConfig.ApiKey}";

        var response = await _httpClient.PostAsJsonAsync(url, new
        {
            grant_type = "refresh_token",
            refresh_token = RefreshToken
        });

        if (!response.IsSuccessStatusCode)
            return false;

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var root = json.RootElement;

        IdToken = root.GetProperty("id_token").GetString();
        RefreshToken = root.GetProperty("refresh_token").GetString();
        UserId = root.GetProperty("user_id").GetString();

        return true;
    }

    public void CerrarSesion()
    {
        IdToken = null;
        RefreshToken = null;
        UserId = null;
    }

    private async Task<bool> ProcesarRespuestaAuthAsync(
        HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Error de Firebase Authentication: {error}");
        }

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var root = json.RootElement;

        IdToken = root.GetProperty("idToken").GetString();
        RefreshToken = root.GetProperty("refreshToken").GetString();
        UserId = root.GetProperty("localId").GetString();

        return true;
    }
}
