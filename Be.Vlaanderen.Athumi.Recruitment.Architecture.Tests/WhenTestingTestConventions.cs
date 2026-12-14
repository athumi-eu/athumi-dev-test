using System.Text.RegularExpressions;
using static Be.Vlaanderen.Athumi.Recruitment.Architecture.Tests.Architecture;

namespace Be.Vlaanderen.Athumi.Recruitment.Architecture.Tests;

/// <summary>
/// Test classes start with "When" (e.g. WhenTestingOrder). Only the top-level class of a
/// test file is checked; nested scenarios (With..., And...) are free.
/// </summary>
[TestClass]
public partial class WhenTestingTestConventions
{
    [TestMethod]
    public void ThenTestClassesStartWithWhen()
    {
        var testClassNames = RepositoryRoot()
            .EnumerateFiles("*.cs", SearchOption.AllDirectories)
            .Where(file => !IsBuildOutput(file.FullName))
            .Select(file => File.ReadAllText(file.FullName))
            .Where(source => source.Contains("[TestClass]", StringComparison.Ordinal))
            .Select(source => FirstClassDeclaration().Match(source))
            .Where(match => match.Success)
            .Select(match => match.Groups["name"].Value)
            .ToHashSet();

        Assert.IsTrue(testClassNames.Count > 0, "No test classes found; check how the repository root is determined.");

        var violations = testClassNames
            .Where(name => !name.StartsWith("When", StringComparison.Ordinal))
            .OrderBy(name => name)
            .ToList();

        Assert.AreEqual(0, violations.Count, "Test classes must start with 'When': " + string.Join(", ", violations));
    }

    private static bool IsBuildOutput(string path)
    {
        var separator = Path.DirectorySeparatorChar;
        return path.Contains($"{separator}bin{separator}")
            || path.Contains($"{separator}obj{separator}")
            || path.Contains($"{separator}node_modules{separator}");
    }

    // The first class declaration in a file is its top-level class (one top-level class per file).
    [GeneratedRegex(@"^\s*(?:(?:public|internal|sealed|abstract|static|partial)\s+)*class\s+(?<name>\w+)", RegexOptions.Multiline)]
    private static partial Regex FirstClassDeclaration();
}
