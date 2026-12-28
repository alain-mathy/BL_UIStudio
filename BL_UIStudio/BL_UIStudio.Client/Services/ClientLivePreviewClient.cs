using BL_UIStudio.Shared.DTOs;
using BL_UIStudio.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_UIStudio.Client.Services
{
    public class ClientLivePreviewClient : ILivePreviewClient
    {
        private readonly HttpClient _http;

        public ClientLivePreviewClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<Guid> PreparePreviewAsync(string razorCode)
        {
            var response = await _http.PostAsJsonAsync("api/livepreview/prepare", new ReverseEngineerRequest(razorCode));
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Guid>();
        }
    }
}
