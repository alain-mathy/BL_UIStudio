using BL_UIStudio.Shared.Interfaces;
using BL_UIStudio.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_UIStudio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CodeGeneratorController : ControllerBase
    {
        private readonly IRazorCodeGenerator _generator;

        public CodeGeneratorController(IRazorCodeGenerator generator)
        {
            _generator = generator;
        }

        [HttpPost("generate")]
        public async Task<ActionResult<string>> Generate([FromBody] List<UiNode>? rootNodes)
        {
            if (rootNodes is null || !rootNodes.Any())
            {
                return Ok("// Aucun composant reçu par le serveur");
            }

            var code = await _generator.GenerateRazorFileAsync(rootNodes);
            return Ok(code);
        }
    }
}
