using ApiCep.Models;
using System.Globalization;

namespace ApiCep.Services
{
    public class CepServices
    {
        private readonly HttpClient _httpClient;
        public CepServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CepModel?> SearchCep(string cep)
        {
            var response = await _httpClient.GetAsync($"/ws/{cep}/json/");
            if (!response.IsSuccessStatusCode)
            {
                return null!;
            }

            var data = await response.Content.ReadFromJsonAsync<CepModel>();

            if (data == null && data.Cep == null)
                return null;

            return data;
        }
    }
}
