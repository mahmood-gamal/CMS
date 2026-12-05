using System.Reflection;
using System.Xml.Linq;
using Cms.Api;
using Cms.SharedKernel.Modules;

namespace Cms.ArchitectureTests;

/// <summary>
/// Enforces the modular-monolith rules described in the README:
/// modules depend only on the shared kernel, never on each other or on the host.
/// </summary>
public class ModuleBoundaryTests
{
    [Fact]
    public void Every_module_folder_is_referenced_by_the_api()
    {
        var onDisk = Solution.ModuleNamesOnDisk();
        var referenced = Solution.ModuleAssemblies().Select(Solution.ModuleName).ToList();

        Assert.NotEmpty(onDisk);
        Assert.Equal<string>(onDisk, referenced);
    }

    [Fact]
    public void Modules_do_not_reference_other_modules_or_the_api()
    {
        var violations = new List<string>();

        foreach (var module in Solution.ModuleAssemblies())
        {
            var forbidden = module.GetReferencedAssemblies()
                .Where(Solution.IsCmsAssembly)
                .Where(r => r.Name != Solution.SharedKernelName);

            violations.AddRange(forbidden.Select(r => $"{module.GetName().Name} -> {r.Name}"));
        }

        Assert.True(violations.Count == 0, "Forbidden references: " + string.Join(", ", violations));
    }

    [Fact]
    public void Module_projects_declare_no_project_references()
    {
        // The only allowed reference (Cms.SharedKernel) comes from src/Modules/Directory.Build.props.
        // This also catches references that are declared but not (yet) used in code.
        var violations = new List<string>();

        foreach (var project in Solution.ModuleProjectFiles())
        {
            var references = XDocument.Load(project)
                .Descendants()
                .Where(e => e.Name.LocalName == "ProjectReference")
                .Select(e => (string?)e.Attribute("Include"));

            violations.AddRange(references.Select(r => $"{Path.GetFileName(project)} -> {r}"));
        }

        Assert.True(violations.Count == 0, "Module projects must not add ProjectReferences: " + string.Join(", ", violations));
    }

    [Fact]
    public void Shared_kernel_does_not_reference_modules_or_the_api()
    {
        var forbidden = Solution.SharedKernel.GetReferencedAssemblies()
            .Where(Solution.IsCmsAssembly)
            .Select(r => r.Name)
            .ToList();

        Assert.Empty(forbidden);
    }

    [Fact]
    public void Each_module_exposes_only_its_module_entry_point()
    {
        var violations = new List<string>();

        foreach (var module in Solution.ModuleAssemblies())
        {
            var publicTypes = module.GetExportedTypes();
            var entryPoints = publicTypes.Where(t => typeof(IModule).IsAssignableFrom(t)).ToList();

            if (entryPoints.Count != 1)
            {
                violations.Add($"{module.GetName().Name} has {entryPoints.Count} public IModule implementations (expected 1)");
            }

            violations.AddRange(publicTypes
                .Where(t => !typeof(IModule).IsAssignableFrom(t))
                .Select(t => $"{t.FullName} is public; module types other than the entry point must be internal"));
        }

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void Module_types_live_in_their_module_namespace()
    {
        var violations = new List<string>();

        foreach (var module in Solution.ModuleAssemblies())
        {
            var rootNamespace = module.GetName().Name!;
            violations.AddRange(module.GetTypes()
                .Where(t => !IsCompilerGenerated(t))
                .Where(t => t.Namespace is null
                    || (t.Namespace != rootNamespace && !t.Namespace.StartsWith(rootNamespace + ".", StringComparison.Ordinal)))
                .Select(t => $"{t.FullName} is outside {rootNamespace}"));
        }

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    [Fact]
    public void Module_catalog_registers_every_module_once()
    {
        var expected = Solution.ModuleAssemblies().Select(Solution.ModuleName).ToList();
        var registered = ModuleCatalog.All
            .Select(m => m.GetType().Assembly)
            .Select(Solution.ModuleName)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Equal<string>(expected, registered);
        Assert.All(ModuleCatalog.All, m => Assert.Equal(Solution.ModuleName(m.GetType().Assembly), m.Name));
    }

    private static bool IsCompilerGenerated(Type type) =>
        type.Name.StartsWith('<')
        || type.FullName is null
        || type.FullName.StartsWith("Microsoft.CodeAnalysis", StringComparison.Ordinal)
        || type.FullName.StartsWith("System.Runtime.CompilerServices", StringComparison.Ordinal);
}
