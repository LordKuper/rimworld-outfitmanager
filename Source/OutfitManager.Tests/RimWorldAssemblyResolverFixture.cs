using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;

/// <summary>
///     Resolves additional RimWorld dependencies from the game directory while NUnit runs tests.
/// </summary>
[SetUpFixture]
[SuppressMessage("ReSharper", "CheckNamespace",
    Justification = "NUnit applies this setup to all test namespaces when the fixture is in the global namespace.")]
public class RimWorldAssemblyResolverFixture
{
    /// <summary>
    ///     Registers the game assembly resolver before running fixtures.
    /// </summary>
    [OneTimeSetUp]
    public void RegisterAssemblyResolver()
    {
        var testAssembly = typeof(RimWorldAssemblyResolverFixture).Assembly;
        var rimWorldDir = testAssembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "RimWorldDir")?.Value;

        if (!Directory.Exists(rimWorldDir))
            throw new DirectoryNotFoundException(
                $"RimWorld game directory '{rimWorldDir}' does not exist. " +
                "Check that the RIMWORLD_DIR environment variable is set correctly.");

        AppDomain.CurrentDomain.AssemblyResolve += (_, args) =>
        {
            var assemblyName = new AssemblyName(args.Name).Name;
            var assemblyPath = Path.Combine(rimWorldDir, $"{assemblyName}.dll");
            return File.Exists(assemblyPath) ? Assembly.LoadFrom(assemblyPath) : null;
        };
    }
}
