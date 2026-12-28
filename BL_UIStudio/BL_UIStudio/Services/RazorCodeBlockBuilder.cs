using System.Text;

namespace BL_UIStudio.Services
{
    public class RazorCodeBlockBuilder
    {
        public string Build(GenerationContext ctx)
        {
            var sb = new StringBuilder();
            sb.AppendLine("@code {");

            // 1. Modèles de formulaires
            foreach (var formModel in ctx.FormModels)
                sb.AppendLine($"    private {formModel}Model {formModel} {{ get; set; }} = new();");

            // 2. Propriétés liées
            foreach (var prop in ctx.Properties)
            {
                string init = string.IsNullOrEmpty(prop.Value.DefaultValue) ? "" : $" = {prop.Value.DefaultValue};";
                sb.AppendLine($"    private {prop.Value.Type} {prop.Key} {{ get; set; }}{init}");
            }

            // 3. États des composants interactifs (Accordions, Tabs, Steppers, Modals, Dropdowns)
            foreach (var acc in ctx.Accordions)
            {
                if (acc.IsExclusive)
                    sb.AppendLine($"    private int _open_acc_{acc.Id} = 0;");
                else
                {
                    sb.AppendLine($"    private HashSet<int> _open_acc_{acc.Id} = new();");
                    sb.AppendLine($"    private void Toggle_acc_{acc.Id}(int index) {{ if (!_open_acc_{acc.Id}.Remove(index)) _open_acc_{acc.Id}.Add(index); }}");
                }
            }
            foreach (var tId in ctx.TabsIds) sb.AppendLine($"    private int _tab_{tId} = 0;");
            foreach (var st in ctx.Steppers) sb.AppendLine($"    private int _step_{st.Id} = 0;");
            foreach (var mId in ctx.ModalIds) sb.AppendLine($"    private bool _modal_{mId} = false;");
            foreach (var dId in ctx.DropdownIds) sb.AppendLine($"    private bool _dd_{dId} = false;");

            // 4. Sources QuickGrid & Table avec données d'exemple réalistes
            foreach (var grid in ctx.GridModels)
            {
                string modelName = $"{grid.Key}Item";
                string sampleItems = BuildSampleItemsCode(modelName, grid.Value.Columns);

                if (!string.IsNullOrEmpty(ctx.SearchPropertyName))
                {
                    string rawListName = $"_all{grid.Key}";
                    sb.AppendLine($"    private List<{modelName}> {rawListName} = {sampleItems};");
                    sb.AppendLine($"    private IQueryable<{modelName}> {grid.Key} => ApplySearchFilter_{grid.Key}();");
                }
                else
                {
                    sb.AppendLine($"    private IQueryable<{modelName}> {grid.Key} = ({sampleItems}).AsQueryable();");
                }

                if (grid.Value.Paginated)
                    sb.AppendLine($"    private PaginationState {grid.Key}Pagination = new() {{ ItemsPerPage = {grid.Value.PageSize} }};");
            }

            foreach (var tbl in ctx.TableModels)
            {
                string modelName = $"{tbl.Key}Item";
                string sampleItems = BuildSampleItemsCode(modelName, tbl.Value);
                sb.AppendLine($"    private List<{modelName}> {tbl.Key} = {sampleItems};");
            }


            // 5. Méthodes de filtrage QuickGrid
            if (!string.IsNullOrEmpty(ctx.SearchPropertyName))
            {
                foreach (var grid in ctx.GridModels)
                {
                    string modelName = $"{grid.Key}Item";
                    string rawListName = $"_all{grid.Key}";
                    var conditions = grid.Value.Columns
                        .Select(c => $"x.{GenerationContext.SanitizeIdentifier(c)}.Contains({ctx.SearchPropertyName}, StringComparison.OrdinalIgnoreCase)");

                    sb.AppendLine($"    private IQueryable<{modelName}> ApplySearchFilter_{grid.Key}()");
                    sb.AppendLine("    {");
                    sb.AppendLine($"        if (string.IsNullOrWhiteSpace({ctx.SearchPropertyName})) return {rawListName}.AsQueryable();");
                    sb.AppendLine($"        return {rawListName}.Where(x => {string.Join(" || ", conditions)}).AsQueryable();");
                    sb.AppendLine("    }");
                    sb.AppendLine();
                }
            }

            // 6. Méthodes d'événements
            foreach (var method in ctx.Methods)
            {
                sb.AppendLine($"    private async Task {method.Key}({method.Value})");
                sb.AppendLine("    {");
                if (method.Key == ctx.SearchMethodName)
                    sb.AppendLine("        await InvokeAsync(StateHasChanged);");
                else
                    sb.AppendLine("        await Task.CompletedTask;");
                sb.AppendLine("    }");
                sb.AppendLine();
            }

            // 7. Classes DTO
            foreach (var formModel in ctx.FormModels)
                sb.AppendLine($"    public class {formModel}Model {{ }}");

            foreach (var grid in ctx.GridModels)
            {
                sb.AppendLine($"    public class {grid.Key}Item");
                sb.AppendLine("    {");
                foreach (var col in grid.Value.Columns)
                    sb.AppendLine($"        public string {GenerationContext.SanitizeIdentifier(col)} {{ get; set; }} = string.Empty;");
                sb.AppendLine("    }");
            }

            foreach (var tbl in ctx.TableModels)
            {
                sb.AppendLine($"    public class {tbl.Key}Item");
                sb.AppendLine("    {");
                foreach (var col in tbl.Value)
                    sb.AppendLine($"        public string {GenerationContext.SanitizeIdentifier(col)} {{ get; set; }} = string.Empty;");
                sb.AppendLine("    }");
            }

            sb.AppendLine("}");
            return sb.ToString();
        }

        private static string BuildSampleItemsCode(string modelName, List<string> columns)
        {
            var sampleRows = new[]
            {
            ("1", "Alice Dupont", "alice.dupont@exemple.be", "Admin"),
            ("2", "Lucas Peeters", "lucas.peeters@exemple.be", "Éditeur"),
            ("3", "Chloé Martin", "chloe.martin@exemple.be", "Utilisateur"),
            ("4", "Noah Janssens", "noah.janssens@exemple.be", "Modérateur"),
            ("5", "Emma Laurent", "emma.laurent@exemple.be", "Utilisateur")
        };

            var items = new List<string>();
            foreach (var (id, nom, email, role) in sampleRows)
            {
                var props = new List<string>();
                for (int i = 0; i < columns.Count; i++)
                {
                    string propName = GenerationContext.SanitizeIdentifier(columns[i]);
                    string val = i switch
                    {
                        0 => id,
                        1 => nom,
                        2 => email,
                        3 => role,
                        _ => $"{columns[i].Trim()} {id}"
                    };
                    props.Add($"{propName} = \"{val}\"");
                }
                items.Add($"new {modelName} {{ {string.Join(", ", props)} }}");
            }

            return $"new List<{modelName}> {{ {string.Join(", ", items)} }}";
        }

    }
}
