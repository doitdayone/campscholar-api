using Core.Enums;

namespace Core.Clients
{
    public interface ICampscholarClientFactory
    {
        HttpClient CreateHttpClient(InternalClient clientName);
    }
}
