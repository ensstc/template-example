# Phase 03: Trade Module - Context

**Gathered:** 2026-04-05
**Status:** Ready for planning

<domain>
## Phase Boundary

Trade modülünün (Alım/Satım Emirleri) Domain boundaries ve EF Core altyapısının kurulması. `PlaceOrder` vertical slice akışının, Wolverine'in Outbox ve Kafka entegrasyonu kullanılarak Wallet modülü ile entegre bir şekilde uygulanması.
</domain>

<decisions>
## Implementation Decisions

### Emir Tipleri ve Yapısı (Order Specifications)
- **D-01:** (Limit Order) Başlangıç aşamasında "Limit Order" (Limit Emir) tipi desteklenecek ve emirler bu tip üzerinden modellenecektir.
- **D-02:** (Side & Pair) Emirler en basit haliyle `Buy` / `Sell` tarafı ve `BTC/USDT` gibi bir parite bilgisini içerecektir.
- **D-03:** (Business Rules) Entity içerisinde temel iş kuralları uygulanacaktır (örneğin: `Amount > 0`).

### Emir Yaşam Döngüsü (Order Lifecycle)
- **D-04:** (Statuses) Emir statüleri için `Pending`, `Filled`, `Rejected` durumları kullanılacaktır.
- **D-05:** (No Matching Engine) Gerçek bir matching engine (emir eşleştirme motoru) simülasyonu yapılmayacak, emirler doğrudan bir işlem tamamlanmış gibi veya basit bir state değişikliğiyle modellenecektir.

### Modüller Arası Etkileşim (Trade ↔ Wallet)
- **D-06:** (Sync Validation) Bakiyesi yetersiz bir emrin baştan reddedilmesi için `Shared` katmanındaki integration interface'i üzerinden Wallat modülüne **synchronous (senkron)** bir bakiye kontrolü yapılacaktır.
- **D-07:** (Async Deduction) Bakiye düşümü işlemi, Wolverine'in **Outbox** mekanizması ve **Kafka** event'leri (Integration Event) kullanılarak **asynchronous (asenkron)** olarak gerçekleştirilecektir.
- **D-08:** (Kafka Consumer) Wallet modülü, Trade modülünden gelen ilgili Kafka mesajını tüketerek bakiye güncellemesini Ledger kayıtları üzerinden tamamlayacaktır.

### the agent's Discretion
- Trade modülü için `Order` entity'sinin detaylı property ve EF mapping yapılandırmaları.
- Parite (Pair) bazlı basit fiyatlama yaklaşımları (basit bir input veya sabit değer).
</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Requirements & Architecture
- `.planning/REQUIREMENTS.md` — TRAD-01, TRAD-02, TRAD-03, TRAD-04
- `.planning/PROJECT.md` — Modular Monolith constraints, Wolverine details

### Integration Info
- `.planning/phases/01-foundation/01-CONTEXT.md` — Shared layer patterns
- `.planning/phases/02-wallet-module/02-CONTEXT.md` — Wallet ledger & concurrency patterns
</canonical_refs>
