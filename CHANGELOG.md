## [2.4.5] - 2026-12-15

- Align component and native build metadata with coordinated Dhole 7.9.5 recovery; preserve existing application behavior and require CI/staging before production promotion.

## [2.4.4] - 2026-12-14

- Add local functional worker readiness from actual queue scans, concurrent lease renewals, schedule cycles, Outbox and Redis Streams. No change to generation handoff, Maersk circuit, lease ownership, or execution policy. Protected deployment and CI/staging pending.

## [2.4.3] - 2026-12-13

- Guard the explicitly requested staging rollout with an exact release-image check and synthetic 1, 48 and 96 KiB header probes before worker activation. Keep the 128 KiB limit, protected backups, host lease and rollback; no production generation change. CI and staging pending.

## [2.4.2] - 2026-12-13

- Align HTTP/1 and HTTP/2 request header limits with the bounded 128 KiB granular JWT budget used by Gateway and Auth. Retain all existing authorization, realtime and request body limits. CI/staging pending.

## [2.4.1] - 2026-12-13 (reconciliation candidate)

- Reconcile master 1.6.3 with granular authorization candidate; retain production branch guard, action read permission, host lease and deployment SLO telemetry. Preserve existing candidate scopes. CI and coordinated staging pending.

## [2.4.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 53: assign 22 unique runtime, circuit, recovery and standby endpoint scopes; preserve six secondary legacy prerequisites, signed viewer transport, operator attestations, CQRS and recovery controls.

## [2.3.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 52: Segregate 18 execution, schedule and browser profile endpoints; preserve handlers and existing circuit, viewer and realtime policies. Add exact endpoint regression checks.

## [2.2.0] - 2026-12-12 (partial candidate; not deployable)

- Segregate 24 extraction profile, route, equipment, capture, field and prompt endpoints; retain CQRS, domain validation and existing realtime behavior. Extend route scope regression.

## [2.1.1] - 2026-12-12 (partial candidate; not deployable)

- Add regression coverage for exact provider, definition and credential endpoint scope mappings.

## [2.1.0] - 2026-12-12 (partial candidate; not deployable)

- Segregate 16 provider, definition and credential endpoints; retain existing CQRS, credential protection, realtime and non-migrated profile policies. No new endpoints or provider calls.

## [2.0.0] - 2026-12-12 (partial candidate; not deployable)

- Batch 45: breaking authorization for Agent internal route inventory; require a dedicated machine capability bound to the registered agents route prefix. Preserve provider, credentials, executions, scheduling, viewer tickets, Hermes, gRPC and realtime contracts. Coordinated Gateway CI and authenticated staging pending; reconcile master-only deployment changes before production promotion.

## [1.6.3] - 2026-12-01

- Selectively backport dedicated production runner, guarded host lease and SLO telemetry. Retain active generation, protected backups and exact SHA validation; keep generation-specific build on host. Preserve existing master business baseline.

## [1.6.2] - 2026-12-01

- Route staging and production release jobs (including prod2 and standby API-only deployments) to dedicated runner pools; exclusive shared-host lease protects Hermes, backups, migrations and rollback. Remove per-deployment image pruning; retain all release gates.

## [1.6.1] - 2026-12-01

- Use warm base-image and BuildKit cache for staging pushes, manual upstream refresh, and record 300-second deployment SLO including queue. Retain mandatory backup, queue drain, schema, readiness and rollback gates; do not impose a hard timeout on protected recovery.

## [1.6.0] - 2026-11-16 (Inventario protegido para API Manager)

- MINOR DH-20261116-API-ROUTES-DEFAULTS-165: expone catálogo runtime de rutas por JWT con integrations.thirdparty.manage; no publica ni habilita operaciones externas.
- Conserva scopes, permisos, seguridad e inventario realtime; oculta endpoints internos y credenciales.

## [1.5.0] - 2026-11-14 (API Manager discovery)

- MINOR: inventario HTTP de Agent disponible para el administrador de integraciones autenticado, sin cambiar acciones ni autenticación de operaciones.
- Global Dhole 1.56.0; preserva Hermes y realtime.

# Changelog

