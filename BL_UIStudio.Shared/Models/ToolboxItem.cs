using BL_UIStudio.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_UIStudio.Shared.Models
{
    public record ToolboxItem(string Category, string Label, string Icon, Func<UiNode> Factory)
    {
        public static List<ToolboxItem> GetDefaultCatalog() =>
        [
            // --- 1. MISE EN PAGE & CONTENEURS ---
            new("Mise en page", "Ligne (2 Colonnes)", "bi-layout-three-columns", () => new UiNode
            {
                Type = UiComponentType.Row,
                Children =
                [
                    new UiNode { Type = UiComponentType.Column, ColumnSize = 6 },
                    new UiNode { Type = UiComponentType.Column, ColumnSize = 6 }
                ]
            }),
            new("Mise en page", "Colonne (Col)", "bi-columns", () => new UiNode { Type = UiComponentType.Column, ColumnSize = 6 }),
            new("Mise en page", "Carte (Card)", "bi-card-heading", () => new UiNode { Type = UiComponentType.Card, Content = "Titre de la carte" }),
            new("Mise en page", "Formulaire (EditForm)", "bi-ui-checks-grid", () => new UiNode { Type = UiComponentType.Form, BoundPropertyName = "FormModel", InlineStyle = "max-width: 650px;" }),
            new("Mise en page", "Accordéon (FAQ)", "bi-menu-up", () => new UiNode
            {
                Type = UiComponentType.Accordion,
                IsExclusive = true,
                Children =
                [
                    new UiNode { Type = UiComponentType.AccordionItem, Content = "Question 1 : Comment ça marche ?", Children = [new UiNode { Type = UiComponentType.Text, Content = "Réponse détaillée en pur Blazor." }] },
                    new UiNode { Type = UiComponentType.AccordionItem, Content = "Question 2 : Peut-on imbriquer des composants ?", Children = [new UiNode { Type = UiComponentType.Text, Content = "Oui, tout à fait." }] }
                ]
            }),
            new("Mise en page", "Onglets (Tabs)", "bi-folder", () => new UiNode
            {
                Type = UiComponentType.Tabs,
                Children =
                [
                    new UiNode { Type = UiComponentType.TabItem, Content = "Général", Children = [new UiNode { Type = UiComponentType.Text, Content = "Contenu de l'onglet Général." }] },
                    new UiNode { Type = UiComponentType.TabItem, Content = "Paramètres", Children = [new UiNode { Type = UiComponentType.Text, Content = "Contenu de l'onglet Paramètres." }] }
                ]
            }),
            new("Mise en page", "Étapes (Stepper)", "bi-signpost-split", () => new UiNode
            {
                Type = UiComponentType.Stepper,
                Children =
                [
                    new UiNode { Type = UiComponentType.StepItem, Content = "1. Identité", Children = [new UiNode { Type = UiComponentType.InputText, Content = "Nom complet", BoundPropertyName = "Nom" }] },
                    new UiNode { Type = UiComponentType.StepItem, Content = "2. Validation", Children = [new UiNode { Type = UiComponentType.Text, Content = "Vérifiez vos informations." }] }
                ]
            }),
            new("Mise en page", "Fenêtre Modale", "bi-window", () => new UiNode
            {
                Type = UiComponentType.Modal,
                Content = "Confirmation",
                Children = [new UiNode { Type = UiComponentType.Text, Content = "Voulez-vous confirmer cette action ?" }]
            }),

            // --- 2. TYPOGRAPHIE & INDICATEURS ---
            new("Affichage", "Titre (H1-H6)", "bi-type-h1", () => new UiNode { Type = UiComponentType.Heading, Content = "Nouveau Titre", HeadingLevel = "h3" }),
            new("Affichage", "Paragraphe", "bi-text-paragraph", () => new UiNode { Type = UiComponentType.Text, Content = "Texte descriptif ici." }),
            new("Affichage", "Alerte Bootstrap", "bi-exclamation-triangle", () => new UiNode { Type = UiComponentType.Alert, Content = "Message d'information", CssClass = "alert-info" }),
            new("Affichage", "Badge", "bi-tag", () => new UiNode { Type = UiComponentType.Badge, Content = "Nouveau", CssClass = "bg-primary" }),
            new("Affichage", "Barre de progression", "bi-bar-chart-steps", () => new UiNode { Type = UiComponentType.ProgressBar, Content = "Avancement", ProgressValue = 65, CssClass = "bg-success" }),
            new("Affichage", "Notification Toast", "bi-chat-square-text", () => new UiNode { Type = UiComponentType.Toast, Content = "Enregistrement effectué avec succès !" }),
            new("Affichage", "Graphique Barres", "bi-bar-chart", () => new UiNode { Type = UiComponentType.ChartBar, Content = "Ventes mensuelles", OptionsList = "Jan:40,Fev:70,Mar:55,Avr:90" }),
            new("Affichage", "Séparateur (HR)", "bi-hr", () => new UiNode { Type = UiComponentType.Divider }),

            // --- 3. FORMULAIRES ---
            new("Formulaires", "Champ Texte", "bi-input-cursor-text", () => new UiNode { Type = UiComponentType.InputText, Content = "Nom", BoundPropertyName = "Nom", Placeholder = "Saisir..." }),
            new("Formulaires", "Champ Email", "bi-envelope", () => new UiNode { Type = UiComponentType.InputText, InputSubType = "email", Content = "Email", BoundPropertyName = "Email", Placeholder = "nom@exemple.com" }),
            new("Formulaires", "Mot de passe", "bi-key", () => new UiNode { Type = UiComponentType.InputText, InputSubType = "password", Content = "Mot de passe", BoundPropertyName = "MotDePasse" }),
            new("Formulaires", "Zone Texte (TextArea)", "bi-textarea-resize", () => new UiNode { Type = UiComponentType.InputTextArea, Content = "Description", BoundPropertyName = "Description" }),
            new("Formulaires", "Nombre Entier", "bi-123", () => new UiNode { Type = UiComponentType.InputInt, Content = "Quantité", BoundPropertyName = "Quantite" }),
            new("Formulaires", "Nombre Décimal", "bi-currency-euro", () => new UiNode { Type = UiComponentType.InputDecimal, Content = "Prix", BoundPropertyName = "Prix" }),
            new("Formulaires", "Date", "bi-calendar-date", () => new UiNode { Type = UiComponentType.InputDate, Content = "Date", BoundPropertyName = "DateSelection" }),
            new("Formulaires", "Heure", "bi-clock", () => new UiNode { Type = UiComponentType.InputTime, Content = "Heure", BoundPropertyName = "HeureSelection" }),
            new("Formulaires", "Date & Heure", "bi-calendar-event", () => new UiNode { Type = UiComponentType.InputDateTime, Content = "Date et Heure", BoundPropertyName = "DateHeure" }),
            new("Formulaires", "Liste Déroulante", "bi-menu-button-wide", () => new UiNode { Type = UiComponentType.InputSelect, Content = "Pays", BoundPropertyName = "Pays", OptionsList = "Belgique,France,Suisse,Canada" }),
            new("Formulaires", "Boutons Radio", "bi-ui-radios", () => new UiNode { Type = UiComponentType.InputRadioGroup, Content = "Livraison", BoundPropertyName = "Livraison", OptionsList = "Domicile,Magasin" }),
            new("Formulaires", "Case à cocher / Switch", "bi-toggle-on", () => new UiNode { Type = UiComponentType.InputCheckbox, IsSwitch = true, Content = "J'accepte les conditions", BoundPropertyName = "AccepteConditions" }),
            new("Formulaires", "Fichier (Upload)", "bi-upload", () => new UiNode { Type = UiComponentType.InputFile, Content = "Pièce jointe", EventHandlerName = "HandleFile" }),

            // --- 4. DONNÉES & ACTIONS ---
            new("Actions & Données", "Barre de recherche", "bi-search", () => new UiNode { Type = UiComponentType.SearchBox, Content = "Search", BoundPropertyName = "SearchTerm", EventHandlerName = "OnSearchClick", Placeholder = "Rechercher..." }),
            new("Actions & Données", "QuickGrid Complet", "bi-table", () => new UiNode { Type = UiComponentType.QuickGrid, BoundPropertyName = "Utilisateurs", GridColumns = "Id,Nom,Email,Role", GridSortable = true, GridPaginated = true, GridPageSize = 10 }),
            new("Actions & Données", "Tableau Simple", "bi-grid", () => new UiNode { Type = UiComponentType.Table, BoundPropertyName = "Elements", GridColumns = "Id,Libelle,Statut" }),
            new("Actions & Données", "Pagination", "bi-123", () => new UiNode { Type = UiComponentType.Pagination, BoundPropertyName = "PageActuelle" }),
            new("Actions & Données", "Menu Déroulant", "bi-menu-down", () => new UiNode { Type = UiComponentType.DropdownMenu, Content = "Actions", OptionsList = "Modifier,Dupliquer,Supprimer" }),
            new("Actions & Données", "Bouton", "bi-hand-index-thumb", () => new UiNode { Type = UiComponentType.Button, Content = "Valider", CssClass = "btn-primary", EventHandlerName = "OnValiderClick" })
        ];
    }
}
