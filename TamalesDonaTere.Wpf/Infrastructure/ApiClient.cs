using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace TamalesDonaTere.Wpf.Infrastructure;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(string baseUrl)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public async Task<T> GetAsync<T>(string url)
    {
        var respuesta = await _http.GetAsync(url);
        await Validar(respuesta);
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }

    public async Task<T> PostAsync<T>(string url, object cuerpo)
    {
        var respuesta = await _http.PostAsJsonAsync(url, cuerpo);
        await Validar(respuesta);
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }

    public async Task<T> PutAsync<T>(string url, object cuerpo)
    {
        var respuesta = await _http.PutAsJsonAsync(url, cuerpo);
        await Validar(respuesta);
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }

    public async Task DeleteAsync(string url)
    {
        var respuesta = await _http.DeleteAsync(url);
        await Validar(respuesta);
    }


    private static async Task Validar(HttpResponseMessage respuesta)
    {
        if (respuesta.IsSuccessStatusCode) return;

        var mensaje = respuesta.StatusCode == HttpStatusCode.NotFound
            ? "No se encontró el registro solicitado."
            : $"Error {(int)respuesta.StatusCode} al comunicarse con la API.";

        try
        {
            var cuerpo = await respuesta.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(cuerpo))
            {
                using var documento = JsonDocument.Parse(cuerpo);
                var raiz = documento.RootElement;

                if (raiz.ValueKind == JsonValueKind.Array)
                {
                    var errores = raiz.EnumerateArray()
                        .Where(e => e.ValueKind == JsonValueKind.String)
                        .Select(e => e.GetString())
                        .ToList();

                    if (errores.Count > 0)
                        mensaje = string.Join(". ", errores);
                }
                else if (raiz.ValueKind == JsonValueKind.Object &&
                         raiz.TryGetProperty("title", out var titulo) &&
                         titulo.ValueKind == JsonValueKind.String)
                {
                    mensaje = titulo.GetString() ?? mensaje;
                }
            }
        }
        catch
        {
           
        }

        throw new ApiException(mensaje);
    }
}
