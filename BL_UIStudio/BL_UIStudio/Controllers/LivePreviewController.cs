using BL_UIStudio.Services;
using BL_UIStudio.Shared.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_UIStudio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivePreviewController : ControllerBase
    {
        private readonly LivePreviewService _previewService;

        public LivePreviewController(LivePreviewService previewService)
        {
            _previewService = previewService;
        }

        [HttpPost("prepare")]
        public ActionResult<Guid> PreparePreview([FromBody] ReverseEngineerRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RazorCode))
                return BadRequest("Code Razor vide.");

            var previewId = _previewService.StorePreviewCode(request.RazorCode);
            return Ok(previewId);
        }
    }
}
