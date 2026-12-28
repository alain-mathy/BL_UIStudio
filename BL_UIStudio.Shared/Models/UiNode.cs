using BL_UIStudio.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_UIStudio.Shared.Models
{
    public class UiNode
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public UiComponentType Type { get; set; }

        // Contenu & Apparence Bootstrap
        public string Content { get; set; } = string.Empty;
        public string CssClass { get; set; } = string.Empty;
        public string InlineStyle { get; set; } = string.Empty;
        public string Placeholder { get; set; } = string.Empty;

        // Sous-types et variantes HTML / Bootstrap
        public string InputSubType { get; set; } = "text";      // "text", "email", "password", "tel", "url"
        public string HeadingLevel { get; set; } = "h3";        // "h1" à "h6"
        public bool IsSwitch { get; set; } = false;             // InputCheckbox en mode form-switch
        public bool IsSubmitButton { get; set; } = false;       // Button type="submit" vs "button"
        public bool IsRequired { get; set; } = false;           // Génère [Required] et ValidationMessage
        public bool IsExclusive { get; set; } = true;           // Accordion : mode FAQ exclusif vs multiple

        // Valeurs numériques & Grilles
        public int ColumnSize { get; set; } = 12;               // 1 à 12
        public int ProgressValue { get; set; } = 60;            // 0 à 100 pour ProgressBar

        // Liaison C# (@bind-Value, @onclick, Model, Items)
        public string? BoundPropertyName { get; set; }
        public string? EventHandlerName { get; set; }

        // Listes et Colonnes (séparées par des virgules)
        public string OptionsList { get; set; } = "Option 1,Option 2,Option 3";
        public string GridColumns { get; set; } = "Id,Nom,Email,Role";

        // Options QuickGrid
        public bool GridSortable { get; set; } = true;
        public bool GridPaginated { get; set; } = true;
        public int GridPageSize { get; set; } = 10;

        // Arbre récursif
        public List<UiNode> Children { get; set; } = new();

        public bool IsContainer => Type is UiComponentType.Row
            or UiComponentType.Column
            or UiComponentType.Card
            or UiComponentType.Form
            or UiComponentType.Accordion
            or UiComponentType.AccordionItem
            or UiComponentType.Tabs
            or UiComponentType.TabItem
            or UiComponentType.Stepper
            or UiComponentType.StepItem
            or UiComponentType.Modal;
    }
}
