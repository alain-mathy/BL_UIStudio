using BL_UIStudio.Shared.Enums;
using BL_UIStudio.Shared.Models;
using System.Text;

namespace BL_UIStudio.Services
{
    public static class RazorNavigationRenderer
    {
        public static void Render(
            RazorHtmlRenderer parent,
            UiNode node,
            StringBuilder sb,
            int indentLevel,
            string indent,
            string css,
            string styleAttr,
            GenerationContext ctx)
        {
            string shortId = node.Id.ToString("N");

            switch (node.Type)
            {
                case UiComponentType.Accordion:
                    var accItems = node.Children.Where(c => c.Type == UiComponentType.AccordionItem).ToList();
                    ctx.Accordions.Add((shortId, node.IsExclusive, accItems.Count));
                    sb.AppendLine($"{indent}<div class=\"accordion{css}\" id=\"acc_{shortId}\"{styleAttr}>");
                    for (int i = 0; i < accItems.Count; i++)
                    {
                        string isOpen = node.IsExclusive ? $"_open_acc_{shortId} == {i}" : $"_open_acc_{shortId}.Contains({i})";
                        string toggle = node.IsExclusive ? $"() => _open_acc_{shortId} = (_open_acc_{shortId} == {i} ? -1 : {i})" : $"() => Toggle_acc_{shortId}({i})";
                        sb.AppendLine($"{indent}    <div class=\"accordion-item\">");
                        sb.AppendLine($"{indent}        <h2 class=\"accordion-header\">");
                        sb.AppendLine($"{indent}            <button class=\"accordion-button @({isOpen} ? \"\" : \"collapsed\")\" type=\"button\" @onclick=\"{toggle}\">{accItems[i].Content}</button>");
                        sb.AppendLine($"{indent}        </h2>");
                        sb.AppendLine($"{indent}        @if ({isOpen})");
                        sb.AppendLine($"{indent}        {{");
                        sb.AppendLine($"{indent}            <div class=\"accordion-collapse collapse show\"><div class=\"accordion-body\">");
                        foreach (var child in accItems[i].Children)
                            parent.RenderNode(child, sb, indentLevel + 4, ctx);
                        sb.AppendLine($"{indent}            </div></div>");
                        sb.AppendLine($"{indent}        }}");
                        sb.AppendLine($"{indent}    </div>");
                    }
                    sb.AppendLine($"{indent}</div>");
                    break;

                case UiComponentType.Tabs:
                    var tabs = node.Children.Where(c => c.Type == UiComponentType.TabItem).ToList();
                    ctx.TabsIds.Add(shortId);
                    sb.AppendLine($"{indent}<ul class=\"nav nav-tabs mb-3{css}\"{styleAttr}>");
                    for (int i = 0; i < tabs.Count; i++)
                    {
                        sb.AppendLine($"{indent}    <li class=\"nav-item\">");
                        sb.AppendLine($"{indent}        <button type=\"button\" class=\"nav-link @(_tab_{shortId} == {i} ? \"active\" : \"\")\" @onclick=\"() => _tab_{shortId} = {i}\">{tabs[i].Content}</button>");
                        sb.AppendLine($"{indent}    </li>");
                    }
                    sb.AppendLine($"{indent}</ul>");
                    for (int i = 0; i < tabs.Count; i++)
                    {
                        sb.AppendLine($"{indent}@if (_tab_{shortId} == {i})");
                        sb.AppendLine($"{indent}{{");
                        foreach (var child in tabs[i].Children)
                            parent.RenderNode(child, sb, indentLevel + 1, ctx);
                        sb.AppendLine($"{indent}}}");
                    }
                    break;

                case UiComponentType.Stepper:
                    var steps = node.Children.Where(c => c.Type == UiComponentType.StepItem).ToList();
                    ctx.Steppers.Add((shortId, steps.Count));
                    sb.AppendLine($"{indent}<div class=\"card{css}\"{styleAttr}><div class=\"card-body\">");
                    sb.AppendLine($"{indent}    <div class=\"d-flex justify-content-between mb-3\">");
                    for (int i = 0; i < steps.Count; i++)
                        sb.AppendLine($"{indent}        <span class=\"badge @(_step_{shortId} >= {i} ? \"bg-primary\" : \"bg-secondary\")\">{steps[i].Content}</span>");
                    sb.AppendLine($"{indent}    </div>");
                    for (int i = 0; i < steps.Count; i++)
                    {
                        sb.AppendLine($"{indent}    @if (_step_{shortId} == {i})");
                        sb.AppendLine($"{indent}    {{");
                        foreach (var child in steps[i].Children)
                            parent.RenderNode(child, sb, indentLevel + 2, ctx);
                        sb.AppendLine($"{indent}    }}");
                    }
                    sb.AppendLine($"{indent}    <div class=\"d-flex justify-content-between mt-3\">");
                    sb.AppendLine($"{indent}        <button type=\"button\" class=\"btn btn-outline-secondary\" disabled=\"@(_step_{shortId} == 0)\" @onclick=\"() => _step_{shortId}--\">Précédent</button>");
                    sb.AppendLine($"{indent}        <button type=\"button\" class=\"btn btn-primary\" disabled=\"@(_step_{shortId} >= {Math.Max(0, steps.Count - 1)})\" @onclick=\"() => _step_{shortId}++\">Suivant</button>");
                    sb.AppendLine($"{indent}    </div>");
                    sb.AppendLine($"{indent}</div></div>");
                    break;

                case UiComponentType.Modal:
                    ctx.ModalIds.Add(shortId);
                    sb.AppendLine($"{indent}<button type=\"button\" class=\"btn btn-primary\" @onclick=\"() => _modal_{shortId} = true\">Ouvrir : {node.Content}</button>");
                    sb.AppendLine($"{indent}@if (_modal_{shortId})");
                    sb.AppendLine($"{indent}{{");
                    sb.AppendLine($"{indent}    <div class=\"modal fade show d-block\" style=\"background-color: rgba(0,0,0,0.5);\">");
                    sb.AppendLine($"{indent}        <div class=\"modal-dialog\"><div class=\"modal-content\">");
                    sb.AppendLine($"{indent}            <div class=\"modal-header\"><h5 class=\"modal-title\">{node.Content}</h5><button type=\"button\" class=\"btn-close\" @onclick=\"() => _modal_{shortId} = false\"></button></div>");
                    sb.AppendLine($"{indent}            <div class=\"modal-body\">");
                    foreach (var child in node.Children)
                        parent.RenderNode(child, sb, indentLevel + 4, ctx);
                    sb.AppendLine($"{indent}            </div>");
                    sb.AppendLine($"{indent}            <div class=\"modal-footer\"><button type=\"button\" class=\"btn btn-secondary\" @onclick=\"() => _modal_{shortId} = false\">Fermer</button></div>");
                    sb.AppendLine($"{indent}        </div></div>");
                    sb.AppendLine($"{indent}    </div>");
                    sb.AppendLine($"{indent}}}");
                    break;

                case UiComponentType.DropdownMenu:
                    ctx.DropdownIds.Add(shortId);
                    var ddOpts = node.OptionsList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    sb.AppendLine($"{indent}<div class=\"dropdown mb-3{css}\">");
                    sb.AppendLine($"{indent}    <button class=\"btn btn-secondary dropdown-toggle\" type=\"button\" @onclick=\"() => _dd_{shortId} = !_dd_{shortId}\">{node.Content}</button>");
                    sb.AppendLine($"{indent}    @if (_dd_{shortId})");
                    sb.AppendLine($"{indent}    {{");
                    sb.AppendLine($"{indent}        <ul class=\"dropdown-menu show\">");
                    foreach (var opt in ddOpts)
                        sb.AppendLine($"{indent}            <li><button type=\"button\" class=\"dropdown-item\" @onclick=\"() => _dd_{shortId} = false\">{opt}</button></li>");
                    sb.AppendLine($"{indent}        </ul>");
                    sb.AppendLine($"{indent}    }}");
                    sb.AppendLine($"{indent}</div>");
                    break;
            }
        }
    }
}
