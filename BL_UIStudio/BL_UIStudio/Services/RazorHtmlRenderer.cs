using BL_UIStudio.Shared.Enums;
using BL_UIStudio.Shared.Models;
using System.Reflection.Emit;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace BL_UIStudio.Services
{
    public class RazorHtmlRenderer
    {
        public void RenderNode(UiNode node, StringBuilder sb, int indentLevel, GenerationContext ctx)
        {
            string indent = new string(' ', (indentLevel + 1) * 4);
            string css = string.IsNullOrWhiteSpace(node.CssClass) ? "" : $" {node.CssClass.Trim()}";
            string styleAttr = string.IsNullOrWhiteSpace(node.InlineStyle) ? "" : $" style=\"{node.InlineStyle.Trim()}\"";

            switch (node.Type)
            {
                case UiComponentType.Row:
                case UiComponentType.Column:
                case UiComponentType.Card:
                case UiComponentType.Form:
                    RenderContainer(node, sb, indentLevel, indent, styleAttr, ctx);
                    break;

                case UiComponentType.Heading:
                case UiComponentType.Text:
                case UiComponentType.Badge:
                case UiComponentType.Alert:
                case UiComponentType.Divider:
                case UiComponentType.ProgressBar:
                case UiComponentType.Toast:
                    RenderDisplayElement(node, sb, indent, css, styleAttr);
                    break;

                case UiComponentType.InputText:
                case UiComponentType.InputTextArea:
                case UiComponentType.InputInt:
                case UiComponentType.InputDecimal:
                case UiComponentType.InputDate:
                case UiComponentType.InputTime:
                case UiComponentType.InputDateTime:
                case UiComponentType.InputCheckbox:
                case UiComponentType.InputSelect:
                case UiComponentType.InputRadioGroup:
                case UiComponentType.InputFile:
                case UiComponentType.SearchBox:
                    RenderInputControl(node, sb, indent, css, ctx);
                    break;

                case UiComponentType.Button:
                    RenderButton(node, sb, indent, ctx);
                    break;

                case UiComponentType.Accordion:
                case UiComponentType.Tabs:
                case UiComponentType.Stepper:
                case UiComponentType.Modal:
                case UiComponentType.DropdownMenu:
                    RazorNavigationRenderer.Render(this, node, sb, indentLevel, indent, css, styleAttr, ctx);
                    break;

                case UiComponentType.ChartBar:
                case UiComponentType.ChartDonut:
                case UiComponentType.Table:
                case UiComponentType.Pagination:
                case UiComponentType.QuickGrid:
                    RazorDataRenderer.Render(node, sb, indent, css, styleAttr, ctx);
                    break;
            }
        }

        private void RenderContainer(UiNode node, StringBuilder sb, int indentLevel, string indent, string styleAttr, GenerationContext ctx)
        {
            switch (node.Type)
            {
                case UiComponentType.Row:
                    string rowCss = CleanDuplicatePrefix(node.CssClass, "row");
                    sb.AppendLine($"{indent}<div class=\"{("row " + rowCss).Trim()}\"{styleAttr}>");
                    foreach (var child in node.Children) RenderNode(child, sb, indentLevel + 1, ctx);
                    sb.AppendLine($"{indent}</div>");
                    break;

                case UiComponentType.Column:
                    string colPrefix = $"col-md-{node.ColumnSize}";
                    string colCss = CleanDuplicatePrefix(node.CssClass, colPrefix);
                    sb.AppendLine($"{indent}<div class=\"{(colPrefix + " " + colCss).Trim()}\"{styleAttr}>");
                    foreach (var child in node.Children) RenderNode(child, sb, indentLevel + 1, ctx);
                    sb.AppendLine($"{indent}</div>");
                    break;

                case UiComponentType.Card:
                    string cardCss = CleanDuplicatePrefix(node.CssClass, "card");
                    sb.AppendLine($"{indent}<div class=\"{("card " + cardCss).Trim()}\"{styleAttr}>");
                    if (!string.IsNullOrWhiteSpace(node.Content))
                        sb.AppendLine($"{indent}    <div class=\"card-header\">{node.Content}</div>");
                    sb.AppendLine($"{indent}    <div class=\"card-body\">");
                    foreach (var child in node.Children) RenderNode(child, sb, indentLevel + 2, ctx);
                    sb.AppendLine($"{indent}    </div>");
                    sb.AppendLine($"{indent}</div>");
                    break;

                case UiComponentType.Form:
                    ctx.UsesDataAnnotations = true;
                    string modelVar = string.IsNullOrWhiteSpace(node.BoundPropertyName) ? "FormModel" : GenerationContext.SanitizeIdentifier(node.BoundPropertyName);
                    string submitMethod = string.IsNullOrWhiteSpace(node.EventHandlerName) ? "HandleValidSubmit" : GenerationContext.SanitizeIdentifier(node.EventHandlerName);
                    ctx.FormModels.Add(modelVar);
                    ctx.Methods.TryAdd(submitMethod, "");

                    sb.AppendLine($"{indent}<EditForm Model=\"@{modelVar}\" OnValidSubmit=\"@{submitMethod}\" class=\"{node.CssClass.Trim()}\"{styleAttr}>");
                    sb.AppendLine($"{indent}    <DataAnnotationsValidator />");
                    sb.AppendLine($"{indent}    <ValidationSummary class=\"alert alert-danger\" />");
                    foreach (var child in node.Children) RenderNode(child, sb, indentLevel + 1, ctx);
                    sb.AppendLine($"{indent}</EditForm>");
                    break;
            }
        }

        private static void RenderDisplayElement(UiNode node, StringBuilder sb, string indent, string css, string styleAttr)
        {
            switch (node.Type)
            {
                case UiComponentType.Heading:
                    string tagH = node.HeadingLevel is "h1" or "h2" or "h3" or "h4" or "h5" or "h6" ? node.HeadingLevel : "h3";
                    string hClass = string.IsNullOrWhiteSpace(node.CssClass) ? "mb-3" : node.CssClass.Trim();
                    sb.AppendLine($"{indent}<{tagH} class=\"{hClass}\"{styleAttr}>{EscapeRazorText(node.Content)}</{tagH}>");
                    break;
                case UiComponentType.Text:
                    sb.AppendLine($"{indent}<p class=\"{node.CssClass.Trim()}\"{styleAttr}>{EscapeRazorText(node.Content)}</p>");
                    break;
                case UiComponentType.Badge:
                    string badgeCss = node.CssClass.Contains("bg-") ? $"badge {node.CssClass.Trim()}" : $"badge bg-secondary {node.CssClass.Trim()}".Trim();
                    sb.AppendLine($"{indent}<span class=\"{badgeCss}\"{styleAttr}>{EscapeRazorText(node.Content)}</span>");
                    break;
                case UiComponentType.Alert:
                    string alertCss = node.CssClass.Contains("alert-") ? $"alert {node.CssClass.Trim()}" : $"alert alert-info {node.CssClass.Trim()}".Trim();
                    sb.AppendLine($"{indent}<div class=\"{alertCss}\" role=\"alert\"{styleAttr}>{EscapeRazorText(node.Content)}</div>");
                    break;
                case UiComponentType.Divider:
                    sb.AppendLine($"{indent}<hr class=\"{node.CssClass.Trim()}\"{styleAttr} />");
                    break;
                case UiComponentType.ProgressBar:
                    string barColor = node.CssClass.Contains("bg-") ? node.CssClass.Trim() : $"bg-primary {node.CssClass.Trim()}".Trim();
                    sb.AppendLine($"{indent}<div class=\"progress mb-3\"{styleAttr}>");
                    sb.AppendLine($"{indent}    <div class=\"progress-bar {barColor}\" role=\"progressbar\" style=\"width: {node.ProgressValue}%;\">{node.ProgressValue}%</div>");
                    sb.AppendLine($"{indent}</div>");
                    break;
                case UiComponentType.Toast:
                    sb.AppendLine($"{indent}<div class=\"toast show mb-3{css}\" role=\"alert\"{styleAttr}>");
                    sb.AppendLine($"{indent}    <div class=\"toast-header\"><strong class=\"me-auto\">Notification</strong></div>");
                    sb.AppendLine($"{indent}    <div class=\"toast-body\">{node.Content}</div>");
                    sb.AppendLine($"{indent}</div>");
                    break;
            }
        }

        private static void RenderInputControl(UiNode node, StringBuilder sb, string indent, string css, GenerationContext ctx)
        {
            switch (node.Type)
            {
                case UiComponentType.InputText:
                    string strProp = ctx.RegisterProperty(node, "string", "string.Empty");
                    string typeAttr = node.InputSubType is "email" or "password" or "tel" or "url" ? $" type=\"{node.InputSubType}\"" : "";
                    WrapField(sb, indent, node, $"<InputText{typeAttr} class=\"form-control{css}\" @bind-Value=\"{strProp}\" placeholder=\"{node.Placeholder}\" />", strProp);
                    break;

                case UiComponentType.InputTextArea:
                    string areaProp = ctx.RegisterProperty(node, "string", "string.Empty");
                    WrapField(sb, indent, node, $"<InputTextArea class=\"form-control{css}\" @bind-Value=\"{areaProp}\" placeholder=\"{node.Placeholder}\" rows=\"3\" />", areaProp);
                    break;

                case UiComponentType.InputInt:
                    string intProp = ctx.RegisterProperty(node, "int");
                    WrapField(sb, indent, node, $"<InputNumber class=\"form-control{css}\" @bind-Value=\"{intProp}\" placeholder=\"{node.Placeholder}\" />", intProp);
                    break;

                case UiComponentType.InputDecimal:
                    string decProp = ctx.RegisterProperty(node, "decimal");
                    WrapField(sb, indent, node, $"<InputNumber class=\"form-control{css}\" @bind-Value=\"{decProp}\" placeholder=\"{node.Placeholder}\" />", decProp);
                    break;

                case UiComponentType.InputDate:
                    string dateProp = ctx.RegisterProperty(node, "DateOnly", "DateOnly.FromDateTime(DateTime.Today)");
                    WrapField(sb, indent, node, $"<InputDate class=\"form-control{css}\" @bind-Value=\"{dateProp}\" />", dateProp);
                    break;

                case UiComponentType.InputTime:
                    string timeProp = ctx.RegisterProperty(node, "TimeOnly", "new(10, 0)");
                    WrapField(sb, indent, node, $"<InputDate Type=\"InputDateType.Time\" class=\"form-control{css}\" @bind-Value=\"{timeProp}\" />", timeProp);
                    break;

                case UiComponentType.InputDateTime:
                    string dtProp = ctx.RegisterProperty(node, "DateTime", "DateTime.Now");
                    WrapField(sb, indent, node, $"<InputDate Type=\"InputDateType.DateTimeLocal\" class=\"form-control{css}\" @bind-Value=\"{dtProp}\" />", dtProp);
                    break;

                case UiComponentType.InputCheckbox:
                    string boolProp = ctx.RegisterProperty(node, "bool");
                    string switchClass = node.IsSwitch ? " form-switch" : "";
                    sb.AppendLine($"{indent}<div class=\"form-check{switchClass} mb-3{css}\">");
                    sb.AppendLine($"{indent}    <InputCheckbox class=\"form-check-input\" @bind-Value=\"{boolProp}\" id=\"chk_{node.Id:N}\" />");
                    sb.AppendLine($"{indent}    <label class=\"form-check-label\" for=\"chk_{node.Id:N}\">{node.Content}</label>");
                    sb.AppendLine($"{indent}</div>");
                    break;
                case UiComponentType.InputSelect:
                    string selectProp = ctx.RegisterProperty(node, "string", "string.Empty");
                    var opts = node.OptionsList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    sb.AppendLine($"{indent}<div class=\"mb-3\">");
                    if (!string.IsNullOrWhiteSpace(node.Content))
                        sb.AppendLine($"{indent}    <label class=\"form-label\">{node.Content}</label>");
                    sb.AppendLine($"{indent}    <InputSelect class=\"form-select{css}\" @bind-Value=\"{selectProp}\">");
                    sb.AppendLine($"{indent}        <option value=\"\">-- Sélectionner --</option>");
                    foreach (var opt in opts)
                        sb.AppendLine($"{indent}        <option value=\"{opt}\">{opt}</option>");
                    sb.AppendLine($"{indent}    </InputSelect>");
                    sb.AppendLine($"{indent}</div>");
                    break;
                case UiComponentType.InputRadioGroup:
                    string radioProp = ctx.RegisterProperty(node, "string", "string.Empty");
                    var radioOpts = node.OptionsList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    sb.AppendLine($"{indent}<div class=\"mb-3\">");
                    if (!string.IsNullOrWhiteSpace(node.Content))
                        sb.AppendLine($"{indent}    <label class=\"form-label d-block\">{node.Content}</label>");
                    sb.AppendLine($"{indent}    <InputRadioGroup @bind-Value=\"{radioProp}\">");
                    foreach (var opt in radioOpts)
                    {
                        sb.AppendLine($"{indent}        <div class=\"form-check form-check-inline\">");
                        sb.AppendLine($"{indent}            <InputRadio class=\"form-check-input\" Value=\"@(\"{opt}\")\" />");
                        sb.AppendLine($"{indent}            <label class=\"form-check-label\">{opt}</label>");
                        sb.AppendLine($"{indent}        </div>");
                    }
                    sb.AppendLine($"{indent}    </InputRadioGroup>");
                    sb.AppendLine($"{indent}</div>");
                    break;
                case UiComponentType.InputFile:
                    string fileMethod = string.IsNullOrWhiteSpace(node.EventHandlerName) ? "HandleFile" : GenerationContext.SanitizeIdentifier(node.EventHandlerName);
                    ctx.Methods[fileMethod] = "InputFileChangeEventArgs e";
                    WrapField(sb, indent, node, $"<InputFile OnChange=\"{fileMethod}\" class=\"form-control{css}\" />");
                    break;
                case UiComponentType.SearchBox:
                    string searchProp = ctx.RegisterProperty(node, "string", "string.Empty");
                    ctx.SearchPropertyName = searchProp;
                    string btnLabel = string.IsNullOrWhiteSpace(node.Content) ? "Search" : node.Content;
                    string cleanMethod = string.IsNullOrWhiteSpace(node.EventHandlerName) ? "OnSearchClick" : GenerationContext.SanitizeIdentifier(node.EventHandlerName);
                    ctx.SearchMethodName = cleanMethod;
                    ctx.Methods.TryAdd(cleanMethod, "");
                    sb.AppendLine($"{indent}<div class=\"input-group mb-3{css}\">");
                    sb.AppendLine($"{indent}    <input type=\"search\" class=\"form-control\" placeholder=\"{node.Placeholder}\" @bind=\"{searchProp}\" @bind:event=\"oninput\" />");
                    sb.AppendLine($"{indent}    <button type=\"button\" class=\"btn btn-outline-primary d-inline-flex align-items-center gap-2\" @onclick=\"{cleanMethod}\">");
                    sb.AppendLine($"{indent}        <svg xmlns=\"http://www.w3.org/2000/svg\" width=\"16\" height=\"16\" fill=\"currentColor\" viewBox=\"0 0 16 16\">");
                    sb.AppendLine($"{indent}            <path d=\"M11.742 10.344a6.5 6.5 0 1 0-1.397 1.398h-.001q.044.06.098.115l3.85 3.85a1 1 0 0 0 1.415-1.414l-3.85-3.85a1 1 0 0 0-.115-.1zM12 6.5a5.5 5.5 0 1 1-11 0 5.5 5.5 0 0 1 11 0\"/>");
                    sb.AppendLine($"{indent}        </svg>");
                    sb.AppendLine($"{indent}        {btnLabel}");
                    sb.AppendLine($"{indent}    </button>");
                    sb.AppendLine($"{indent}</div>");
                    break;
            }
        }
        private static void RenderButton(UiNode node, StringBuilder sb, string indent, GenerationContext ctx)
        {
            string rawCss = CleanDuplicatePrefix(node.CssClass, "btn");
            string btnCss = string.IsNullOrWhiteSpace(rawCss)
            ? "btn btn-primary"
            : rawCss.Contains("btn-") ? $"btn {rawCss}" : $"btn btn-primary {rawCss}";
            string btnType = node.IsSubmitButton ? "submit" : "button";
            string onClickAttr = "";
            if (!node.IsSubmitButton && !string.IsNullOrWhiteSpace(node.EventHandlerName))
            {
                string cleanMethod = GenerationContext.SanitizeIdentifier(node.EventHandlerName);
                ctx.Methods.TryAdd(cleanMethod, "");
                onClickAttr = $" @onclick=\"{cleanMethod}\"";
            }
            sb.AppendLine($"{indent}<button type=\"{btnType}\" class=\"{btnCss}\"{onClickAttr}>{EscapeRazorText(node.Content)}</button>");
        }
        private static void WrapField(StringBuilder sb, string indent, UiNode node, string controlHtml, string? propName = null)
        {
            sb.AppendLine($"{indent}<div class=\"mb-3\">");
            if (!string.IsNullOrWhiteSpace(node.Content))
                sb.AppendLine($"{indent}    <label class=\"form-label\">{node.Content}</label>");
            sb.AppendLine($"{indent}    {controlHtml}");
            if (node.IsRequired && !string.IsNullOrEmpty(propName))
                sb.AppendLine($"{indent}    <ValidationMessage For=\"@(() => {propName})\" class=\"text-danger\" />");
            sb.AppendLine($"{indent}</div>");
        }
        public static string CleanDuplicatePrefix(string cssClass, string prefixToRemove)
        {
            if (string.IsNullOrWhiteSpace(cssClass)) return string.Empty;
            var tokens = cssClass.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !t.Equals(prefixToRemove, StringComparison.OrdinalIgnoreCase));
            return string.Join(" ", tokens);
        }

        private static string EscapeRazorText(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return System.Text.RegularExpressions.Regex.Replace(text, @"(?<!@)@(?!@)", "@@");
        }

    }
}
