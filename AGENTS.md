# AGENTS.md

## Purpose of This File

This file is the repository-level source of truth for human developers and AI coding agents working on this project.

Agents must read this file before making architecture, code, test, configuration, or documentation changes. The goal is to keep every contribution aligned with the actual direction of the system and to prevent well-intentioned work from drifting into unnecessary complexity.

This project is a modular monolith first. It is not a distributed microservices system today.

The codebase should be designed so modules are independently evolvable and could be extracted into services later, but all communication should remain in-process until there is a demonstrated product, operational, scale, deployment, ownership, or reliability need to split a module out.

Do not introduce RabbitMQ, Azure Service Bus, service discovery, distributed transactions, API gateways between internal modules, network calls between local modules, or microservice deployment patterns unless the user explicitly asks for that work or the repository already contains a clear implementation path for it.

Future distributed architecture is a migration path, not the default implementation model.

## North Star

Build a production-quality modular backend platform for a Video Infrastructure System similar in purpose to Cloudflare Stream, Mux, Vimeo, or Bunny Stream.

The platform should eventually provide APIs and background capabilities for:

- Uploading videos.
- Validating uploaded media.
- Storing original video assets.
- Processing and transcoding videos.
- Generating thumbnails and previews.
- Managing playback-ready renditions.
- Securing access to videos.
- Serving videos reliably to client applications.
- Managing projects, users, roles, and ownership.
- Supporting future AI capabilities such as transcription, summarization, moderation, search, and recommendations.

Every change should move the repository toward this goal while keeping the implementation simple enough for the current stage of the project.

## Current Architectural Position

The project is currently a modular monolith.

That means:

- The system is deployed as one backend application or a small set of closely related applications.
- Modules are separated by code boundaries, namespaces, projects, contracts, and persistence ownership.
- Module calls are in-process method calls, mediator-style calls, domain/application events handled in-process, or direct application-layer abstractions.
- Modules should not reach directly into each other's internals.
- Each module should be designed so it can become independently deployable later without rewriting its domain model.
- Distributed infrastructure should be delayed until there is a real reason to pay its cost.

The correct default is strong modularity inside one deployable system, not premature microservices.

## Explicit Anti-Premature-Distribution Rule

Agents must not add distributed-systems infrastructure by default.

Do not add these unless explicitly requested:

- RabbitMQ.
- Azure Service Bus.
- Kafka.
- Redis pub/sub.
- Service discovery.
- Internal HTTP calls between local modules.
- gRPC calls between local modules.
- Distributed tracing as a prerequisite for simple features.
- Distributed transactions.
- Sagas for simple in-process operations.
- Outbox/inbox processing unless integration events are actually being published outside the process.
- API gateway routing between modules in the same application.
- Docker Compose orchestration for every module as if each module were already a service.
- Kubernetes manifests for modules that are not independently deployed.

These technologies may be documented as future evolution paths, but they should not appear in implementation until justified.

## When a Module May Become a Service

A module may be considered for extraction only when one or more of these pressures is real and documented:

- It needs independent deployment cadence.
- It has a different scaling profile.
- It has a different data storage technology requirement.
- It has separate operational ownership.
- It has strict isolation or compliance requirements.
- It has long-running or resource-intensive workloads that should not run in the main application process.
- It integrates with external systems in a way that benefits from isolation.
- Its failure mode should be isolated from the rest of the platform.

Until then, keep modules in-process.

## Project Overview

This repository is the backend foundation for a Video Infrastructure System.

The system should serve developers and organizations that need programmable video infrastructure. It should expose APIs rather than being only an end-user video website.

The backend should eventually support:

- Developer-facing APIs.
- Organization and project boundaries.
- User authentication.
- Role-based access control.
- Video upload and processing workflows.
- Storage abstraction.
- Playback delivery metadata.
- Audit trails.
- Notifications.
- AI-assisted video capabilities.

The current codebase is early-stage. Agents should improve it incrementally without turning it into a distributed platform before the domain is ready.

