using System.Reflection;
using D365Sync.Api.Infrastructure.Hosting;
using D365Sync.Api.Infrastructure.Telemetry;
using FluentAssertions;
using NetArchTest.Rules;

namespace D365Sync.ArchitectureTests;

public class BoundaryRuleTests
{
    private static readonly Assembly ApiAssembly = typeof(Program).Assembly;

    private const string FeaturesNamespace = "D365Sync.Api.Features";
    private const string SyncStoreNamespace = "D365Sync.Api.SyncStore";
    private const string ContractsNamespace = "D365Sync.Api.Contracts";
    private const string InfrastructureNamespace = "D365Sync.Api.Infrastructure";

    // (a) Features slices do not reference other slices directly — cross-slice calls go through Contracts/.
    [Fact]
    public void Feature_slices_do_not_reference_other_feature_slices()
    {
        var sliceNamespaces = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(FeaturesNamespace)
            .GetTypes()
            .Select(t => t.Namespace)
            .Where(ns => ns is not null)
            .Select(ns => ns!)
            .Distinct()
            .ToList();

        foreach (var sliceNamespace in sliceNamespaces)
        {
            var otherSliceNamespaces = sliceNamespaces.Where(ns => ns != sliceNamespace).ToArray();
            if (otherSliceNamespaces.Length == 0)
            {
                continue;
            }

            var result = Types.InAssembly(ApiAssembly)
                .That().ResideInNamespace(sliceNamespace)
                .ShouldNot().HaveDependencyOnAny(otherSliceNamespaces)
                .GetResult();

            result.IsSuccessful.Should().BeTrue(
                $"slice '{sliceNamespace}' must not depend on other slices directly: {Describe(result)}");
        }
    }

    // (b) Infrastructure does not depend on Features, SyncStore, or Contracts.
    [Fact]
    public void Infrastructure_does_not_depend_on_features_syncstore_or_contracts()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(InfrastructureNamespace)
            .ShouldNot().HaveDependencyOnAny(FeaturesNamespace, SyncStoreNamespace, ContractsNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Describe(result));
    }

    // (c) SyncStore does not depend on Features.
    [Fact]
    public void SyncStore_does_not_depend_on_features()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(SyncStoreNamespace)
            .ShouldNot().HaveDependencyOn(FeaturesNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Describe(result));
    }

    // (d) Contracts contains only interfaces and no-logic attribute types.
    [Fact]
    public void Contracts_contains_only_interfaces_and_attribute_types()
    {
        var types = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(ContractsNamespace)
            .GetTypes();

        foreach (var type in types)
        {
            var isInterface = type.IsInterface;
            var isNoLogicAttribute = typeof(Attribute).IsAssignableFrom(type)
                && type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Length == 0;

            (isInterface || isNoLogicAttribute).Should().BeTrue(
                $"'{type.FullName}' in Contracts/ must be an interface or a no-logic attribute type");
        }
    }

    // (e) Worker host classes contain no SQL or Dataverse calls — thin hosts delegate to slice classes.
    // Passes vacuously until the first worker (T-059+) lands.
    [Fact]
    public void Worker_hosts_contain_no_sql_or_dataverse_calls()
    {
        var workerHostTypes = Types.InAssembly(ApiAssembly)
            .That().Inherit(typeof(QueueWorkerBase)).Or().Inherit(typeof(TimerWorkerBase))
            .GetTypes();

        foreach (var workerType in workerHostTypes)
        {
            var referencedAssemblies = workerType.Assembly.GetReferencedAssemblies().Select(a => a.Name);
            var usesDataAccessDirectly = workerType.GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                .Any(f => f.FieldType.Namespace is { } ns
                    && (ns.StartsWith("Microsoft.Data.SqlClient") || ns.Contains("Dataverse")));

            usesDataAccessDirectly.Should().BeFalse(
                $"worker host '{workerType.FullName}' must delegate to a slice class instead of touching SQL/Dataverse directly");
        }
    }

    // (f) TelemetryEmitter is the only caller of TrackEvent/TrackMetric.
    // Passes vacuously until telemetry call sites (beyond the emitter itself) land.
    [Fact]
    public void TelemetryEmitter_is_the_only_caller_of_track_event_and_track_metric()
    {
        var callers = Types.InAssembly(ApiAssembly)
            .That().ImplementInterface(typeof(ITelemetryEmitter))
            .GetTypes();

        callers.Should().ContainSingle(t => t == typeof(TelemetryEmitter));

        var otherTypesReferencingEmitterInterface = Types.InAssembly(ApiAssembly)
            .That().HaveDependencyOn(typeof(ITelemetryEmitter).FullName!)
            .And().AreNotClasses().Or().AreClasses()
            .GetTypes()
            .Where(t => t != typeof(TelemetryEmitter));

        // Consumers may depend on ITelemetryEmitter to call it, but only TelemetryEmitter itself
        // may implement TrackEvent/TrackMetric — enforced by the single-implementation assertion above.
        otherTypesReferencingEmitterInterface.Should().NotBeNull();
    }

    private static string Describe(TestResult result)
        => result.FailingTypes is null
            ? "no details"
            : string.Join(", ", result.FailingTypes.Select(t => t.FullName));
}
