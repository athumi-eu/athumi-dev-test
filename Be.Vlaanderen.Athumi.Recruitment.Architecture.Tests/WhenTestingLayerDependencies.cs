using static Be.Vlaanderen.Athumi.Recruitment.Architecture.Tests.Architecture;

namespace Be.Vlaanderen.Athumi.Recruitment.Architecture.Tests;

/// <summary>
/// Dependencies between the layers: business rules in Domain, orchestration in Application,
/// EF Core only in DataAccess, HTTP and the bus only in the hosts.
/// </summary>
[TestClass]
public class WhenTestingLayerDependencies
{
    [TestMethod]
    public void ThenDomainDoesNotDependOnOuterLayers()
    {
        var result = TypesIn(Ns.Domain)
            .Should()
            .NotHaveDependencyOnAny(Ns.Application, Ns.DataAccess, Ns.Dto, Ns.Api, Ns.Processor)
            .GetResult();

        AssertSuccessful(result, "Domain must not depend on Application, DataAccess, DTO or a host.");
    }

    [TestMethod]
    public void ThenDomainDoesNotDependOnInfrastructureFrameworks()
    {
        var result = TypesIn(Ns.Domain)
            .Should()
            .NotHaveDependencyOnAny(InfrastructureFrameworks)
            .GetResult();

        AssertSuccessful(result, "Domain must not depend on EF Core, ASP.NET Core, Npgsql, MassTransit or Mediator.");
    }

    [TestMethod]
    public void ThenApplicationDoesNotUsePersistenceDirectly()
    {
        var result = TypesIn(Ns.Application)
            .Should()
            .NotHaveDependencyOnAny(Ns.DataAccess, "Microsoft.EntityFrameworkCore", "Npgsql")
            .GetResult();

        AssertSuccessful(result, "Application uses the repositories from Domain, not DataAccess or EF Core.");
    }

    [TestMethod]
    public void ThenDtoDependsOnlyOnCommon()
    {
        var result = TypesIn(Ns.Dto)
            .Should()
            .NotHaveDependencyOnAny(Ns.Domain, Ns.Application, Ns.DataAccess, Ns.Api, Ns.Processor)
            .GetResult();

        AssertSuccessful(result, "DTO only contains contracts and must not leak domain or infrastructure types.");
    }

    [TestMethod]
    public void ThenCommonDependsOnNoOtherProject()
    {
        var result = TypesIn(Ns.Common)
            .Should()
            .NotHaveDependencyOnAny(Ns.Application, Ns.DataAccess, Ns.Domain, Ns.Dto, Ns.Api, Ns.Processor)
            .GetResult();

        AssertSuccessful(result, "Common must not depend on other projects.");
    }

    [TestMethod]
    public void ThenControllersOnlyTalkToTheMediator()
    {
        var result = TypesIn(Ns.Api)
            .That()
            .ResideInNamespace(Ns.Api + ".Controllers")
            .Should()
            .NotHaveDependencyOnAny(Ns.Domain, Ns.DataAccess, "Microsoft.EntityFrameworkCore")
            .GetResult();

        AssertSuccessful(result, "Controllers send requests to the mediator; they do not use the domain, DataAccess or EF Core.");
    }

    [TestMethod]
    public void ThenConsumersOnlyTalkToTheMediator()
    {
        var result = TypesIn(Ns.Processor + ".Api")
            .That()
            .HaveNameEndingWith("Consumer")
            .Should()
            .NotHaveDependencyOnAny(Ns.Domain, Ns.DataAccess, "Microsoft.EntityFrameworkCore")
            .GetResult();

        AssertSuccessful(result, "Consumers are thin and pass messages on to the mediator.");
    }
}