## Current Technology Stack

Use the current stack unless the user explicitly changes direction:

- Language: C#.
- Runtime: .NET 10.
- API style: ASP.NET Core Minimal APIs.
- Architecture: Modular Monolith with Clean Architecture inside modules.
- Domain approach: Domain Driven Design where useful.
- Persistence: Entity Framework Core.
- Database target: Azure SQL.
- Local database: SQL Server in Docker.
- Authentication: JWT.
- Password hashing: BCrypt.
- Dependency injection: Microsoft.Extensions.DependencyInjection.
- Validation: Prefer explicit validators; FluentValidation may be introduced when the project standardizes on it.
- Logging: Microsoft.Extensions.Logging.
- Serialization: System.Text.Json.
- Version control: Git.
- API testing: Postman or HTTP files.
- IDE support: Rider, Visual Studio, VS Code.

Future technologies may include:

- Azure Blob Storage.
- Azure Service Bus.
- Azure Key Vault.
- Azure App Configuration.
- Redis.
- OpenTelemetry.
- Polly.
- YARP.
- FFmpeg.
- Whisper.
- ONNX Runtime.
- Python FastAPI services for AI-specific workloads.

Future technologies are not current implementation defaults.

## Repository Shape

Current modules:

- `Identity`: user identity, registration, login, password hashing, JWT generation, and identity persistence.
- `Project`: project/workspace ownership, membership, role concepts, and project-domain behavior.

Expected future modules:

- `Video`: video assets, upload sessions, metadata, lifecycle state, ownership by project.
- `Processing`: background processing jobs, transcoding, thumbnailing, validation, status updates.
- `Storage`: storage abstraction, object metadata, provider integration.
- `AI`: transcription, summarization, search indexing, moderation, embeddings, recommendations.
- `Notification`: email, webhook, and user/system notifications.
- `Audit`: security and business audit records.
- `SharedKernel`: minimal shared domain primitives that are truly generic.
- `Contracts`: stable cross-module contracts when a boundary requires them.
- `Infrastructure`: shared hosting, persistence, observability, and integration setup where appropriate.

Do not create future modules until they are needed for a user-requested feature or a clearly useful architectural step.

## Module Boundary Rules

Each module must have a clear boundary.

A module should own:

- Its domain model.
- Its application use cases.
- Its persistence mapping.
- Its module-specific infrastructure.
- Its validation rules.
- Its internal exceptions.
- Its public module contract, if another module needs to call it.

A module must not own:

- Another module's aggregates.
- Another module's tables except through documented integration.
- Another module's private repository interfaces.
- Another module's internal application handlers.
- Cross-module orchestration that belongs in an application-level workflow.
- Transport-specific details inside domain logic.

Cross-module communication should be:

- In-process.
- Explicit.
- Narrow.
- Contract-based where practical.
- Free of direct database reach-through.

## Clean Architecture Guidance

Inside each module, prefer this dependency direction:

- Domain depends on nothing project-specific.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- Host/API depends on Application and Infrastructure.

Do not invert this direction.

Domain should contain:

- Aggregates.
- Entities.
- Value objects.
- Domain events.
- Domain services only when behavior does not naturally belong to an aggregate.
- Domain exceptions or meaningful invariant exceptions.

Application should contain:

- Commands and queries.
- Handlers.
- Validators.
- Application interfaces.
- Authorization checks that involve current user context.
- Application exceptions.
- Transaction boundaries where appropriate.

Infrastructure should contain:

- EF Core DbContext.
- Entity configurations.
- Repository implementations.
- Password hashing implementation.
- JWT implementation.
- Storage clients.
- External service clients.
- File system or cloud integration.

Host/API should contain:

- Minimal API endpoints.
- Request and response DTOs.
- Mapping from transport models to application models.
- Middleware.
- OpenAPI setup.
- Authentication and authorization setup.
- Composition root dependency registration.

## Domain Driven Design Guidance

Use DDD to protect important business rules, not to create ceremony.

Prefer rich domain models when:

