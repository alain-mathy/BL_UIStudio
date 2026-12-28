using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.RegularExpressions;

namespace BL_UIStudio.Services
{
    public record PreviewCompilationResult(bool Success, Type? ComponentType, List<string> Errors);

    public class LivePreviewService
    {
        private readonly List<MetadataReference> _references;
        private readonly ISourceGenerator _razorGenerator;
        private static readonly ConcurrentDictionary<Guid, string> _previewCache = new();

        public LivePreviewService()
        {
            _ = typeof(ComponentBase).Assembly;
            _ = typeof(MouseEventArgs).Assembly;
            _ = typeof(EditForm).Assembly;
            _ = typeof(EditContext).Assembly;
            _ = typeof(QuickGrid<>).Assembly;
            _ = typeof(Queryable).Assembly;
            _ = typeof(RequiredAttribute).Assembly;
            _ = typeof(InputFileChangeEventArgs).Assembly;
            _ = typeof(RenderMode).Assembly;

            _references = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
                .Select(a => MetadataReference.CreateFromFile(a.Location))
                .Cast<MetadataReference>()
                .ToList();

            var dotnetRoot = Environment.GetEnvironmentVariable("DOTNET_ROOT")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet");

            var sdkFolder = Path.Combine(dotnetRoot, "sdk");

            var razorGenDll = Directory.GetFiles(sdkFolder, "Microsoft.NET.Sdk.Razor.SourceGenerators.dll", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles(sdkFolder, "Microsoft.CodeAnalysis.Razor.Compiler.dll", SearchOption.AllDirectories))
                .OrderByDescending(p => p)
                .FirstOrDefault()
                ?? throw new FileNotFoundException($"Compilateur Razor introuvable dans {sdkFolder}");

            var genDir = Path.GetDirectoryName(razorGenDll)!;
            AssemblyLoadContext.Default.Resolving += (context, name) =>
            {
                var candidate = Path.Combine(genDir, $"{name.Name}.dll");
                return File.Exists(candidate) ? context.LoadFromAssemblyPath(candidate) : null;
            };

            var genAsm = AssemblyLoadContext.Default.LoadFromAssemblyPath(razorGenDll);
            Type[] types;
            try
            {
                types = genAsm.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t is not null).ToArray()!;
            }

            var genType = types.First(t =>
                (typeof(ISourceGenerator).IsAssignableFrom(t) || typeof(IIncrementalGenerator).IsAssignableFrom(t))
                && !t.IsAbstract);

            var instance = Activator.CreateInstance(genType)!;
            _razorGenerator = instance is ISourceGenerator sg
                ? sg
                : ((IIncrementalGenerator)instance).AsSourceGenerator();
        }

        public Guid StorePreviewCode(string razorCode)
        {
            if (_previewCache.Count > 50) _previewCache.Clear();
            var id = Guid.NewGuid();
            _previewCache[id] = razorCode;
            return id;
        }

        public string? GetStoredCode(Guid id) => _previewCache.TryGetValue(id, out var code) ? code : null;

        public PreviewCompilationResult CompileRazor(string generatedRazorContent)
        {
            try
            {
                var className = $"LiveComp_{Guid.NewGuid():N}";

                var fullRazor = $"""
                    @using System
                    @using System.Collections.Generic
                    @using System.Linq
                    @using System.Threading.Tasks
                    @using Microsoft.AspNetCore.Components
                    @using Microsoft.AspNetCore.Components.Forms
                    @using Microsoft.AspNetCore.Components.Web
                    @using Microsoft.JSInterop
                    {generatedRazorContent}
                    """;

                var compilation = CSharpCompilation.Create(
                    $"LiveAsm_{Guid.NewGuid():N}",
                    syntaxTrees: Array.Empty<SyntaxTree>(),
                    references: _references,
                    options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

                var additionalText = new InMemoryAdditionalText($"{className}.razor", fullRazor);
                var optionsProvider = new RazorAnalyzerConfigOptionsProvider($"{className}.razor");

                GeneratorDriver driver = CSharpGeneratorDriver.Create(
                    generators: new[] { _razorGenerator },
                    additionalTexts: new[] { additionalText },
                    parseOptions: CSharpParseOptions.Default,
                    optionsProvider: optionsProvider);

                driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var genDiagnostics);

                using var ms = new MemoryStream();
                var emitResult = outputCompilation.Emit(ms);

                if (!emitResult.Success)
                {
                    var errors = emitResult.Diagnostics
                        .Concat(genDiagnostics)
                        .Where(d => d.Severity == DiagnosticSeverity.Error)
                        .Select(d => d.GetMessage())
                        .Distinct()
                        .ToList();
                    return new PreviewCompilationResult(false, null, errors);
                }

                ms.Seek(0, SeekOrigin.Begin);
                var asm = AssemblyLoadContext.Default.LoadFromStream(ms);
                var type = asm.GetTypes().FirstOrDefault(t => t.Name == className);
                return new PreviewCompilationResult(true, type, []);
            }
            catch (Exception ex)
            {
                return new PreviewCompilationResult(false, null, [ex.Message]);
            }
        }
    }

    internal sealed class InMemoryAdditionalText : AdditionalText
    {
        private readonly SourceText _text;

        public InMemoryAdditionalText(string fileName, string content)
        {
            Path = System.IO.Path.Combine(AppContext.BaseDirectory, fileName);
            _text = SourceText.From(content, Encoding.UTF8);
        }

        public override string Path { get; }
        public override SourceText? GetText(CancellationToken cancellationToken = default) => _text;
    }

    internal sealed class RazorAnalyzerConfigOptionsProvider : AnalyzerConfigOptionsProvider
    {
        private readonly RazorAnalyzerConfigOptions _options;

        public RazorAnalyzerConfigOptionsProvider(string fileName) => _options = new RazorAnalyzerConfigOptions(fileName);

        public override AnalyzerConfigOptions GlobalOptions => _options;
        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => _options;
        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _options;

        private sealed class RazorAnalyzerConfigOptions : AnalyzerConfigOptions
        {
            private readonly Dictionary<string, string> _values;

            public RazorAnalyzerConfigOptions(string fileName)
            {
                string cleanName = System.IO.Path.GetFileName(fileName);
                _values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["build_metadata.AdditionalFiles.TargetPath"] = Convert.ToBase64String(Encoding.UTF8.GetBytes(cleanName)),
                    ["build_property.RootNamespace"] = "BL_UIStudio.Live",
                    ["build_property.RazorLangVersion"] = "Latest",
                    ["build_property.UsingMicrosoftNETSdkRazor"] = "true"
                };
            }

            public override bool TryGetValue(string key, out string value) => _values.TryGetValue(key, out value!);
        }
    }

}
