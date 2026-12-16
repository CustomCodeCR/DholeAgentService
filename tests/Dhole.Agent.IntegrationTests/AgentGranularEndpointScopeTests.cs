using System.Reflection;
using Dhole.Agent.Api.Endpoints;

namespace Dhole.Agent.IntegrationTests;

[TestClass]
public sealed class AgentGranularEndpointScopeTests
{
    // Source-level contract checks complement runtime authentication tests; no provider calls.
    [TestMethod]
    public void EachCatalogEndpointHasItsOwnExactScope()
    {
        var assembly = typeof(AgentEndpoints).Assembly;
        var type = assembly.GetType("Dhole.Agent.Api.Authorization.AgentScopeNames", true)!;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "DholeAgentService.slnx")))
            dir = dir.Parent;
        Assert.IsNotNull(dir, "Repository source required for route contract test.");
        var source = File.ReadAllLines(Path.Combine(dir!.FullName, "src", "Dhole.Agent.Api", "Endpoints", "AgentEndpoints.cs"));
        var expected = new (string Group, string Method, string Route, string Constant, string Scope)[]
        {
            ("providers", "Get", "/", "ProvidersList", "dhole.agent.providers.view"),
            ("providers", "Get", "/{id:guid}", "ProvidersDetail", "dhole.agent.providers.view-detail"),
            ("providers", "Post", "/", "ProvidersCreate", "dhole.agent.providers.create"),
            ("providers", "Put", "/{id:guid}", "ProvidersEdit", "dhole.agent.providers.edit"),
            ("providers", "Patch", "/{id:guid}/active", "ProvidersSetActive", "dhole.agent.providers.set-active"),
            ("defs", "Get", "/", "DefinitionsList", "dhole.agent.definitions.view"),
            ("defs", "Get", "/{id:guid}", "DefinitionsDetail", "dhole.agent.definitions.view-detail"),
            ("defs", "Post", "/", "DefinitionsCreate", "dhole.agent.definitions.create"),
            ("defs", "Put", "/{id:guid}", "DefinitionsEdit", "dhole.agent.definitions.edit"),
            ("defs", "Patch", "/{id:guid}/active", "DefinitionsSetActive", "dhole.agent.definitions.set-active"),
            ("creds", "Get", "/", "CredentialsList", "dhole.agent.credentials.view"),
            ("creds", "Get", "/{id:guid}", "CredentialsDetail", "dhole.agent.credentials.view-detail"),
            ("creds", "Post", "/", "CredentialsCreate", "dhole.agent.credentials.create"),
            ("creds", "Put", "/{id:guid}", "CredentialsEdit", "dhole.agent.credentials.edit"),
            ("creds", "Patch", "/{id:guid}/active", "CredentialsSetActive", "dhole.agent.credentials.set-active"),
            ("creds", "Post", "/{id:guid}/verify", "CredentialsVerifyAction", "dhole.agent.credentials.verify"),
            ("extractionProfiles", "Get", "/", "ExtractionProfilesView", "dhole.agent.extraction-profiles.view"),
            ("extractionProfiles", "Get", "/{id:guid}", "ExtractionProfilesViewDetail", "dhole.agent.extraction-profiles.view-detail"),
            ("extractionProfiles", "Post", "/", "ExtractionProfilesCreate", "dhole.agent.extraction-profiles.create"),
            ("extractionProfiles", "Put", "/{id:guid}", "ExtractionProfilesEdit", "dhole.agent.extraction-profiles.edit"),
            ("extractionProfiles", "Patch", "/{id:guid}/active", "ExtractionProfilesSetActive", "dhole.agent.extraction-profiles.set-active"),
            ("extractionProfiles", "Delete", "/{id:guid}", "ExtractionProfilesDelete", "dhole.agent.extraction-profiles.delete"),
            ("extractionProfiles", "Post", "/{profileId:guid}/prompt-preview", "ExtractionProfilesPromptPreview", "dhole.agent.extraction-profiles.prompt-preview"),
            ("extractionRoutes", "Get", "/", "RoutesView", "dhole.agent.routes.view"),
            ("extractionRoutes", "Post", "/", "RoutesCreate", "dhole.agent.routes.create"),
            ("extractionRoutes", "Put", "/{routeId:guid}", "RoutesEdit", "dhole.agent.routes.edit"),
            ("extractionRoutes", "Delete", "/{routeId:guid}", "RoutesDelete", "dhole.agent.routes.delete"),
            ("extractionEquipment", "Get", "/", "EquipmentView", "dhole.agent.equipment.view"),
            ("extractionEquipment", "Post", "/", "EquipmentCreate", "dhole.agent.equipment.create"),
            ("extractionEquipment", "Put", "/{equipmentId:guid}", "EquipmentEdit", "dhole.agent.equipment.edit"),
            ("extractionEquipment", "Delete", "/{equipmentId:guid}", "EquipmentDelete", "dhole.agent.equipment.delete"),
            ("endpointCaptures", "Get", "/", "CaptureRulesView", "dhole.agent.capture-rules.view"),
            ("endpointCaptures", "Post", "/", "CaptureRulesCreate", "dhole.agent.capture-rules.create"),
            ("endpointCaptures", "Put", "/{captureId:guid}", "CaptureRulesEdit", "dhole.agent.capture-rules.edit"),
            ("endpointCaptures", "Delete", "/{captureId:guid}", "CaptureRulesDelete", "dhole.agent.capture-rules.delete"),
            ("endpointCaptures", "Post", "/{captureId:guid}/test", "CaptureRulesTest", "dhole.agent.capture-rules.test"),
            ("extractionFields", "Get", "/", "ExtractionFieldsView", "dhole.agent.extraction-fields.view"),
            ("extractionFields", "Post", "/", "ExtractionFieldsCreate", "dhole.agent.extraction-fields.create"),
            ("extractionFields", "Put", "/{fieldId:guid}", "ExtractionFieldsEdit", "dhole.agent.extraction-fields.edit"),
            ("extractionFields", "Delete", "/{fieldId:guid}", "ExtractionFieldsDelete", "dhole.agent.extraction-fields.delete"),
            ("profiles", "Get", "/", "BrowserProfilesList", "dhole.agent.browser-profiles.view"),
            ("profiles", "Get", "/{id:guid}", "BrowserProfilesDetail", "dhole.agent.browser-profiles.view-detail"),
            ("profiles", "Post", "/", "BrowserProfilesCreate", "dhole.agent.browser-profiles.create"),
            ("profiles", "Post", "/{id:guid}/authenticate", "BrowserProfilesAuthenticateAction", "dhole.agent.browser-profiles.authenticate"),
            ("profiles", "Post", "/{id:guid}/repair-session", "BrowserProfilesRepairSession", "dhole.agent.browser-profiles.repair-session"),
            ("schedules", "Get", "/", "SchedulesList", "dhole.agent.schedules.view"),
            ("schedules", "Get", "/{id:guid}", "SchedulesDetail", "dhole.agent.schedules.view-detail"),
            ("schedules", "Post", "/", "SchedulesCreateAction", "dhole.agent.schedules.create"),
            ("schedules", "Put", "/{id:guid}", "SchedulesEdit", "dhole.agent.schedules.edit"),
            ("schedules", "Patch", "/{id:guid}/active", "SchedulesSetActive", "dhole.agent.schedules.set-active"),
            ("schedules", "Post", "/{id:guid}/run", "SchedulesRun", "dhole.agent.schedules.execute"),
            ("executions", "Get", "/", "ExecutionsList", "dhole.agent.executions.view"),
            ("executions", "Get", "/{id:guid}", "ExecutionsDetail", "dhole.agent.executions.view-detail"),
            ("executions", "Get", "/{id:guid}/prompt", "ExecutionsPrompt", "dhole.agent.executions.view-prompt"),
            ("executions", "Get", "/{id:guid}/result", "ExecutionsResult", "dhole.agent.executions.view-result"),
            ("executions", "Post", "/", "ExecutionsCreateAction", "dhole.agent.executions.create"),
            ("executions", "Post", "/{id:guid}/cancel", "ExecutionsCancelAction", "dhole.agent.executions.cancel"),
            ("executions", "Post", "/cancel-queued", "ExecutionsCancelQueued", "dhole.agent.executions.cancel-queued"),
        };
        Assert.AreEqual(expected.Length, expected.Select(x => x.Scope).Distinct(StringComparer.Ordinal).Count());
        foreach (var item in expected)
        {
            var constant = type.GetField(item.Constant, BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(constant, item.Constant);
            Assert.AreEqual(item.Scope, constant!.GetRawConstantValue() as string);
            var prefix = item.Group + ".Map" + item.Method + "(\"" + item.Route + "\",";
            var line = source.Single(x => x.TrimStart().StartsWith(prefix, StringComparison.Ordinal));
            var mapping = line;
            if (item.Group == "profiles" && item.Method == "Get" && item.Route == "/")
            {
                var start = Array.IndexOf(source, line);
                mapping = string.Join("\n", source.Skip(start).TakeWhile((x, i) => i == 0 || !x.TrimStart().StartsWith("profiles.Map", StringComparison.Ordinal)));
            }
            StringAssert.Contains(mapping, ".RequireScope(AgentScopeNames." + item.Constant + ")");
        }
    }
}
