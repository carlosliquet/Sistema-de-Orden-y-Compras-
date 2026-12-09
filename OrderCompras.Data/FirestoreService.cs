
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using OrdenCompras.Data;
using OrdenCompras.Data;

namespace OrdenCompras.Data;

public class FirestoreService
{
    private readonly HttpClient _httpClient;
    private readonly FirebaseAuthService _auth;

    public FirestoreService(
        HttpClient httpClient,
        FirebaseAuthService auth)
    {
        _httpClient = httpClient;
        _auth = auth;
    }

    private void ConfigurarToken()
    {
        if (string.IsNullOrWhiteSpace(_auth.IdToken))
            throw new InvalidOperationException(
                "No hay una sesión de Firebase activa.");

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _auth.IdToken);
    }

    public async Task<List<T>> ObtenerTodosAsync<T>(string coleccion)
        where T : new()
    {
        ConfigurarToken();

        var url = FirebaseConfig.FirestoreDocumentsUrl + coleccion;
        var response = await _httpClient.GetAsync(url);

        await ValidarRespuestaAsync(response);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var resultado = new List<T>();

        if (json.RootElement.TryGetProperty("documents", out var documents))
        {
            foreach (var document in documents.EnumerateArray())
                resultado.Add(FirestoreMapper.FromFirestore<T>(document));
        }

        return resultado;
    }

    public async Task<T?> ObtenerPorIdAsync<T>(
        string coleccion,
        string id)
        where T : new()
    {
        ConfigurarToken();

        var url = $"{FirebaseConfig.FirestoreDocumentsUrl}{coleccion}/{Uri.EscapeDataString(id)}";
        var response = await _httpClient.GetAsync(url);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return default;

        await ValidarRespuestaAsync(response);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        return FirestoreMapper.FromFirestore<T>(json.RootElement);
    }

    public async Task<string> CrearAsync<T>(
        string coleccion,
        T entity,
        string? id = null)
    {
        ConfigurarToken();

        var url = FirebaseConfig.FirestoreDocumentsUrl + coleccion;

        if (!string.IsNullOrWhiteSpace(id))
            url += $"?documentId={Uri.EscapeDataString(id)}";

        var body = FirestoreMapper.ToFirestore(entity);
        var content = new StringContent(
            body.ToJsonString(),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync(url, content);
        await ValidarRespuestaAsync(response);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var name = json.RootElement.GetProperty("name").GetString()!;
        return name.Split('/').Last();
    }

    public async Task ActualizarAsync<T>(
        string coleccion,
        string id,
        T entity)
    {
        ConfigurarToken();

        var url = $"{FirebaseConfig.FirestoreDocumentsUrl}{coleccion}/{Uri.EscapeDataString(id)}";

        var body = FirestoreMapper.ToFirestore(entity);
        var content = new StringContent(
            body["fields"]!.ToJsonString(),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PatchAsync(url, content);
        await ValidarRespuestaAsync(response);
    }

    public async Task EliminarAsync(string coleccion, string id)
    {
        ConfigurarToken();

        var url = $"{FirebaseConfig.FirestoreDocumentsUrl}{coleccion}/{Uri.EscapeDataString(id)}";
        var response = await _httpClient.DeleteAsync(url);

        await ValidarRespuestaAsync(response);
    }

    private static async Task ValidarRespuestaAsync(
        HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Error de Firestore: {error}");
        }
    }
}
