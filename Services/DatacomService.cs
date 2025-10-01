using Datacom.Controllers;
using Datacom.Models;
using System.Text.Json;

namespace Datacom.Services
{
    public class DatacomService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<DatacomController> _logger;

        public DatacomService(IHttpClientFactory httpClientFactory, ILogger<DatacomController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<ServiceResponse<DemographicDetails>> GetDetails(string name)
        {
            try
            {
                var agifyClient = _httpClientFactory.CreateClient("Agify");
                var genderClient = _httpClientFactory.CreateClient("Genderize");

                var agifyTask = agifyClient.GetAsync($"?name={name}");
                var genderTask = genderClient.GetAsync($"?name={name}");

                await Task.WhenAll(agifyTask, genderTask);

                var agifyResponse = await agifyTask;
                var genderResponse = await genderTask;

                if (!agifyResponse.IsSuccessStatusCode || !genderResponse.IsSuccessStatusCode)
                {
                    return ServiceResponse<DemographicDetails>.Fail("Failed to retrieve data from one or both services.");
                }

                var agifyResult = await DeserializeAsync<DemographicDetails>(agifyResponse);
                var genderResult = await DeserializeAsync<DemographicDetails>(genderResponse);

                if (agifyResult is { Age: not null } && genderResult?.Gender is not null and not "")
                {
                    return ServiceResponse<DemographicDetails>.Success(new DemographicDetails
                    {
                        Name = name,
                        Age = agifyResult.Age,
                        Gender = genderResult.Gender
                    }, "Data retrieved successfully");
                }

                return ServiceResponse<DemographicDetails>.Fail("One or both services returned incomplete data.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while fetching demographic details. Exception: {ex.Message}");
                return ServiceResponse<DemographicDetails>.Fail($"Exception: {ex.Message}");
            }
        }

        private static async Task<T?> DeserializeAsync<T>(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
    }
}
