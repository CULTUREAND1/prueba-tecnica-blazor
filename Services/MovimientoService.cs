using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using blazorapp;

namespace blazorapp.Services;

/// <summary>
/// Proporciona acceso a los movimientos obtenidos desde la API REST.
/// </summary>
public class MovimientoService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MovimientoService> _logger;

    public MovimientoService(HttpClient httpClient,
                             IConfiguration configuration,
                             ILogger<MovimientoService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene la lista de movimientos desde la API configurada.
    /// </summary>
    public async Task<List<Movimiento>> ObtenerMovimientosAsync()
    {
        var baseUrl = _configuration["ApiSettings:BaseUrl"];
        var endpoint = _configuration["ApiSettings:Endpoint"];
        var token = _configuration["ApiSettings:Token"];

        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(endpoint))
        {
            throw new InvalidOperationException("La configuración de la API no está completa.");
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var url = $"{baseUrl}{endpoint}";

        try
        {
            using var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("La solicitud a la API falló con status {StatusCode}.", response.StatusCode);

                if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
                {
                    throw new UnauthorizedAccessException("No tiene autorización para consultar la API.");
                }

                throw new HttpRequestException($"Error al consultar la API. Código: {(int)response.StatusCode}.");
            }

            if (response.Content is null)
            {
                return new List<Movimiento>();
            }

            var movimientos = await response.Content.ReadFromJsonAsync<List<Movimiento>>();
            return movimientos ?? new List<Movimiento>();
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "La solicitud a la API excedió el tiempo de espera.");
            throw new TimeoutException("La solicitud a la API tardó demasiado.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de red al consultar la API.");
            throw;
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Error inesperado al consultar la API.");
            throw;
        }
    }
}