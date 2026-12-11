using MiAppRobusta.Models;
using System.Net;
using System.Text.Json;

namespace MiAppRobusta.Servicios;

public class ServicioApi
{
    private readonly HttpClient _http;

    public ServicioApi(HttpClient http) => _http = http;

    public record ResultadoApi(bool Exito, Post? Datos, string? MensajeError,
                               bool EsErrorServidor, int? CodigoEstado);

    public async Task<ResultadoApi> ObtenerAsync(string ruta)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            return new ResultadoApi(false, null,
                "Sin conexión a internet. Verifique su red.", false, null);
        }

        try
        {
            var respuesta = await _http.GetAsync(ruta);

            if (!respuesta.IsSuccessStatusCode)
            {
                return new ResultadoApi(false, null,
                    $"El servidor respondió con un error (código {(int)respuesta.StatusCode}).",
                    true, (int)respuesta.StatusCode);
            }

            var contenido = await respuesta.Content.ReadAsStringAsync();

            var post = JsonSerializer.Deserialize<Post>(contenido);

            return new ResultadoApi(true, post, null, false, 200);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            return new ResultadoApi(false, null,
                "El servidor tardó demasiado en responder. Intente de nuevo.", false, null);
        }
        catch (HttpRequestException)
        {
            return new ResultadoApi(false, null,
                "No se pudo conectar al servidor. Revise su red o intente más tarde.", false, null);
        }
        catch (Exception ex)
        {
            return new ResultadoApi(false, null,
                $"Error inesperado: {ex.Message}", false, null);
        }
    }
}