## [1.4.0] - 2026-11-09 (NotificationsHub universal realtime pilot; candidate)

- MINOR: retain domain Outbox/REST producer and scoped access under the existing NotificationsHub delivery model; CustomCodeFramework untouched.
- Ecosystem candidate 1.14.0 / 16 Dhole repositories, release `rt-20261107-01` in isolated branch `feature/rt-notificationshub-20261109-01`.
- Staging deployment, operational audit and final integration remain pending. Production flags OFF.


## [1.3.6] - 2026-11-08 (Dhole realtime coordinated hardening)

- PATCH 1.13.15 ecosystem release alignment with F2/F6 AOF read-only checks and F10 branch-preservation fix. Service candidate unchanged; realtime flags OFF and gates F6–F10 not formally approved.



## [1.3.5] - 2026-11-08 (F9 review candidate)

- PATCH SemVer global 1.13.14 para excepción F3 en revisión de F9. Mantiene gates formales, flags OFF y prohibición de despliegue hasta verificar staging y durabilidad.



## [1.3.4] - 2026-11-08 (candidato F3)

- Sincronización PATCH de la versión global 1.13.13 correspondiente al ensayo WSS/Traefik de DholeApiGateway; sin nuevas modificaciones funcionales ni despliegue.



## [1.3.3] - 2026-11-08 (F6/F9 staging-audit candidate)

- Sincroniza Dhole Realtime `rt-20261107-01` a versión global `1.13.12` tras incorporar auditoría real de persistencia en staging. PATCH 1.3.2 → 1.3.3; no modifica rutas, eventos, datos, contratos REST ni flags. No se fusiona hasta completar gates formales.



## [1.3.2] - 2026-11-08 (candidato F9, sin publicar)

- Sincroniza release global `rt-20261107-01` a `1.13.11` tras resolver los hallazgos de CI de Config, Reports y Gateway. Bump PATCH de DholeAgentService `1.3.1` a `1.3.2`, sin modificar REST, eventos, precios ni datos; flags realtime OFF y PR F9 aún DRAFT.



## [1.3.1] - 2026-11-08 (candidato F9, sin publicación)

- Sincroniza metadatos de versión global del batch Dhole Realtime `rt-20261107-01` a `1.13.10`; actualización PATCH independiente de DholeAgentService `1.3.0` → `1.3.1`. No cambia contratos REST, datos, lógica de negocio ni flags; requiere gates F0–F8 y CI de SHA final antes de merge.



## [1.3.0] - 2026-11-08 (candidato F6.12, NO LIBERADO)

- F6.12: eventos mínimos de cambios en ejecuciones, definiciones y programaciones del agente integrados en el mismo EF SaveChanges del Outbox existente.
- Evento independiente por recurso y stream dedicado; no transmite credenciales, datos privados, contenido de publicaciones, cuerpos ni URLs internas. REST autorizado es la única fuente de snapshots de datos.
- Requiere todos los flags de aprobación del release, apagados por defecto. Se añade CI de contrato y compilación; SemVer componente 1.2.2 → 1.3.0 y global candidato 1.13.0 sin despliegue.


## [1.2.2] - 2026-11-05

- Soporta despliegues controlados en la generación activa prod3, con backups, rollback y comprobaciones de exclusividad del Worker.
- Reintenta la clonación de infraestructura ante fallos DNS transitorios.


### Notas conservadas de master


- Admite prod3 como Worker activo con backups, rollback y verificación de exclusividad.
- Clonación resiliente de DholeSystem ante errores DNS transitorios.



## [1.2.1] - 2026-11-05

- Automatiza el deploy master con selección del Worker activo prod1/prod2, snapshots y rollback.
- Retira despliegue legacy de producción tras staging; mantiene aislamiento de workers y preflight.
- Incrementa SemVer nativo y manifiesto global 1.3.1.


### Notas conservadas de master


- Deploy Agent automático por push a master sin activación del Worker legacy.
- Verifica generación activa prod1/prod2, SHA exacto, backups, restauración y salud antes de cambiar procesos.
- Alinea metadatos nativos SemVer al release global Dhole 1.3.1.


## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
