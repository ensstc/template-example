# Phase 2: Wallet Module - Context

**Gathered:** 2026-04-05
**Status:** Ready for planning

<domain>
## Phase Boundary

Wallet modülünün domain sınırları ve bakiye yapısının (balance management) Minimal API üzerinden Wolverine eşliğinde ayağa kaldırılması. Modül kendi DbContext'ine ve `Wallet` schema'sına sahip olacaktır.
</domain>

<decisions>
## Implementation Decisions

### Bakiye Tutma Yaklaşımı (Balance Management)
- **D-01:** (Ledger Approach) Basit tek değişken bakiye güncellemeleri yerine Cüzdan (Wallet) içerisindeki işlemlerin listelendiği basit bir "Ledger" (hesap defteri) akışı örnek olarak kullanılacaktır.
- **D-02:** (Calculation) Bakiye (Balance), ledger / cüzdan kayıtları aracılığıyla ufak business logic'lerle hesaplanıp kontrol edilecektir.

### Concurrency & Locking Yönetimi
- **D-03:** (Optimistic Concurrency) Veritabanı işlemleri (bakiye güncellemeleri vb.) için EF Core `RowVersion` (Optimistic Concurrency) standardı uygulanacaktır.

### Endpoint Organizasyonu (Minimal APIs)
- **D-04:** (No External Dependencies) Carter vb. ekstra HTTP/API paket bağımlılıkları eklenmeyecektir.
- **D-05:** (Route Groups) Endpoint map'leme işlemleri .NET extension metodları ile, örneğin `MapWalletEndpoints()` üzerinden modüler olarak organize edilecektir.

### the agent's Discretion
- Wallet.Domain içerisinde yaratılacak Entity ve ValueObject tasarımlarının içeriği (örneğin Transaction entity için kullanılacak proplar).
- EF Core konfigürasyon (Tpt/Tph vs) detayları.
</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Requirements
- `.planning/REQUIREMENTS.md`

### Architecture & Domain Info
- `.planning/PROJECT.md`
- `.planning/phases/01-foundation/01-CONTEXT.md` (Shared yapı, Result object, System.Text.Json bağımlılıkları)
</canonical_refs>
