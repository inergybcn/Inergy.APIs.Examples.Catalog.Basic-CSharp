using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

if (Environment.GetEnvironmentVariable("API_AUTH_URL") == null ||
    Environment.GetEnvironmentVariable("API_CATALOG_URL") == null ||
    Environment.GetEnvironmentVariable("API_EMAIL") == null ||
    Environment.GetEnvironmentVariable("API_PASSWORD") == null)
{

    FindEnv.LoadEnv();
}

var authUrl = Environment.GetEnvironmentVariable("API_AUTH_URL");
var dataUrl = Environment.GetEnvironmentVariable("API_CATALOG_URL");
var email = Environment.GetEnvironmentVariable("API_EMAIL");
var password = Environment.GetEnvironmentVariable("API_PASSWORD");

int project = 795; // Cambia este ID según tu proyecto

if (authUrl is null || dataUrl is null || email is null || password is null)
{
    Console.WriteLine("❌ Faltan variables de entorno. Revisa el archivo .env");
    return;
}

using var http = new HttpClient();

try
{
    var token = await GetTokenAsync(authUrl, email, password);
    if (!string.IsNullOrEmpty(token))
    {
        await GetDataAsync(project, dataUrl, token);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error inesperado: {ex.Message}");
}

// --- Métodos ---

async Task<string?> GetTokenAsync(string url, string email, string password)
{
    var payload = JsonSerializer.Serialize(new { email, password });
    var content = new StringContent(payload, Encoding.UTF8, "application/json");

    var response = await http.PostAsync(url + "/account/login", content);

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"❌ Error al autenticar ({(int)response.StatusCode}): {await response.Content.ReadAsStringAsync()}");
        return null;
    }

    var json = await response.Content.ReadAsStringAsync();
    using var doc = JsonDocument.Parse(json);
    var token = doc.RootElement.GetProperty("token").GetString();

    Console.WriteLine("✅ Token obtenido correctamente.");
    return token;
}

async Task GetDataAsync(int idProject, string url, string token)
{
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

    var response = await http.GetAsync(url + $"/project/{idProject}/contracts");
    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"❌ Error al obtener datos ({(int)response.StatusCode}): {await response.Content.ReadAsStringAsync()}");
        return;
    }

    var json = await response.Content.ReadAsStringAsync();
    Console.WriteLine("✅ Datos obtenidos:");
    Console.WriteLine(json);
}
