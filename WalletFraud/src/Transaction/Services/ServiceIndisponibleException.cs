namespace TransactionService.Services;

public class ServiceIndisponibleException : Exception
{
    public string Service { get; }

    public ServiceIndisponibleException(string service, Exception? inner = null)
        : base($"Le service {service} est indisponible.", inner)
        => Service = service;
}
