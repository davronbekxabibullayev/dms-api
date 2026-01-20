using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Contracts.Requests.Patient;
using Dms.Clinic.Contracts.Requests.PatientAddress;
using Dms.Common.Extensions;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Dms.Clinic.Client
{
    public class ClinicClient : IClinicClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ClinicClient> _logger;
        public ClinicClient(HttpClient httpClient, ILogger<ClinicClient> logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger;
        }

        public async Task<PatientModel> CreatePatientAsync(CreatePatientRequest patient)
        {
            _logger.LogInformation("Clinic client request sent");
            var response = await _httpClient.PostAsJsonAsync($"api/patient", patient);
            await response.EnsureSuccessStatusCodeAsync();
            _logger.LogInformation("Clinic client request sent result");

            return await response.Content.ReadFromJsonAsync<PatientModel>();
        }

        public async Task<PatientAddressModel> CreatePatientAddressAsync(CreatePatientAddressRequest address)
        {
            _logger.LogInformation("Clinic client request sent");
            var response = await _httpClient.PostAsJsonAsync($"api/patient-address", address);
            await response.EnsureSuccessStatusCodeAsync();
            _logger.LogInformation("Clinic client request sent result");

            return await response.Content.ReadFromJsonAsync<PatientAddressModel>();
        }

        public async Task<PatientModel> GetPatientAsync(Guid id)
        {
            _logger.LogInformation("Clinic client request sent");
            var response = await _httpClient.GetAsync($"api/patient/{id}");
            await response.EnsureSuccessStatusCodeAsync();
            _logger.LogInformation("Clinic client request sent result");

            return await response.Content.ReadFromJsonAsync<PatientModel>();
        }
    }
}