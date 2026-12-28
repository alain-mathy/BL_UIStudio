using BL_UIStudio.Shared.Models;

namespace BL_UIStudio.Services
{
    public class GenerationContext
    {
        public Dictionary<string, (string Type, string DefaultValue)> Properties { get; } = new();
        public Dictionary<string, string> Methods { get; } = new();
        public Dictionary<string, (List<string> Columns, bool Paginated, int PageSize)> GridModels { get; } = new();
        public Dictionary<string, List<string>> TableModels { get; } = new();
        public HashSet<string> FormModels { get; } = new();

        public List<(string Id, bool IsExclusive, int ItemCount)> Accordions { get; } = new();
        public List<string> TabsIds { get; } = new();
        public List<(string Id, int StepCount)> Steppers { get; } = new();
        public List<string> ModalIds { get; } = new();
        public List<string> DropdownIds { get; } = new();

        public bool UsesQuickGrid { get; set; }
        public bool UsesDataAnnotations { get; set; }
        public string? SearchPropertyName { get; set; }
        public string? SearchMethodName { get; set; }

        public string RegisterProperty(UiNode node, string csharpType, string defaultValue = "")
        {
            string name = string.IsNullOrWhiteSpace(node.BoundPropertyName)
                ? $"Prop_{node.Id.ToString("N")[..6]}"
                : SanitizeIdentifier(node.BoundPropertyName);

            Properties.TryAdd(name, (csharpType, defaultValue));
            return name;
        }

        public static string SanitizeIdentifier(string raw)
        {
            var chars = raw.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray();
            string result = new string(chars);
            if (string.IsNullOrEmpty(result) || char.IsDigit(result[0]))
                return "Item_" + result;
            return result;
        }
    }
}