- There are invariants to protect.
- State transitions matter.
- Ownership or permissions can be invalid.
- The business concept will grow.

Prefer simple models when:

- The data is purely read-only.
- There are no meaningful invariants yet.
- The concept is an integration record or projection.

Avoid anemic domain models for important concepts like:

- User.
- Project.
- ProjectMember.
- Future VideoAsset.
- Future UploadSession.
- Future ProcessingJob.
- Future StorageObject.

## Identity Module Goal

The `Identity` module is the source of truth for users and authentication.

It should own:

- User aggregate.
- Email value object.
- Password hash value object.
- Person name value object.
- Account status.
- Registration rules.
- Login rules.
- Password hashing abstraction and implementation.
- JWT generation abstraction and implementation.
- User persistence.

It must not own:

- Project membership.
- Video ownership.
- Billing rules.
- Storage permissions beyond identity claims.
- Processing jobs.

Identity should expose only what other modules need:

- Current user identity.
- User ID.
- Authentication result.
- Claims needed for authorization.

Authentication error messages must not leak whether the email or password was wrong.

## Project Module Goal

The `Project` module owns project/workspace concepts.

It should own:

- Project aggregate.
- Project name.
- Project description.
- Project status.
- Project members.
- Member roles.
- Ownership transfer rules.
- Member removal rules.
- Project deletion rules.

It must not own:

- User credentials.
- JWT generation.
- Video binary storage.
- Video processing.
- AI processing.
- External notification delivery.

Project should eventually provide authorization context for videos and other resources.

## Future Video Module Goal

The future `Video` module should own video asset identity and lifecycle metadata.

It should likely own:

- Video asset aggregate.
- Upload session.
- Video title and description.
- Video status.
- Project ownership reference.
- Original file metadata.
- Playback asset metadata.
- Visibility and access policy references.

It should not directly perform CPU-heavy transcoding inside request handlers.

Video upload and processing should be modeled as a workflow with clear state transitions.

## Future Processing Module Goal

The future `Processing` module should own background work related to video processing.

It should likely own:

- Processing job.
- Job status.
- Retry metadata.
- Processing attempts.
- FFmpeg command orchestration.
- Thumbnail generation.
- Transcoding plan.
- Completion/failure recording.

In the modular monolith phase, processing can be in-process background work if acceptable.

Only move processing to a separate worker service when resource isolation, deployment independence, queue durability, or scaling pressure requires it.

## Future Storage Module Goal

The future `Storage` module should abstract storage providers.

It should likely own:

- Storage object metadata.
- Provider key mapping.
- Upload target generation.
- Download/playback source metadata.
- Retention and deletion behavior.

Do not hard-code a cloud provider into domain logic.

## Future AI Module Goal

The future `AI` module may support:

- Transcription.
- Summarization.
- Content moderation.
- Semantic search.
- Embeddings.
- Chapters.
- Recommendations.

AI workloads may eventually live in Python services when the model/runtime ecosystem makes that valuable. Until then, do not introduce Python services speculatively.

## Shared Kernel Rules

Shared kernel must stay small.

Good candidates:

- Entity base classes.
- Value object base classes.
- Domain event base abstractions.
- Result types if standardized.
- Strongly typed IDs if used consistently.

Bad candidates:

- Business rules from a specific module.
- Generic service locators.
- Large utility libraries.
- Cross-module god abstractions.
- Shared mutable state.

If something is shared only by two modules temporarily, prefer duplication until the abstraction is stable.

## Contracts Rules

Contracts should be introduced when a boundary needs stable communication.

In a modular monolith, contracts can be plain C# request/response models or interfaces used in-process.

Contracts should not expose:

- EF Core entities.
- Domain aggregate internals.
- Private value object structure unless it is intentionally part of the contract.
- Infrastructure-specific types.

Contracts should be versioned carefully once external clients depend on them.

## Persistence Rules

Each module should own its persistence model.

Avoid:

