using BL_UIStudio.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_UIStudio.Shared.Interfaces
{
    public interface IRazorCodeGenerator
    {
        Task<string> GenerateRazorFileAsync(IEnumerable<UiNode> rootNodes, string componentName = "GeneratedPage");
    }
}
