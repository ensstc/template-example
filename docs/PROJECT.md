# CryptoExchange — Modular Monolith Template

## What This Is

Kripto para borsası domain'i üzerinden .NET Modular Monolith mimarisini öğretmek ve referans olarak kullanılmak üzere tasarlanmış bir iskelet proje. Vertical Slice Architecture ve "Boring Architecture" prensibiyle, gerçekçi ama basit örnekler içeren bir template. Hedef kitle: Modular Monolith pattern'ini kripto domain'inde uygulamak isteyen .NET geliştiricileri.

## Core Value

Solution derlenip çalışan örnek endpoint'ler üzerinden Modular Monolith + Vertical Slice Architecture'ı somut olarak göstermek — gerçekçi bir kripto borsası domain'iyle.

## Requirements

### Validated

<!-- Shipped and confirmed valuable. -->

(None yet — ship to validate)

- [x] Solution yapısı BankingSystem.Sln formatında, modüler klasör yapısıyla oluşturulmalı (Validated in Phase 1: Foundation)
- [x] Shared projesi: Result Pattern, Events, Exceptions, Constants, Integration Contracts (Validated in Phase 1: Foundation)
- [x] Docker Compose: Kafka + MSSQL (geliştirme ortamı) (Validated in Phase 1: Foundation)
- [x] FluentValidation ile request doğrulama (Validated in Phase 1: Foundation)

### Active

<!-- Current scope. Building toward these. -->

- [ ] Wallet modülü: Domain, Application, Infrastructure katmanlarıyla (bakiye yönetimi)
- [ ] Trade modülü: Domain, Application, Infrastructure katmanlarıyla (al/sat emirleri)
- [ ] Market modülü: Domain, Application, Infrastructure katmanlarıyla (piyasa verileri)
- [ ] Her modülün kendi EF Core DbContext'i ve şeması olmalı
- [ ] Wolverine entegrasyonu: Handler, Outbox pattern, Kafka konfigürasyonu
- [ ] Scalar ile API dokümantasyonu
- [ ] Redis IDistributedCache entegrasyonu
- [ ] Modüller arası iletişim Integration Contracts ile (Shared interface'ler)
- [ ] Manuel DTO mapping (Constructor veya Static Mapping)
- [ ] Örnek vertical slice: PlaceOrder (Trade endpoint → Wolverine Handler → Wallet bakiye kontrolü → Outbox event)

### Out of Scope

<!-- Explicit boundaries. Includes reasoning to prevent re-adding. -->

- AutoMapper kullanımı — Boring Architecture prensibi, explicit mapping tercih ediliyor
- MediatR kullanımı — Wolverine zaten Dispatcher rolünü üstleniyor
- Authentication/Authorization — Template amacıyla gereksiz karmaşıklık
- Frontend/UI — Sadece backend API template
- Gerçek kripto borsası iş kuralları (order matching engine vb.) — Basit örnekler yeterli
- Unit/Integration testler — İlk aşamada kapsam dışı, iskelet odaklı

## Current State

Phase 1 (Foundation) complete — Proje iskeleti, docker compose altyapısı ve Shared katmanı Result/Exception base class'ları ile ayağa kaldırıldı.

## Context

- Orijinal doküman bankacılık sektörü için yazılmış, kripto borsası domain'ine adapte edildi
- Modüller: Wallet (Balance), Trade (Order), Market (piyasa verileri)
- Her modül: ModuleName.Domain, ModuleName.Application, ModuleName.Infrastructure alt projelerine sahip
- Wolverine hem uygulama içi Dispatcher (MediatR alternatifi) hem Kafka entegrasyonu hem Outbox pattern için kullanılacak
- Amacı production-ready bir uygulama değil, mimari pattern'leri gösteren çalışır bir template

## Constraints

- **Tech Stack**: .NET 8/9+ Minimal APIs — Doküman gereksinimi
- **ORM**: EF Core Code-First (MSSQL) — Doküman gereksinimi  
- **Messaging**: Wolverine (Outbox + Kafka) — MediatR yerine
- **No AutoMapper**: Manuel DTO mapping zorunlu — Boring Architecture
- **No MediatR**: Wolverine Dispatcher kullanılacak — Boring Architecture
- **Validation**: FluentValidation — Doküman gereksinimi
- **Caching**: Redis IDistributedCache — Doküman gereksinimi
- **Documentation**: Scalar — Doküman gereksinimi

## Key Decisions

<!-- Decisions that constrain future work. Add throughout project lifecycle. -->

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Kripto borsası domain'i kullanmak | Bankacılık yerine daha modern ve ilgi çekici bir domain | — Pending |
| 3 modül: Wallet, Trade, Market | Yeterli karmaşıklıkta modüller arası iletişimi göstermek için | — Pending |
| Docker Compose ile Kafka + MSSQL | Geliştirme ortamını tek komutla ayağa kaldırmak | — Pending |
| Wolverine'i hem Dispatcher hem Outbox hem Kafka için kullanmak | Tek araçla tüm messaging ihtiyaçlarını karşılamak | — Pending |

## Evolution

This document evolves at phase transitions and milestone boundaries.

**After each phase transition** (via `/gsd-transition`):
1. Requirements invalidated? → Move to Out of Scope with reason
2. Requirements validated? → Move to Validated with phase reference
3. New requirements emerged? → Add to Active
4. Decisions to log? → Add to Key Decisions
5. "What This Is" still accurate? → Update if drifted

**After each milestone** (via `/gsd-complete-milestone`):
1. Full review of all sections
2. Core Value check — still the right priority?
3. Audit Out of Scope — reasons still valid?
4. Update Context with current state

---
*Last updated: 2026-04-05 after Phase 1*
