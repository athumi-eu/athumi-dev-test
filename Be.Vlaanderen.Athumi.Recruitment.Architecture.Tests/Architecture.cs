using System.Reflection;
using NetArchTest.Rules;

namespace Be.Vlaanderen.Athumi.Recruitment.Architecture.Tests;

/// <summary>
/// Names of the layers. The rules follow the conventions in AGENTS.md ("Architecture").
/// </summary>
internal static class Ns
{
    public const string Root = "Be.Vlaanderen.Athumi.Recruitment";

    public const string Api = Root + ".Api";
    public const string Application = Root + ".Application";
    public const string Common = Root + ".Common";
    public const string DataAccess = Root + ".DataAccess";
    public const string Domain = Root + ".Domain";
    public const string Dto = Root + ".DTO";
    public const string Processor = Root + ".Processor";
}

internal static class Architecture
{
    /// <summary>Frameworks the domain must not depend on.</summary>
    public static readonly string[] InfrastructureFrameworks =
    [
        "Microsoft.EntityFrameworkCore",
        "Microsoft.AspNetCore",
        "Npgsql",
        "MassTransit",
        "Mediator"
    ];

    public static Types TypesIn(string assemblyName) => Types.InAssembly(Assembly.Load(assemblyName));

    public static void AssertSuccessful(NetArchTest.Rules.TestResult result, string rule)
    {
        var failing = (result.FailingTypes ?? [])
            .Select(type => type.FullName)
            .OrderBy(name => name)
            .ToList();

        if (failing.Count > 0)
        {
            Assert.Fail($"{rule}{Environment.NewLine}Violations:{Environment.NewLine}  {string.Join(Environment.NewLine + "  ", failing)}");
        }
    }

    /// <summary>The repository root: the folder containing the solution file.</summary>
    public static DirectoryInfo RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, Ns.Root + ".slnx")))
        {
            directory = directory.Parent;
        }

        return directory ?? throw new InvalidOperationException($"{Ns.Root}.slnx not found above {AppContext.BaseDirectory}.");
    }
}
