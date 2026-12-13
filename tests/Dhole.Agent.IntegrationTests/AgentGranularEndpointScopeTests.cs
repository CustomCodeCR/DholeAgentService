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
        };
        Assert.AreEqual(expected.Length, expected.Select(x => x.Scope).Distinct(StringComparer.Ordinal).Count());
        foreach (var item in expected)
        {
            var constant = type.GetField(item.Constant, BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(constant, item.Constant);
            Assert.AreEqual(item.Scope, constant!.GetRawConstantValue() as string);
            var prefix = item.Group + ".Map" + item.Method + "(\"" + item.Route + "\",";
            var line = source.Single(x => x.TrimStart().StartsWith(prefix, StringComparison.Ordinal));
            StringAssert.Contains(line, ".RequireScope(AgentScopeNames." + item.Constant + ")");
        }
    }
}
