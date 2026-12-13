using CustomCodeFramework.Api.Responses;
using CustomCodeFramework.Cqrs.Commands;
using CustomCodeFramework.Cqrs.Dispatching;
using CustomCodeFramework.Cqrs.Queries;
using Dhole.Agent.Api.Authorization;
using Dhole.Agent.Api.Extensions;
using Dhole.Agent.Application.Agents;
using Dhole.Agent.Application.Runtime;
using Dhole.Agent.Application.Abstractions.Repositories;
using Dhole.Agent.Application.Abstractions.Runtime;
using Dhole.Agent.Application.ExtractionProfiles;
using Dhole.Agent.Contracts.Agents;
using Dhole.Agent.Contracts.ExtractionProfiles;
using Dhole.Agent.Domain.Agents;
using Dhole.Agent.Persistence.DbContexts;
using Dhole.Agent.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Agent.Api.Endpoints;

public static class AgentEndpoints
{
    public static IEndpointRouteBuilder MapAgentEndpoints(this IEndpointRouteBuilder app)
    {
        var root=app.MapGroup("/api/agents").WithTags("Agents").RequireAuthorization();
        root.MapProductionGenerationEndpoints();
        root.MapStandbyAuthenticationEndpoints();

        var providers=root.MapGroup("/providers");
        providers.MapGet("/",async(IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentProviderDto>>.Ok(await d.DispatchAsync(new GetAgentProvidersQuery(),ct)))).RequireScope(AgentScopeNames.ProvidersList);
        providers.MapGet("/{id:guid}",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetAgentProviderByIdQuery(id),ct),h)).RequireScope(AgentScopeNames.ProvidersDetail);
        providers.MapPost("/",async(CreateAgentProviderRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateAgentProviderCommand(r.Code,r.Name,ParseEnum<AgentProviderType>(r.ProviderType),r.BaseUrl,ParseEnum<AgentExecutionStrategy>(r.DefaultExecutionStrategy),r.IsSystem,r.MetadataJson,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ProvidersCreate);
        providers.MapPut("/{id:guid}",async(Guid id,UpdateAgentProviderRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateAgentProviderCommand(id,r.Name,ParseEnum<AgentProviderType>(r.ProviderType),r.BaseUrl,ParseEnum<AgentExecutionStrategy>(r.DefaultExecutionStrategy),r.MetadataJson,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ProvidersEdit);
        providers.MapPatch("/{id:guid}/active",async(Guid id,SetActiveRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new SetAgentProviderActiveCommand(id,r.IsActive,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ProvidersSetActive);

        var defs=root.MapGroup("/definitions");
        defs.MapGet("/",async(Guid? providerId,IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentDefinitionDto>>.Ok(await d.DispatchAsync(new GetAgentDefinitionsQuery(providerId),ct)))).RequireScope(AgentScopeNames.DefinitionsList);
        defs.MapGet("/{id:guid}",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetAgentDefinitionByIdQuery(id),ct),h)).RequireScope(AgentScopeNames.DefinitionsDetail);
        defs.MapPost("/",async(CreateAgentDefinitionRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateAgentDefinitionCommand(r.ProviderId,r.Code,r.Name,r.Description,ParseEnum<AgentActionType>(r.ActionType),ParseEnum<AgentExecutionStrategy>(r.ExecutionStrategy),r.ConfigurationJson,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.DefinitionsCreate);
        defs.MapPut("/{id:guid}",async(Guid id,UpdateAgentDefinitionRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateAgentDefinitionCommand(id,r.Name,r.Description,ParseEnum<AgentActionType>(r.ActionType),ParseEnum<AgentExecutionStrategy>(r.ExecutionStrategy),r.ConfigurationJson,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.DefinitionsEdit);
        defs.MapPatch("/{id:guid}/active",async(Guid id,SetActiveRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new SetAgentDefinitionActiveCommand(id,r.IsActive,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.DefinitionsSetActive);

        var creds=root.MapGroup("/credentials");
        creds.MapGet("/",async(Guid? providerId,IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentCredentialDto>>.Ok(await d.DispatchAsync(new GetAgentCredentialsQuery(providerId),ct)))).RequireScope(AgentScopeNames.CredentialsList);
        creds.MapGet("/{id:guid}",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetAgentCredentialByIdQuery(id),ct),h)).RequireScope(AgentScopeNames.CredentialsDetail);
        creds.MapPost("/",async(CreateAgentCredentialRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateAgentCredentialCommand(r.ProviderId,r.Name,r.Username,r.Password,r.AdditionalSecretsJson,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.CredentialsCreate);
        creds.MapPut("/{id:guid}",async(Guid id,UpdateAgentCredentialRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateAgentCredentialCommand(id,r.Name,r.Username,r.Password,r.AdditionalSecretsJson,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.CredentialsEdit);
        creds.MapPatch("/{id:guid}/active",async(Guid id,SetActiveRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new SetAgentCredentialActiveCommand(id,r.IsActive,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.CredentialsSetActive);
        creds.MapPost("/{id:guid}/verify",async(Guid id,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new VerifyAgentCredentialCommand(id),ct),h)).RequireScope(AgentScopeNames.CredentialsVerifyAction);

        var extractionProfiles=root.MapGroup("/extraction-profiles");
        extractionProfiles.MapGet("/",async(IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentExtractionProfileDto>>.Ok(await d.DispatchAsync(new GetAgentExtractionProfilesQuery(),ct)))).RequireScope(AgentScopeNames.ExtractionProfilesView);
        extractionProfiles.MapGet("/{id:guid}",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetAgentExtractionProfileByIdQuery(id),ct),h)).RequireScope(AgentScopeNames.ExtractionProfilesViewDetail);
        extractionProfiles.MapPost("/",async(CreateAgentExtractionProfileRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateAgentExtractionProfileCommand(r.ProviderId,r.CredentialId,r.Name,r.Description,r.BaseUrl,r.LoginUrl,r.AuthenticationSuccessUrl,r.SearchUrl,r.PromptTemplate,ParseEnum<AgentExecutionStrategy>(r.ExecutionStrategy),r.ParserKey,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExtractionProfilesCreate);
        extractionProfiles.MapPut("/{id:guid}",async(Guid id,UpdateAgentExtractionProfileRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateAgentExtractionProfileCommand(id,r.CredentialId,r.Name,r.Description,r.BaseUrl,r.LoginUrl,r.AuthenticationSuccessUrl,r.SearchUrl,r.PromptTemplate,ParseEnum<AgentExecutionStrategy>(r.ExecutionStrategy),r.ParserKey,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExtractionProfilesEdit);
        extractionProfiles.MapPatch("/{id:guid}/active",async(Guid id,SetActiveRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new SetAgentExtractionProfileActiveCommand(id,r.IsActive,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExtractionProfilesSetActive);
        extractionProfiles.MapDelete("/{id:guid}",async(Guid id,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new DeleteAgentExtractionProfileCommand(id,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExtractionProfilesDelete);

        var extractionRoutes=root.MapGroup("/extraction-profiles/{profileId:guid}/routes");
        extractionRoutes.MapGet("/",async(Guid profileId,IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentExtractionRouteDto>>.Ok(await d.DispatchAsync(new GetExtractionRoutesQuery(profileId),ct)))).RequireScope(AgentScopeNames.RoutesView);
        extractionRoutes.MapPost("/",async(Guid profileId,SaveAgentExtractionRouteRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateExtractionRouteCommand(profileId,r,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.RoutesCreate);
        extractionRoutes.MapPut("/{routeId:guid}",async(Guid profileId,Guid routeId,SaveAgentExtractionRouteRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateExtractionRouteCommand(profileId,routeId,r,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.RoutesEdit);
        extractionRoutes.MapDelete("/{routeId:guid}",async(Guid profileId,Guid routeId,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new DeleteExtractionRouteCommand(profileId,routeId,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.RoutesDelete);

        var extractionEquipment=root.MapGroup("/extraction-profiles/{profileId:guid}/equipment");
        extractionEquipment.MapGet("/",async(Guid profileId,IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentExtractionEquipmentDto>>.Ok(await d.DispatchAsync(new GetExtractionEquipmentQuery(profileId),ct)))).RequireScope(AgentScopeNames.EquipmentView);
        extractionEquipment.MapPost("/",async(Guid profileId,SaveAgentExtractionEquipmentRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateExtractionEquipmentCommand(profileId,r,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.EquipmentCreate);
        extractionEquipment.MapPut("/{equipmentId:guid}",async(Guid profileId,Guid equipmentId,SaveAgentExtractionEquipmentRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateExtractionEquipmentCommand(profileId,equipmentId,r,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.EquipmentEdit);
        extractionEquipment.MapDelete("/{equipmentId:guid}",async(Guid profileId,Guid equipmentId,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new DeleteExtractionEquipmentCommand(profileId,equipmentId,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.EquipmentDelete);

        var endpointCaptures=root.MapGroup("/extraction-profiles/{profileId:guid}/captures");
        endpointCaptures.MapGet("/",async(Guid profileId,IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentEndpointCaptureDto>>.Ok(await d.DispatchAsync(new GetEndpointCapturesQuery(profileId),ct)))).RequireScope(AgentScopeNames.CaptureRulesView);
        endpointCaptures.MapPost("/",async(Guid profileId,SaveAgentEndpointCaptureRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateEndpointCaptureCommand(profileId,r,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.CaptureRulesCreate);
        endpointCaptures.MapPut("/{captureId:guid}",async(Guid profileId,Guid captureId,SaveAgentEndpointCaptureRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateEndpointCaptureCommand(profileId,captureId,r,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.CaptureRulesEdit);
        endpointCaptures.MapDelete("/{captureId:guid}",async(Guid profileId,Guid captureId,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new DeleteEndpointCaptureCommand(profileId,captureId,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.CaptureRulesDelete);
        endpointCaptures.MapPost("/{captureId:guid}/test",async(Guid profileId,Guid captureId,TestAgentEndpointCaptureRequest r,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new TestEndpointCaptureQuery(profileId,captureId,r),ct),h)).RequireScope(AgentScopeNames.CaptureRulesTest);

        var extractionFields=root.MapGroup("/extraction-profiles/{profileId:guid}/fields");
        extractionFields.MapGet("/",async(Guid profileId,IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentExtractionFieldDto>>.Ok(await d.DispatchAsync(new GetExtractionFieldsQuery(profileId),ct)))).RequireScope(AgentScopeNames.ExtractionFieldsView);
        extractionFields.MapPost("/",async(Guid profileId,SaveAgentExtractionFieldRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateExtractionFieldCommand(profileId,r,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExtractionFieldsCreate);
        extractionFields.MapPut("/{fieldId:guid}",async(Guid profileId,Guid fieldId,SaveAgentExtractionFieldRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateExtractionFieldCommand(profileId,fieldId,r,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExtractionFieldsEdit);
        extractionFields.MapDelete("/{fieldId:guid}",async(Guid profileId,Guid fieldId,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new DeleteExtractionFieldCommand(profileId,fieldId,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExtractionFieldsDelete);

        extractionProfiles.MapPost("/{profileId:guid}/prompt-preview",async(Guid profileId,AgentPromptPreviewRequest r,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetAgentPromptPreviewQuery(profileId,r),ct),h)).RequireScope(AgentScopeNames.ExtractionProfilesPromptPreview);

        var profiles=root.MapGroup("/browser-profiles");
        profiles.MapGet("/", async (Guid? providerId, IQueryDispatcher d, ServiceDbContext db, CancellationToken ct) =>
        {
            var all = await d.DispatchAsync(new GetBrowserProfilesQuery(providerId), ct);
            var generation = await MaerskGenerationProfileScope.GetActiveAsync(db, ct);
            var prefix = MaerskGenerationProfileScope.Prefix(generation);
            var maerskIds = await db.AgentProviders.AsNoTracking()
                .Where(p => p.Code == "MAERSK")
                .Select(p => p.Id).ToListAsync(ct);
            var visible = all.Where(p =>
                !maerskIds.Contains(p.ProviderId) ||
                p.ProfileKey.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToArray();
            return Results.Ok(ApiResponse<IReadOnlyCollection<BrowserProfileDto>>.Ok(visible));
        }).RequireScope(AgentScopeNames.BrowserProfilesList);
        profiles.MapGet("/{id:guid}",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetBrowserProfileByIdQuery(id),ct),h)).RequireScope(AgentScopeNames.BrowserProfilesDetail);
        profiles.MapPost("/",async(CreateBrowserProfileRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateBrowserProfileCommand(r.ProviderId,r.CredentialId,r.Name,r.ProfileKey,r.StoragePath,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.BrowserProfilesCreate);
        profiles.MapPost("/{id:guid}/authenticate",async(Guid id,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new AuthenticateBrowserProfileCommand(id,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.BrowserProfilesAuthenticateAction);
        profiles.MapPost("/{id:guid}/repair-session",async(Guid id,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new RepairBrowserProfileSessionCommand(id,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.BrowserProfilesRepairSession);

        // Operators must attest that provider verification has been completed;
        // a cooldown alone never clears CAPTCHA, 403 or rate limiting.
        var circuit=root.MapGroup("/maersk-circuit");
        circuit.MapGet("/{providerId:guid}", async (Guid providerId,
            IAgentProviderRepository providers, IMaerskCircuitBreaker breaker,
            CancellationToken ct) =>
        {
            var provider = await providers.GetByIdAsync(providerId, ct);
            if (provider is null || !provider.Code.Equals("MAERSK", StringComparison.OrdinalIgnoreCase))
                return Results.NotFound();
            return Results.Ok(await breaker.GetAsync(providerId, ct));
        }).RequireScope(AgentScopeNames.BrowserProfilesView);

        // Unlike rate-search executions, a single explicitly requested
        // authentication-only execution is allowed while the provider circuit
        // remains Open. Never changes the circuit or the existing Chromium files.
        circuit.MapPost("/{providerId:guid}/viewer/access", StandbyViewerGateway.IssueActiveAsync)
            .RequireScope(AgentScopeNames.BrowserProfilesAuthenticate);

        circuit.MapPost("/{providerId:guid}/verify-session", async (
            Guid providerId, VerifyOriginalMaerskSessionRequest request,
            HttpContext http, ServiceDbContext db, IMaerskCircuitBreaker breaker,
            CancellationToken ct) =>
        {
            var actorId = http.GetCurrentUserId();
            if (actorId is null || actorId.Value == Guid.Empty)
                return Results.Unauthorized();

            var provider = await db.AgentProviders.AsNoTracking().FirstOrDefaultAsync(
                x => x.Id == providerId && x.Code == "MAERSK" && !x.IsDeleted && x.IsActive, ct);
            if (provider is null) return Results.NotFound();

            var state = await breaker.GetAsync(providerId, ct);
            // Manual verification never bypasses the remote provider challenge.
            // Its single authorized worker job can inspect the original profile
            // even while the *internal* circuit is Disabled or operator-Open.
            if (!((state.State == "Open" && state.RequiresOperator)
                  || state.State is "Disabled" or "Closed"))
                return Results.Conflict(new { code = "maersk_verification_unavailable",
                    error = "Manual verification is not permitted in this circuit state." });

            var credential = await db.AgentCredentials.AsNoTracking().FirstOrDefaultAsync(
                x => x.Id == request.CredentialId && x.ProviderId == providerId
                     && !x.IsDeleted && x.IsActive, ct);
            if (credential is null)
                return Results.BadRequest(new { code = "maersk_verification_credential_missing" });

            var generation = await MaerskGenerationProfileScope.GetActiveAsync(db, ct);
            var profilePrefix = MaerskGenerationProfileScope.Prefix(generation);
            var activeSince = await db.Database.SqlQueryRaw<DateTime>(
                "SELECT updated_at_utc AS \"Value\" FROM agent.runtime_generation_state WHERE singleton=true")
                .SingleAsync(ct);
            var profileRoot = $"/data/browser-profiles/MAERSK/{credential.Id:N}";
            var profiles = await db.BrowserProfiles
                .Where(x => x.ProviderId == providerId && !x.IsDeleted && x.IsActive
                            && x.ProfileKey.StartsWith(profilePrefix))
                .ToListAsync(ct);
            if (profiles.Any(x => x.CredentialId != credential.Id
                                  || x.StoragePath != profileRoot
                                  || x.Status == BrowserProfileStatus.ResetRequested))
                return Results.Conflict(new { code = "maersk_verification_profile_conflict",
                    error = "The original persistent browser profile requires operator review." });

            var definition = await db.AgentDefinitions.FirstOrDefaultAsync(
                x => x.Code == MaerskSessionVerification.DefinitionCode, ct);
            if (definition is not null
                && (definition.ProviderId != providerId
                    || definition.ActionType != AgentActionType.Authenticate
                    || definition.ExecutionStrategy != AgentExecutionStrategy.BrowserNetworkCapture
                    || definition.IsDeleted || !definition.IsActive))
                return Results.Conflict(new { code = "maersk_verification_definition_conflict" });

            // Return the existing in-flight verification rather than generating
            // concurrent attempts against the provider or the same browser.
            if (definition is not null)
            {
                var pending = await db.AgentExecutions.AsNoTracking()
                    .Where(x => x.AgentDefinitionId == definition.Id
                              && x.CreatedBy == actorId.Value.ToString()
                              && x.CreatedAtUtc >= activeSince
                             && x.ProviderId == providerId
                             && x.CredentialId == credential.Id
                             && x.InputJson == MaerskSessionVerification.InputJson
                             && (x.Status == AgentExecutionStatus.Queued
                                 || x.Status == AgentExecutionStatus.Running))
                    .OrderByDescending(x => x.CreatedAtUtc)
                    .Select(x => x.Id).FirstOrDefaultAsync(ct);
                if (pending != Guid.Empty)
                    return Results.Accepted($"/api/agents/executions/{pending}",
                        new { executionId = pending, status = "QueuedOrRunning",
                              circuit = state.State, verificationOnly = true,
                              activeGeneration = generation, noVncPort = 6080 });
            }

            if (profiles.Count == 0)
            {
                db.BrowserProfiles.Add(BrowserProfile.Create(
                    providerId, credential.Id, $"Maersk {generation} - Chromium profile",
                    $"{profilePrefix}{credential.Id:N}", profileRoot, actorId));
            }

            if (definition is null)
            {
                definition = AgentDefinition.Create(providerId,
                    MaerskSessionVerification.DefinitionCode, "Maersk original session verification",
                    "Explicit operator authentication only; no price search, retries or circuit reset",
                    AgentActionType.Authenticate, AgentExecutionStrategy.BrowserNetworkCapture,
                    null, actorId);
                db.AgentDefinitions.Add(definition);
            }

            var execution = AgentExecution.Create(definition.Id, providerId,
                null, credential.Id, AgentExecutionType.Manual, 1000,
                MaerskSessionVerification.InputJson, 1,
                Guid.NewGuid().ToString("N"), createdBy: actorId);
            execution.Queue(actorId);
            db.AgentExecutions.Add(execution);
            await db.SaveChangesAsync(ct);
            return Results.Accepted($"/api/agents/executions/{execution.Id}",
                new { executionId = execution.Id, status = "Queued", circuit = state.State,
                      verificationOnly = true, browserProfileStatus = "AwaitingManualVerification",
                       activeGeneration = generation, noVncPort = 6080 });
        }).RequireScope(AgentScopeNames.BrowserProfilesAuthenticate);

        circuit.MapPost("/{providerId:guid}/reset", async (Guid providerId,
            ResetMaerskCircuitRequest request, HttpContext context,
            IAgentProviderRepository providers, IMaerskCircuitBreaker breaker,
            ServiceDbContext db, CancellationToken ct) =>
        {
            var actorId = context.GetCurrentUserId();
            if (actorId is null || actorId.Value == Guid.Empty)
                return Results.Unauthorized();
            var provider = await providers.GetByIdAsync(providerId, ct);
            if (provider is null || !provider.Code.Equals("MAERSK", StringComparison.OrdinalIgnoreCase))
                return Results.NotFound();
            if (!request.VerifiedWithProvider || string.IsNullOrWhiteSpace(request.Reason)
                || request.Reason.Trim().Length < 12 || request.Reason.Length > 1000)
                return Results.BadRequest(new { error = "Explicit verified provider clearance and a reason of 12–1000 characters are required." });
            // Never bypass provider restrictions or reset without authenticated
            // browser evidence. A missing profile is a normal, actionable 409.
            // The transactional breaker revalidates these gates on the actual reset.
            var circuitState = await breaker.GetAsync(providerId, ct);
            var profileGeneration = await MaerskGenerationProfileScope.GetActiveAsync(db, ct);
            var activeProfilePrefix = MaerskGenerationProfileScope.Prefix(profileGeneration);
            if (circuitState.State is "Open" or "HalfOpen"
                && circuitState.RequiresOperator)
            {
                var registered = await db.BrowserProfiles.AsNoTracking().AnyAsync(
                    p => p.ProviderId == providerId && !p.IsDeleted && p.IsActive
                         && p.ProfileKey.StartsWith(activeProfilePrefix), ct);
                if (!registered)
                    return Results.Conflict(new
                    {
                        code = "maersk_circuit_reset_profile_missing",
                        error = "No active persistent browser profile is registered for Maersk. Authenticate the original provider session and register the verified profile before resetting the circuit."
                    });

                var restrictedAt = await db.MaerskCircuits.AsNoTracking()
                    .Where(x => x.ProviderId == providerId)
                    .Select(x => x.UpdatedAtUtc)
                    .SingleOrDefaultAsync(ct);
                var now = DateTime.UtcNow;
                var verified = await db.BrowserProfiles.AsNoTracking().AnyAsync(
                    p => p.ProviderId == providerId && !p.IsDeleted && p.IsActive
                         && p.ProfileKey.StartsWith(activeProfilePrefix)
                         && p.Status == BrowserProfileStatus.Authenticated
                         && p.LastLoginAt.HasValue
                         && p.LastLoginAt.Value > restrictedAt
                         && p.LastLoginAt.Value <= now
                         && (!p.SessionExpiresAt.HasValue || p.SessionExpiresAt.Value > now), ct);
                var unsafeProfile = await db.BrowserProfiles.AsNoTracking().AnyAsync(
                    p => p.ProviderId == providerId && !p.IsDeleted && p.IsActive
                         && p.ProfileKey.StartsWith(activeProfilePrefix)
                         && (p.Status == BrowserProfileStatus.Blocked
                             || p.Status == BrowserProfileStatus.Expired
                             || p.Status == BrowserProfileStatus.ResetRequested), ct);
                if (!verified || unsafeProfile)
                    return Results.Conflict(new
                    {
                        code = "maersk_circuit_reset_verification_pending",
                        error = "An original Maersk browser profile has not been authenticated since the restriction, or another active profile remains blocked."
                    });
            }
            var reset = await breaker.ResetByOperatorAsync(
                providerId, actorId.Value, request.Reason, request.VerifiedWithProvider, ct);
            return reset
                ? Results.Ok(new { reset = true, providerId })
                : Results.Conflict(new { error = "Circuit is not open, is disabled, or the provider still has an active execution." });
        }).RequireScope(AgentScopeNames.BrowserProfilesAuthenticate);

        var schedules=root.MapGroup("/schedules");
        schedules.MapGet("/",async(IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentScheduleDto>>.Ok(await d.DispatchAsync(new GetAgentSchedulesQuery(),ct)))).RequireScope(AgentScopeNames.SchedulesList);
        schedules.MapGet("/{id:guid}",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetAgentScheduleByIdQuery(id),ct),h)).RequireScope(AgentScopeNames.SchedulesDetail);
        schedules.MapPost("/",async(CreateAgentScheduleRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateAgentScheduleCommand(r.Name,r.AgentDefinitionId,r.ProviderId,r.CredentialId,r.ExtractionProfileId,ParseEnum<AgentScheduleType>(r.ScheduleType),r.CronExpression,r.IntervalMinutes,r.ExecuteAt,r.Timezone,r.InputJson,r.MaxRetries,r.TimeoutSeconds,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.SchedulesCreateAction);
        schedules.MapPut("/{id:guid}",async(Guid id,UpdateAgentScheduleRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new UpdateAgentScheduleCommand(id,r.Name,r.CredentialId,r.ExtractionProfileId,ParseEnum<AgentScheduleType>(r.ScheduleType),r.CronExpression,r.IntervalMinutes,r.ExecuteAt,r.Timezone,r.InputJson,r.MaxRetries,r.TimeoutSeconds,r.NextExecutionAt,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.SchedulesEdit);
        schedules.MapPatch("/{id:guid}/active",async(Guid id,SetActiveRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new SetAgentScheduleActiveCommand(id,r.IsActive,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.SchedulesSetActive);
        schedules.MapPost("/{id:guid}/run",async(Guid id,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new RunAgentScheduleCommand(id,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.SchedulesRun);

        var executions=root.MapGroup("/executions");
        executions.MapGet("/",async(int? take,string? status,IQueryDispatcher d,CancellationToken ct)=>Results.Ok(ApiResponse<IReadOnlyCollection<AgentExecutionDto>>.Ok(await d.DispatchAsync(new GetAgentExecutionsQuery(take??50,string.IsNullOrWhiteSpace(status)?null:ParseEnum<AgentExecutionStatus>(status)),ct)))).RequireScope(AgentScopeNames.ExecutionsList);
        executions.MapGet("/{id:guid}",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetAgentExecutionByIdQuery(id),ct),h)).RequireScope(AgentScopeNames.ExecutionsDetail);
        executions.MapGet("/{id:guid}/prompt",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetExecutionPromptSnapshotQuery(id),ct),h)).RequireScope(AgentScopeNames.ExecutionsPrompt);
        executions.MapGet("/{id:guid}/result",async(Guid id,IQueryDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new GetAgentExecutionResultQuery(id),ct),h)).RequireScope(AgentScopeNames.ExecutionsResult);
        executions.MapPost("/",async(CreateAgentExecutionRequest r,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CreateAgentExecutionCommand(r.AgentDefinitionId,r.ProviderId,r.CredentialId,r.Priority,r.InputJson,r.MaxAttempts,r.CorrelationId,r.TraceId,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExecutionsCreateAction);
        executions.MapPost("/{id:guid}/cancel",async(Guid id,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CancelAgentExecutionCommand(id,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExecutionsCancelAction);

        executions.MapPost("/cancel-queued",async(Guid providerId,ICommandDispatcher d,HttpContext h,CancellationToken ct)=>EndpointResults.FromResult(await d.DispatchAsync(new CancelQueuedProviderExecutionsCommand(providerId,h.GetCurrentUserId()),ct),h)).RequireScope(AgentScopeNames.ExecutionsCancelQueued);

        root.MapMaerskOperationsEndpoints();
        root.MapMaerskRecoveryEndpoints();

        return app;
    }

    private static TEnum ParseEnum<TEnum>(string value) where TEnum : struct, Enum
    {
        if (Enum.TryParse<TEnum>(value, true, out var parsed)) return parsed;
        throw new BadHttpRequestException($"Invalid {typeof(TEnum).Name}: {value}");
    }

    private sealed record SetActiveRequest(bool IsActive);
    private sealed record VerifyOriginalMaerskSessionRequest(Guid CredentialId);
    private sealed record ResetMaerskCircuitRequest(string Reason, bool VerifiedWithProvider);
}
