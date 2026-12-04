using System.Net;
using TransactionService.DTOs;

namespace TransactionService.Services;

public interface IAccountClient
{
    /// <summary>Retourne le compte, ou null s'il n'existe pas (404).</summary>
    /// <exception cref="ServiceIndisponibleException">Account éteint, trop lent ou en erreur.</exception>
    Task<CompteDto?> GetCompteAsync(Guid id);
}

// HttpClient typé : appel synchrone vers le service Account
public class AccountClient : IAccountClient
{
    private readonly HttpClient _http;
    public AccountClient(HttpClient http) => _http = http;

    public async Task<CompteDto?> GetCompteAsync(Guid id)
    {
        try
        {
            var r = await _http.GetAsync($"/api/comptes/{id}");
            if (r.StatusCode == HttpStatusCode.NotFound) return null;
            r.EnsureSuccessStatusCode();                       // 5xx => HttpRequestException
            return await r.Content.ReadFromJsonAsync<CompteDto>();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // service éteint, refus de connexion ou Timeout dépassé
            throw new ServiceIndisponibleException("Account", ex);
        }
    }
}
