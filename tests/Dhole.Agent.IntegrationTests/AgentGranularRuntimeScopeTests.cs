using System.Reflection;
using Dhole.Agent.Api.Endpoints;

namespace Dhole.Agent.IntegrationTests;

[TestClass]
public sealed class AgentGranularRuntimeScopeTests
{
    [TestMethod]
    public void RuntimeEndpointsHaveUniqueScopesAndRetainExistingSecondaryPolicies()
    {
        var type = typeof(AgentEndpoints).Assembly.GetType("Dhole.Agent.Api.Authorization.AgentScopeNames", true)!;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "DholeAgentService.slnx"))) dir = dir.Parent;
        Assert.IsNotNull(dir);
        var expected = new (string File, string Group, string Method, string Route, string Constant, string Scope, string? Secondary)[]
        {
            ("AgentEndpoints", "circuit", "Get", "/{providerId:guid}", "CircuitView", "dhole.agent.maersk-circuit.view", null),
            ("AgentEndpoints", "circuit", "Post", "/{providerId:guid}/viewer/access", "CircuitViewerAccess", "dhole.agent.maersk-circuit.viewer-access", null),
            ("AgentEndpoints", "circuit", "Post", "/{providerId:guid}/verify-session", "CircuitVerifySession", "dhole.agent.maersk-circuit.verify-session", null),
            ("AgentEndpoints", "circuit", "Post", "/{providerId:guid}/reset", "CircuitReset", "dhole.agent.maersk-circuit.reset", null),
            ("MaerskOperationsEndpoints", "root", "Get", "/maersk/operations", "MaerskOperationsView", "dhole.agent.maersk-operations.view", "BrowserProfilesView"),
            ("MaerskOperationsEndpoints", "root", "Post", "/maersk/alerts/{alertId:guid}/acknowledge", "MaerskAlertsAcknowledge", "dhole.agent.maersk-alerts.acknowledge", null),
            ("MaerskRecoveryEndpoints", "root", "Get", "/maersk/profiles/{profileId:guid}/health", "MaerskProfileHealth", "dhole.agent.maersk-profiles.view-health", "ExecutionsView"),
            ("MaerskRecoveryEndpoints", "root", "Get", "/maersk/executions/waiting", "MaerskWaitingExecutions", "dhole.agent.maersk-executions.view-waiting", "BrowserProfilesView"),
            ("MaerskRecoveryEndpoints", "root", "Post", "/maersk/executions/{executionId:guid}/resume", "MaerskResumeExecution", "dhole.agent.maersk-executions.resume", "ExecutionsCreate"),
            ("ProductionGenerationEndpoints", "group", "Get", "/", "RuntimeGenerationsView", "dhole.agent.runtime-generations.view", "BrowserProfilesView"),
            ("ProductionGenerationEndpoints", "group", "Post", "/register", "RuntimeGenerationsRegister", "dhole.agent.runtime-generations.register", null),
            ("ProductionGenerationEndpoints", "group", "Post", "/requests", "RuntimeGenerationsRequest", "dhole.agent.runtime-generations.request-change", null),
            ("ProductionGenerationEndpoints", "group", "Put", "/rules/{code}", "RuntimeGenerationsEditRule", "dhole.agent.runtime-generations.edit-rule", null),
            ("ProductionGenerationWebActionsEndpoints", "actions", "Get", "/", "RuntimeActionsView", "dhole.agent.runtime-actions.view", "BrowserProfilesView"),
            ("ProductionGenerationWebActionsEndpoints", "actions", "Post", "/", "RuntimeActionsExecute", "dhole.agent.runtime-actions.execute", null),
            ("StandbyAuthenticationEndpoints", "group", "Get", "/", "StandbyAuthenticationView", "dhole.agent.standby-authentication.view", null),
            ("StandbyAuthenticationEndpoints", "group", "Post", "/{generation}/viewer/access", "StandbyViewerAccess", "dhole.agent.standby-authentication.viewer-access", null),
            ("StandbyAuthenticationEndpoints", "group", "Get", "/credentials", "StandbyCredentialsView", "dhole.agent.standby-authentication.view-credentials", null),
            ("StandbyAuthenticationEndpoints", "group", "Post", "/{generation}/prepare", "StandbyPrepare", "dhole.agent.standby-authentication.prepare", null),
            ("StandbyAuthenticationEndpoints", "group", "Post", "/{generation}/inspect", "StandbyInspect", "dhole.agent.standby-authentication.inspect", null),
            ("StandbyAuthenticationEndpoints", "group", "Post", "/{generation}/restart", "StandbyRestart", "dhole.agent.standby-authentication.restart", null),
            ("StandbyAuthenticationEndpoints", "group", "Post", "/{generation}/complete", "StandbyComplete", "dhole.agent.standby-authentication.complete", null),
        };
        Assert.AreEqual(expected.Length, expected.Select(x => x.Scope).Distinct(StringComparer.Ordinal).Count());
        foreach (var item in expected)
        {
            Assert.AreEqual(item.Scope, type.GetField(item.Constant, BindingFlags.Public | BindingFlags.Static)!.GetRawConstantValue() as string);
            var source = File.ReadAllText(Path.Combine(dir!.FullName, "src", "Dhole.Agent.Api", "Endpoints", item.File + ".cs"));
            var prefix = item.Group + ".Map" + item.Method + "(\"" + item.Route + "\",";
            var start = source.IndexOf(prefix, StringComparison.Ordinal);
            Assert.IsTrue(start >= 0, prefix);
            var remainder = source[start..];
            var policy = ".RequireScope(AgentScopeNames." + item.Constant + ")";
            var policyIndex = remainder.IndexOf(policy, StringComparison.Ordinal);
            Assert.IsTrue(policyIndex >= 0, prefix);
            Assert.IsFalse(remainder[..policyIndex].Contains(".RequireScope(", StringComparison.Ordinal), prefix);
            if (item.Secondary is not null)
                StringAssert.Contains(remainder[policyIndex..].Split(';')[0], ".RequireScope(AgentScopeNames." + item.Secondary + ")");
        }
    }
}
