using BL_UIStudio.Shared.Enums;
using BL_UIStudio.Shared.Models;
using System.Text;

namespace BL_UIStudio.Services
{
    public static class RazorDataRenderer
    {
        public static void Render(
            UiNode node,
            StringBuilder sb,
            string indent,
            string css,
            string styleAttr,
            GenerationContext ctx)
        {
            switch (node.Type)
            {
                case UiComponentType.ChartBar:
                case UiComponentType.ChartDonut:
                    var bars = node.OptionsList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    sb.AppendLine($"{indent}<div class=\"card p-3 mb-3{css}\"{styleAttr}>");
                    if (!string.IsNullOrWhiteSpace(node.Content))
                        sb.AppendLine($"{indent}    <h6 class=\"fw-bold mb-3\">{node.Content}</h6>");
                    foreach (var b in bars)
                    {
                        var parts = b.Split(':');
                        string lbl = parts[0];
                        string val = parts.Length > 1 ? parts[1] : "50";
                        sb.AppendLine($"{indent}    <div class=\"mb-2\"><small>{lbl} ({val}%)</small><div class=\"progress\" style=\"height: 12px;\"><div class=\"progress-bar bg-info\" style=\"width: {val}%;\"></div></div></div>");
                    }
                    sb.AppendLine($"{indent}</div>");
                    break;

                case UiComponentType.Table:
                    string tblProp = string.IsNullOrWhiteSpace(node.BoundPropertyName) ? "TableItems" : GenerationContext.SanitizeIdentifier(node.BoundPropertyName);
                    var tblCols = node.GridColumns.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                    if (!tblCols.Any()) tblCols.Add("Id");
                    ctx.TableModels[tblProp] = tblCols;

                    sb.AppendLine($"{indent}<div class=\"table-responsive{css}\"{styleAttr}><table class=\"table table-hover\">");
                    sb.AppendLine($"{indent}    <thead><tr>{string.Join("", tblCols.Select(c => $"<th>{c}</th>"))}</tr></thead>");
                    sb.AppendLine($"{indent}    <tbody>@foreach (var item in {tblProp}) {{ <tr>{string.Join("", tblCols.Select(c => $"<td>@item.{GenerationContext.SanitizeIdentifier(c)}</td>"))}</tr> }}</tbody>");
                    sb.AppendLine($"{indent}</table></div>");
                    break;

                case UiComponentType.Pagination:
                    string pageProp = ctx.RegisterProperty(node, "int", "1");
                    sb.AppendLine($"{indent}<ul class=\"pagination{css}\">");
                    sb.AppendLine($"{indent}    <li class=\"page-item @({pageProp} <= 1 ? \"disabled\" : \"\")\"><button type=\"button\" class=\"page-link\" @onclick=\"() => {pageProp}--\">Précédent</button></li>");
                    sb.AppendLine($"{indent}    <li class=\"page-item active\"><span class=\"page-link\">@{pageProp}</span></li>");
                    sb.AppendLine($"{indent}    <li class=\"page-item\"><button type=\"button\" class=\"page-link\" @onclick=\"() => {pageProp}++\">Suivant</button></li>");
                    sb.AppendLine($"{indent}</ul>");
                    break;

                case UiComponentType.QuickGrid:
                    ctx.UsesQuickGrid = true;
                    string itemsProp = string.IsNullOrWhiteSpace(node.BoundPropertyName) ? "GridData" : GenerationContext.SanitizeIdentifier(node.BoundPropertyName);
                    var cols = node.GridColumns.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                    if (!cols.Any()) cols.Add("Id");

                    ctx.GridModels[itemsProp] = (cols, node.GridPaginated, node.GridPageSize);

                    string paginationAttr = node.GridPaginated ? $" Pagination=\"@{itemsProp}Pagination\"" : "";
                    string sortableAttr = node.GridSortable ? " Sortable=\"true\"" : "";

                    sb.AppendLine($"{indent}<div class=\"table-responsive{css}\"{styleAttr}>");
                    sb.AppendLine($"{indent}    <QuickGrid Items=\"@{itemsProp}\"{paginationAttr} Class=\"table table-striped table-hover\">");
                    foreach (var col in cols)
                    {
                        sb.AppendLine($"{indent}        <PropertyColumn Property=\"@(p => p.{GenerationContext.SanitizeIdentifier(col)})\" Title=\"{col}\"{sortableAttr} />");
                    }
                    sb.AppendLine($"{indent}    </QuickGrid>");
                    if (node.GridPaginated)
                    {
                        sb.AppendLine($"{indent}    <Paginator State=\"@{itemsProp}Pagination\" />");
                    }
                    sb.AppendLine($"{indent}</div>");
                    break;
            }
        }
    }
}
