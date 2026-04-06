<!-- GSD:project-start source:PROJECT.md -->
## Project

**CryptoExchange — Modular Monolith Template**

Kripto para borsası domain'i üzerinden .NET Modular Monolith mimarisini öğretmek ve referans olarak kullanılmak üzere tasarlanmış bir iskelet proje. Vertical Slice Architecture ve "Boring Architecture" prensibiyle, gerçekçi ama basit örnekler içeren bir template. Hedef kitle: Modular Monolith pattern'ini kripto domain'inde uygulamak isteyen .NET geliştiricileri.

**Core Value:** Solution derlenip çalışan örnek endpoint'ler üzerinden Modular Monolith + Vertical Slice Architecture'ı somut olarak göstermek — gerçekçi bir kripto borsası domain'iyle.

### Constraints

- **Tech Stack**: .NET 8/9+ Minimal APIs — Doküman gereksinimi
- **ORM**: EF Core Code-First (MSSQL) — Doküman gereksinimi  
- **Messaging**: Wolverine (Outbox + Kafka) — MediatR yerine
- **No AutoMapper**: Manuel DTO mapping zorunlu — Boring Architecture
- **No MediatR**: Wolverine Dispatcher kullanılacak — Boring Architecture
- **Validation**: FluentValidation — Doküman gereksinimi
- **Caching**: Redis IDistributedCache — Doküman gereksinimi
- **Documentation**: Scalar — Doküman gereksinimi
<!-- GSD:project-end -->

<!-- GSD:stack-start source:STACK.md -->
## Technology Stack

Technology stack not yet documented. Will populate after codebase mapping or first phase.
<!-- GSD:stack-end -->

<!-- GSD:conventions-start source:CONVENTIONS.md -->
## Conventions

Conventions not yet established. Will populate as patterns emerge during development.
<!-- GSD:conventions-end -->

<!-- GSD:architecture-start source:ARCHITECTURE.md -->
## Architecture

Architecture not yet mapped. Follow existing patterns found in the codebase.
<!-- GSD:architecture-end -->

<!-- GSD:workflow-start source:GSD defaults -->
## GSD Workflow Enforcement

Before using Edit, Write, or other file-changing tools, start work through a GSD command so planning artifacts and execution context stay in sync.

Use these entry points:
- `/gsd-quick` for small fixes, doc updates, and ad-hoc tasks
- `/gsd-debug` for investigation and bug fixing
- `/gsd-execute-phase` for planned phase work

Do not make direct repo edits outside a GSD workflow unless the user explicitly asks to bypass it.
<!-- GSD:workflow-end -->



<!-- GSD:profile-start -->
## Developer Profile

> Profile not yet configured. Run `/gsd-profile-user` to generate your developer profile.
> This section is managed by `generate-claude-profile` -- do not edit manually.
<!-- GSD:profile-end -->
