using BL_UIStudio.Shared.Models;

namespace BL_UIStudio.Client.Services
{
    public class StudioStateService
    {
        public List<UiNode> RootNodes { get; private set; } = new();
        public UiNode? SelectedNode { get; private set; }
        public event Action? OnChange;

        public void SelectNode(UiNode? node)
        {
            SelectedNode = node;
            NotifyStateChanged();
        }

        public void AddComponent(UiNode newNode)
        {
            // Si un conteneur est sélectionné, on ajoute à l'intérieur, sinon à la racine
            if (SelectedNode is { IsContainer: true })
                SelectedNode.Children.Add(newNode);
            else
                RootNodes.Add(newNode);

            SelectedNode = newNode;
            NotifyStateChanged();
        }

        public void RemoveNode(Guid id)
        {
            RemoveRecursive(RootNodes, id);
            if (SelectedNode?.Id == id) SelectedNode = null;
            NotifyStateChanged();
        }

        public void LoadTree(List<UiNode> nodes)
        {
            RootNodes = nodes;
            SelectedNode = null;
            NotifyStateChanged();
        }

        public void NotifyStateChanged() => OnChange?.Invoke();

        private static bool RemoveRecursive(List<UiNode> list, Guid id)
        {
            var item = list.FirstOrDefault(x => x.Id == id);
            if (item != null) return list.Remove(item);

            foreach (var node in list)
            {
                if (RemoveRecursive(node.Children, id)) return true;
            }
            return false;
        }
    }
}
