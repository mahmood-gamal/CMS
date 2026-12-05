using System.Reflection;
using Cms.Api;
using Cms.SharedKernel.Modules;

namespace Cms.ArchitectureTests;

/// <summary>Locates the repository and the assemblies the architecture rules inspect.</summary>
internal static class Solution
{
    public const string ModulePrefix = "Cms.Modules.";
    public const string SharedKernelName = "Cms.SharedKernel";
    public const string ApiName = "Cms.Api";

    private static readonly Lazy<string> RootLazy = new(FindRoot);

    public static string Root => RootLazy.Value;

    public static string ModulesDirectory => Path.Combine(Root, "src", "Modules");

    public static Assembly Api => typeof(ModuleCatalog).Assembly;

    public static Assembly SharedKernel => typeof(IModule).Assembly;

    /// <summary>Module names found on disk: one folder per module under src/Modules.</summary>
    public static IReadOnlyList<string> ModuleNamesOnDisk() =>
        Directory.GetDirectories(ModulesDirectory)
            .Select(Path.GetFileName)
            .OfType<string>()
            .Order(StringComparer.Ordinal)
            .ToList();

    /// <summary>Module project files found on disk.</summary>
    public static IReadOnlyList<string> ModuleProjectFiles() =>
        Directory.GetFiles(ModulesDirectory, "*.csproj", SearchOption.AllDirectories)
            .Order(StringComparer.Ordinal)
            .ToList();

    /// <summary>Module assemblies referenced by the API host.</summary>
    public static IReadOnlyList<Assembly> ModuleAssemblies() =>
        Api.GetReferencedAssemblies()
            .Where(a => a.Name is not null && a.Name.StartsWith(ModulePrefix, StringComparison.Ordinal))
            .Select(Assembly.Load)
            .OrderBy(a => a.GetName().Name, StringComparer.Ordinal)
            .ToList();

    public static string ModuleName(Assembly moduleAssembly) =>
        moduleAssembly.GetName().Name![ModulePrefix.Length..];

    public static bool IsCmsAssembly(AssemblyName name) =>
        name.Name is not null && (name.Name == ApiName || name.Name.StartsWith("Cms.", StringComparison.Ordinal));

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Cms.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new InvalidOperationException("Could not find the repository root (Cms.slnx).");
    }
}