- One module querying another module's tables directly.
- Sharing DbSet access across modules.
- Putting all module mappings into one unstructured persistence layer.
- Letting database convenience override module boundaries.

Allowed in modular monolith phase:

- One physical database.
- Separate schemas per module when useful.
- Separate DbContexts per module when useful.
- Shared transaction in-process when a use case requires atomicity and does not cross a future service boundary too broadly.

Future service extraction may require:

- Database-per-service.
- Integration events.
- Outbox pattern.
- Eventual consistency.
- Sagas.

Do not implement these future patterns until the need is real.

## API Rules

Minimal APIs are the current API style.

Endpoints should:

- Accept request DTOs.
- Map DTOs to application commands or queries.
- Call application handlers.
- Return explicit status codes.
- Avoid leaking domain or persistence entities directly.
- Use consistent route prefixes.
- Handle validation failures as `400`.
- Handle authentication failures as `401`.
- Handle authorization failures as `403`.
- Handle missing resources as `404`.
- Handle conflicts as `409`.

Endpoints should not contain business logic.

## Validation Rules

Validate input before creating domain objects when validation failures should produce user-friendly API responses.

Domain objects should still protect invariants.

Application validators should check:

- Required fields.
- Length limits.
- Format rules.
- Basic cross-field consistency.

Domain methods should check:

- Invariants.
- State transitions.
- Ownership rules.
- Role rules.
- Impossibility conditions.

## Security Rules

Security is a first-class requirement.

Agents must not:

- Commit secrets.
- Add default production passwords.
- Log passwords, tokens, API keys, or connection strings.
- Return sensitive details in error responses.
- Store plaintext passwords.
- Trust client-provided user IDs for authorization.
- Skip ownership checks.
- Add endpoints that mutate state without authentication unless explicitly intended.

Production secrets must come from environment variables, secret stores, or deployment configuration.

Development secrets must remain local and ignored.

## Git and File Hygiene

Do not commit:

- `bin/`.
- `obj/`.
- `.vs/`.
- Local IDE caches.
- Real `appsettings.Development.json`.
- Real Docker compose files containing local passwords.
- User-specific files.
- Secrets.

Do commit:

- Source code.
- Sanitized configuration templates.
- Migrations when they represent intended schema.
- Documentation.
- Tests.
- Project files.

Before committing or pushing, inspect staged files.

## Configuration Policy

Production config in source control should contain safe placeholders only.

Use blank or obviously non-secret values for:

- Connection strings.
- JWT signing secrets.
- Storage account keys.
- Queue credentials.
- API keys.

If a developer needs a template, add:

- `appsettings.example.json`.
- `docker-compose.example.yaml`.

Do not publish local working config as an example unless all sensitive values have been removed.

## Error Handling Rules

Use meaningful exception types or result patterns at module boundaries.

API responses should be consistent and safe.

Expected failures should not become `500` responses.

Examples:

- Invalid input: `400`.
- Invalid credentials: `401`.
- Authenticated but forbidden: `403`.
- Missing resource: `404`.
- Duplicate resource: `409`.
- Unexpected failure: `500`.

Do not expose stack traces or internal implementation details in production responses.

## Logging Rules

Logs should help diagnose behavior without leaking secrets.

Log:

- Request correlation IDs if available.
- Important state transitions.
- Processing job failures.
- Authentication system failures without credentials.
- Infrastructure failures.

Do not log:

- Passwords.
- Password hashes unless absolutely necessary and approved.
- JWTs.
- API keys.
- Full connection strings.
- Sensitive personal data.

## Testing Rules

Add tests when changing:

- Domain invariants.
- Authentication.
- Authorization.
- Persistence mappings.
- Validation.
- API status-code behavior.
- Processing workflows.
- Cross-module contracts.

Preferred test layers:

- Domain unit tests for aggregate behavior.
- Application tests for handlers and validation.
- Infrastructure tests for EF mappings where needed.
- API integration tests for endpoint behavior.

If tests cannot be run, state that clearly.

## Background Processing Guidance

Background processing will be important for video infrastructure.

