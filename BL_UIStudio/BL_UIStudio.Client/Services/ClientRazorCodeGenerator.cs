using BL_UIStudio.Shared.Interfaces;
using BL_UIStudio.Shared.Models;
using System.Net.Http.Json;

namespace BL_UIStudio.Client.Services
{
    public class ClientRazorCodeGenerator : IRazorCodeGenerator
    {
        private readonly HttpClient _http;

        public ClientRazorCodeGenerator(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> GenerateRazorFileAsync(IEnumerable<UiNode> rootNodes, string componentName = "GeneratedPage")
        {
            var response = await _http.PostAsJsonAsync("api/codegenerator/generate", rootNodes);
            if (!response.IsSuccessStatusCode)
            {
                return $"// Erreur serveur ({response.StatusCode}) lors de la génération.";
            }

            return await response.Content.ReadAsStringAsync();
        }
    }
}
