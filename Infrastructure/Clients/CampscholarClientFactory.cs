using Core.Clients;
using Core.Enums;
using Infrastructure.Commons;
using Microsoft.Extensions.Options;

namespace Infrastructure.Clients
{
    public class CampscholarClientFactory : ICampscholarClientFactory
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly InternalClientConfig _clientOptions;

        public CampscholarClientFactory(IHttpClientFactory clientFactory, IOptions<InternalClientConfig> clientOptions)
        {
            _httpClientFactory = clientFactory;
            _clientOptions = clientOptions.Value;
        }

        public HttpClient CreateHttpClient(InternalClient clientName)
        {
            HttpClient httpClient = _httpClientFactory.CreateClient(clientName.ToString());

            if (clientName == InternalClient.GenerateTestCase)
            {
                httpClient.BaseAddress = new Uri(_clientOptions.GenerateTestCaseApiOptions.ApiBaseUrl);
            }
            else if (clientName == InternalClient.GradeSubmission)
            {
                httpClient.BaseAddress = new Uri(_clientOptions.GradeSubmissionApiOptions.ApiBaseUrl);
            }
            else if (clientName == InternalClient.GradeSQLSubmission)
            {
                httpClient.BaseAddress = new Uri(_clientOptions.GradeSQLSubmissionApiOptions.ApiBaseUrl);
            }
            else
            {
                throw new Exception($"Can not create HTTP client with client name: {clientName.ToString()}");
            }

            return httpClient;
        }
    }
}
