using Microsoft.AspNetCore.Authorization;
using PicPaySimplificado.Models.Responses.Authorize;
using PicPaySimplificado.Service.Interface;
using System.Text.Json;

namespace PicPaySimplificado.Service
{
    public class AuthorizeService : IAuthorizeService
    {
        private readonly HttpClient _httpClient;

        public AuthorizeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> AuthorizeAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("https://util.devi.tools/api/v2/authorize");

                if (!response.IsSuccessStatusCode)
                    return false;

                var content = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var authResponse = JsonSerializer.Deserialize<AuthorizationResponse>(content, options);

                return authResponse?.Data?.Authorization ?? false;

            } catch (Exception ex)
            {
                return false;
            }
        }
    }
}
