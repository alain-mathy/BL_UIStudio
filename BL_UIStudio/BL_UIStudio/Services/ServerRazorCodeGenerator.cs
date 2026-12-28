using BL_UIStudio.Shared.Interfaces;
using BL_UIStudio.Shared.Models;
using System.Text;

namespace BL_UIStudio.Services
{
    public class ServerRazorCodeGenerator : IRazorCodeGenerator
    {
        private readonly RazorHtmlRenderer _htmlRenderer = new();
        private readonly RazorCodeBlockBuilder _codeBuilder = new();

        public Task<string> GenerateRazorFileAsync(IEnumerable<UiNode> rootNodes, string componentName = "GeneratedPage")
        {
            var context = new GenerationContext();
            var htmlBuilder = new StringBuilder();

            foreach (var node in rootNodes)
            {
                _htmlRenderer.RenderNode(node, htmlBuilder, 0, context);
            }

            var finalFile = new StringBuilder();

            if (context.UsesDataAnnotations)
                finalFile.AppendLine("@using System.ComponentModel.DataAnnotations");
            if (context.UsesQuickGrid)
                finalFile.AppendLine("@using Microsoft.AspNetCore.Components.QuickGrid");
            if (context.UsesDataAnnotations || context.UsesQuickGrid)
                finalFile.AppendLine();

            finalFile.AppendLine("<div class=\"container py-4\">");
            finalFile.Append(htmlBuilder);
            finalFile.AppendLine("</div>");
            finalFile.AppendLine();
            finalFile.Append(_codeBuilder.Build(context));

            return Task.FromResult(finalFile.ToString());
        }
    }
}