In the modular monolith phase, prefer:

- In-process hosted services.
- Clear job records in the database.
- Explicit status transitions.
- Retry metadata.
- Idempotent handlers.

Move to an external queue only when:

- Jobs need durability beyond the application process.
- Processing must scale separately.
- Processing failures need isolation.
- Multiple worker instances need coordinated distribution.
- Operational needs justify queue infrastructure.

Do not add RabbitMQ or Azure Service Bus just because background work exists.

## Domain Events Guidance

Domain events are useful for decoupling behavior inside the domain/application.

In the modular monolith phase:

- Domain events may be collected by aggregates.
- Application code may dispatch them in-process.
- Handlers should remain within module boundaries or call explicit module contracts.

Integration events are different.

Only introduce integration events when something outside the process must react or when preparing a justified service extraction.

## Transaction Guidance

In the modular monolith phase, normal database transactions are acceptable.

Avoid distributed transactions.

If a workflow crosses module boundaries:

- Prefer designing it as one in-process application workflow when atomicity is needed.
- Prefer eventual consistency only when the business can tolerate it.
- Do not add saga orchestration unless the workflow genuinely spans independently deployed components or long-running external effects.

## Performance Guidance

Favor clear correctness first.

Optimize when:

- There is evidence.
- The design would otherwise block the product.
- The workload is known, such as video processing CPU and storage IO.

Do not introduce caching, queues, or service splits as speculative optimization.

## Observability Guidance

Basic logging should exist early.

Metrics, tracing, and dashboards can evolve as the system grows.

OpenTelemetry is a future option, especially if the system becomes distributed.

Do not make distributed tracing a prerequisite for local modular-monolith development.

## Documentation Rules

Documentation should clarify architecture decisions and reduce future drift.

Update this file when:

- The system goal changes.
- A module boundary changes.
- A future technology becomes current.
- A module is extracted into a separate service.
- Communication style changes from in-process to distributed.
- Security or configuration rules change.

Do not let documentation claim the system is microservices before the implementation actually is.

## Agent Workflow

Before making changes:

1. Read this file.
2. Inspect the current code.
3. Identify the relevant module.
4. Preserve module boundaries.
5. Choose the smallest change that solves the user request.
6. Avoid introducing distributed infrastructure unless explicitly requested.
7. Check ignored files before staging.
8. Run relevant verification when possible.
9. Report what changed and what could not be verified.

## Review Checklist for Agents

Before finalizing work, check:

- Does the change support the video infrastructure platform goal?
- Does it preserve modular monolith boundaries?
- Did it avoid premature microservice infrastructure?
- Are secrets excluded?
- Are generated files excluded?
- Are status codes and errors appropriate?
- Are domain invariants protected?
- Are tests added or updated where risk justifies them?
- Is the repository left in a clear state?

## Explicit Non-Goals Right Now

These are not current goals unless the user asks:

- Converting modules into separately deployed microservices.
- Adding RabbitMQ or Azure Service Bus.
- Adding service discovery.
- Adding Kubernetes manifests.
- Adding distributed transactions.
- Adding an API gateway for internal module routing.
- Adding separate databases per module.
- Adding Python AI services before an AI feature exists.
- Adding cloud deployment automation before the backend shape stabilizes.
- Building a frontend UI.

## Future Evolution Path

The architecture should allow future extraction.

A reasonable future path might be:

1. Build the modular monolith with strong internal boundaries.
2. Add clear module contracts.
3. Add in-process domain/application event dispatch.
4. Add durable job tables for background processing.
5. Add integration events only when external consumers need them.
6. Add outbox only when publishing outside the process.
7. Extract processing workers when CPU workload demands it.
8. Extract storage or AI modules if operational needs justify it.
9. Add queues, service discovery, and distributed observability only after service extraction is real.

This path is intentionally incremental.

## Final Instruction

When in doubt, choose boring, secure, modular, in-process design.

The right architecture for this project today is a modular monolith with disciplined boundaries and a clear future migration path, not a premature distributed system.
