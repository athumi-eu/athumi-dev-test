using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Be.Vlaanderen.Athumi.Recruitment.Tests.Common;

/// <summary>
/// Base class for Given-When-Then style tests.
/// Order per test: SetupData, Given, For (creates the class under test), When.
/// Each Then method then checks one aspect of the result.
/// </summary>
public abstract class WhenTestingForAsync<T>
{
    protected T Sut { get; private set; } = default!;

    [TestInitialize]
    public async Task Initialize()
    {
        await SetupData();
        await Given();
        Sut = await For();
        await When();
    }

    /// <summary>Set up test data and the in-memory database.</summary>
    protected virtual Task SetupData() => Task.CompletedTask;

    /// <summary>Set up mocks.</summary>
    public virtual Task Given() => Task.CompletedTask;

    /// <summary>Create the class under test.</summary>
    protected abstract Task<T> For();

    /// <summary>Run the action once and keep the result in a field.</summary>
    public abstract Task When();
}
