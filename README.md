# BL_UIStudio — Constructeur Visuel & Générateur de Code Blazor (.NET 10)

**BL_UIStudio** est un environnement de conception visuelle interactif conçu en **.NET 10 (Blazor Auto)** permettant de composer des interfaces utilisateurs **Bootstrap 5** et **Blazor**, de générer instantanément un code `.razor` idiomatique prêt pour la production, et d'exécuter le composant compilé en temps réel grâce au compilateur **Roslyn**.

---

## Fonctionnalités Clés

* **Constructeur Visuel Récursif (35+ composants) :**
  * **Mise en page & Navigation :** Grilles Bootstrap (`Row` / `Column` 12 colonnes), Cartes (`Card`), Formulaires (`EditForm`), Accordéons (`Accordion` en mode FAQ exclusif ou multiple), Onglets (`Tabs`), Assistants par étapes (`Stepper`), Fenêtres Modales (`Modal`) et Menus Déroulants (`DropdownMenu`).
  * **Formulaires & Validation :** Champs typés (`InputText`, `InputTextArea`, `InputNumber`, `InputDate`, `InputTime`, `InputDateTime`, `InputSelect`, `InputRadioGroup`, `InputCheckbox` / Switch, `InputFile`) avec génération automatique des attributs `[Required]` et des composants `<ValidationMessage>`.
  * **Données & Indicateurs :** Tableaux avancés **`QuickGrid`** (tri, pagination `PaginationState`, filtrage instantané couplé à une `SearchBox`), Tableaux HTML, Pagination, Barres de progression, Notifications `Toast` et Graphiques CSS.
* **Génération de Code `.razor` en Temps Réel :**
  * Production automatique du balisage HTML/Razor propre et du bloc `@code { ... }` complet (propriétés liées via `@bind-Value`, gestionnaires d'événements `@onclick`, modèles DTO et données d'exemple).
  * Copie en un clic dans le presse-papiers ou téléchargement direct du fichier `GeneratedPage.razor`.
* **Exécution Réelle à la Volée (Compilation Roslyn .NET 10) :**
  * Bascule instantanée entre l'**Éditeur Visuel** et l'onglet **Exécution Réelle (Live)**.
  * Compilation dynamique en mémoire du fichier `.razor` généré via le `RazorSourceGenerator` natif du SDK .NET 10 et `CSharpCompilation`, puis rendu dans un `<DynamicComponent>` isolé en mode `InteractiveServer`.

---

## Architecture Technique

La solution repose sur une architecture **Blazor Web App (.NET 10)** avec mode de rendu **`InteractiveAuto`** (Server + WebAssembly) et séparation stricte des responsabilités :

```text
BL_UIStudio.sln
├── BL_UIStudio.Shared/          # Modèles de domaine (UiNode, UiComponentType), Interfaces et Moteur de génération
│   ├── Enums/                   # Catalogue des 35+ types de composants UI
│   ├── Models/                  # Arbre récursif UiNode & Catalogue ToolboxItem
│   ├── Interfaces/              # Contrats polymorphiques (IRazorCodeGenerator, ILivePreviewClient)
│   └── Services/CodeGeneration/ # Moteur de rendu modulaire (RazorHtmlRenderer, RazorCodeBlockBuilder...)
│
├── BL_UIStudio.Client/          # Interface WebAssembly / InteractiveAuto
│   ├── Pages/                   # Studio.razor (Espace de travail 3 panneaux sans débordement)
│   ├── Components/              # StudioCanvasNode, PropertyInspector, BootstrapStylePicker
│   └── Services/                # Gestion d'état réactif (StudioStateService) & Proxies HTTP
│
└── BL_UIStudio/                 # Hôte ASP.NET Core (.NET 10 Server)
    ├── Controllers/             # API REST MVC classique (CodeGenController, LivePreviewController)
    ├── Services/                # Compilation Roslyn en mémoire (LivePreviewService) & Implémentations Serveur
    └── Components/Pages/        # LivePreviewFrame.razor (Iframe isolée en InteractiveServer)
```

### Choix d'ingénierie notables
1. **Injection de Dépendances Polymorphe :** L'interface utilisateur consomme uniquement les abstractions définies dans `.Shared` (`IRazorCodeGenerator`, `ILivePreviewClient`). Lors du rendu initial côté serveur, les services s'exécutent directement en mémoire ; une fois le runtime WebAssembly chargé côté client, les proxies HTTP prennent le relais de manière transparente.
2. **Isolation du Rendu Live en Blazor Auto :** Pour exécuter la compilation dynamique Roslyn (qui nécessite l'accès aux métadonnées d'assemblies côté serveur) tout en conservant une interface client en `InteractiveAuto`, l'aperçu compilé est rendu dans une `<iframe>` dédiée hébergeant un composant `InteractiveServer` pur (`LivePreviewFrame.razor`).

---

## Prérequis & Démarrage

### Prérequis
* **SDK .NET 10.0** installé sur le poste (utilisé également par le moteur de compilation dynamique `LivePreviewService`).
* Visual Studio 2022 (v17.13+) ou Visual Studio Code avec le C# Dev Kit.

### Installation et lancement
1. Cloner le dépôt :
   ```bash
   git clone https://github.com
   cd BL_UIStudio
   ```
2. Restaurer les dépendances et lancer le projet serveur :
   ```bash
   dotnet run --project BL_UIStudio/BL_UIStudio.csproj
   ```
3. Ouvrir le navigateur à l'adresse affichée dans la console (ex. `https://localhost:7xxx`).

---

## Utilisation

1. **Construire :** Cliquez sur les composants dans la boîte à outils à gauche (utilisez le filtre rapide en haut pour trouver un composant) pour les ajouter à la racine ou à l'intérieur d'un conteneur sélectionné (`Row`, `Column`, `Card`, `Form`, `Accordion`, `Tabs`).
2. **Configurer :** Sélectionnez un élément sur le canevas pour modifier son libellé, ses classes Bootstrap, ses colonnes de grille, ses options ou ses liaisons de propriétés C# dans l'inspecteur en haut à droite.
3. **Tester & Exporter :**
   * Cliquez sur l'onglet **Exécution Réelle (Live)** pour compiler et interagir avec le véritable composant Blazor (tri `QuickGrid`, ouverture d'accordéons, validation de formulaires).
   * Récupérez le code source prêt à l'emploi via le bouton **Copier** ou **`.razor`** dans la console en bas à droite.
