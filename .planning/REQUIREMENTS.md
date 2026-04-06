# Requirements: CryptoExchange Modular Monolith Template

**Defined:** 2026-04-05
**Core Value:** Solution derlenip çalışan örnek endpoint'ler üzerinden Modular Monolith + Vertical Slice Architecture'ı somut olarak göstermek — gerçekçi bir kripto borsası domain'iyle.

## v1 Requirements

### Core Architecture & Infrastructure
- [ ] **CORE-01**: Solution yapısı BankingSystem.Sln formatında, modüler klasör yapısıyla oluşturulmalı
- [ ] **CORE-02**: Docker Compose ortamında Kafka ve MSSQL ayağa kaldırılmalı
- [ ] **CORE-03**: Scalar kullanılarak API dokümantasyonu yapılandırılmalı
- [ ] **CORE-04**: Redis IDistributedCache entegrasyonu projeye eklenmeli
- [ ] **CORE-05**: Wolverine entegrasyonu tamamlanmalı (Handler, Outbox pattern, Kafka konfigürasyonu)

### Shared Project
- [ ] **SHRD-01**: Result Pattern sınıfları (Result, Result<T>) oluşturulmalı
- [ ] **SHRD-02**: Base Event, Exception ve sabitle (Constants) tanımlanmalı
- [ ] **SHRD-03**: Modüller arası iletişim için Integration Contracts (interface'ler) tanımlanmalı
- [ ] **SHRD-04**: FluentValidation altyapısı kurulmalı

### Wallet Module
- [ ] **WALL-01**: Wallet modülü fiziki katmanlara (Domain, Application, Infrastructure) ayrılmalı
- [ ] **WALL-02**: Wallet için kendi şemasına sahip EF Core DbContext oluşturulmalı
- [ ] **WALL-03**: Bakiye okuma/yönetimi entity ve endpointleri oluşturulmalı
- [ ] **WALL-04**: Manuel DTO mapping prensibi ctor/static üzerinden uygulanmalı

### Trade Module
- [ ] **TRAD-01**: Trade modülü fiziki katmanlara (Domain, Application, Infrastructure) ayrılmalı
- [ ] **TRAD-02**: Trade için kendi şemasına sahip EF Core DbContext oluşturulmalı
- [ ] **TRAD-03**: Al/sat emirlerini yöneten endpoint'ler oluşturulmalı
- [ ] **TRAD-04**: "PlaceOrder" örnek vertical slice akışı tamamlanmalı (Trade endpoint → Wolverine Handler → Wallet bakiye kontrolü → Outbox event)

### Market Module
- [ ] **MRKT-01**: Market modülü fiziki katmanlara (Domain, Application, Infrastructure) ayrılmalı
- [ ] **MRKT-02**: Market için kendi şemasına sahip EF Core DbContext oluşturulmalı
- [ ] **MRKT-03**: Piyasa verilerini (örn: fiyat listesi) sağlayan endpoint'ler eklenmeli

## v2 Requirements

(Deferred to future implementation phases)

## Out of Scope

| Feature | Reason |
|---------|--------|
| AutoMapper | Boring Architecture prensibi gereği explicit mapping tercih ediliyor |
| MediatR | Wolverine zaten Dispatcher rolünü üstleniyor |
| Authentication/Authorization | Template amacıyla gereksiz karmaşıklık |
| Frontend/UI | Sadece backend API template olacak |
| Unit/Integration Tests | İlk aşamada kapsam dışı, iskelet odaklı |

## Traceability

| Requirement | Phase | Status |
|-------------|-------|--------|
| CORE-01 | Phase 1 | Pending |
| CORE-02 | Phase 1 | Pending |
| CORE-03 | Phase 1 | Pending |
| CORE-04 | Phase 1 | Pending |
| CORE-05 | Phase 1 | Pending |
| SHRD-01 | Phase 1 | Pending |
| SHRD-02 | Phase 1 | Pending |
| SHRD-03 | Phase 1 | Pending |
| SHRD-04 | Phase 1 | Pending |
| WALL-01 | Phase 2 | Pending |
| WALL-02 | Phase 2 | Pending |
| WALL-03 | Phase 2 | Pending |
| WALL-04 | Phase 2 | Pending |
| TRAD-01 | Phase 3 | Pending |
| TRAD-02 | Phase 3 | Pending |
| TRAD-03 | Phase 3 | Pending |
| TRAD-04 | Phase 3 | Pending |
| MRKT-01 | Phase 4 | Pending |
| MRKT-02 | Phase 4 | Pending |
| MRKT-03 | Phase 4 | Pending |

**Coverage:**
- v1 requirements: 20 total
- Mapped to phases: 20
- Unmapped: 0 ✓

---
*Requirements defined: 2026-04-05*
*Last updated: 2026-04-05 after initial definition*
