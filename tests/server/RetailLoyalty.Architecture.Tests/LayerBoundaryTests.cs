
namespace RetailLoyalty.Architecture.Tests;

/// <summary>
/// Guards the module boundaries in the approved modular monolith design
/// (ADR-002). A violation here is a design regression, not a test defect.
/// </summary>
public sealed class LayerBoundaryTests
{
    private static readonly string[] WebAndPersistenceNamespaces =
    [
        "Microsoft.EntityFrameworkCore",
        "Microsoft.AspNetCore",
        "Microsoft.Extensions.DependencyInjection",
        "Npgsql",
        "System.Net.Http",
    ];

    [Fact]
    public void Domain_has_no_web_or_persistence_dependencies()
    {
        var referenced = ReferencedAssemblyNames(typeof(RetailLoyalty.Domain.Common.AssemblyMarker).Assembly);

        foreach (var forbidden in WebAndPersistenceNamespaces)
        {
            Assert.DoesNotContain(referenced, name =>
                name.StartsWith(forbidden, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    public void Application_has_no_web_or_persistence_dependencies()
    {
        var referenced = ReferencedAssemblyNames(typeof(RetailLoyalty.Application.AssemblyMarker).Assembly);

        foreach (var forbidden in WebAndPersistenceNamespaces)
        {
            Assert.DoesNotContain(referenced, name =>
                name.StartsWith(forbidden, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    public void Infrastructure_does_not_reference_the_api_assembly()
    {
        var referenced = ReferencedAssemblyNames(
            typeof(RetailLoyalty.Infrastructure.DependencyInjection).Assembly);

        Assert.DoesNotContain(referenced, name =>
            name.Equals("RetailLoyalty.Api", StringComparison.OrdinalIgnoreCase));
    }

    private static string[] ReferencedAssemblyNames(System.Reflection.Assembly assembly) =>
        assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name => name.Length > 0)
            .ToArray();
}
