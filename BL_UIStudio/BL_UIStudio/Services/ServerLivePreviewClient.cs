using BL_UIStudio.Shared.Interfaces;

namespace BL_UIStudio.Services
{
    public class ServerLivePreviewClient : ILivePreviewClient
    {
        private readonly LivePreviewService _previewService;

        public ServerLivePreviewClient(LivePreviewService previewService)
        {
            _previewService = previewService;
        }

        public Task<Guid> PreparePreviewAsync(string razorCode)
        {
            var id = _previewService.StorePreviewCode(razorCode);
            return Task.FromResult(id);
        }
    }
}
