# Roadmap: CryptoExchange Modular Monolith Template

**[4] phases** | **[20] requirements mapped** | All v1 requirements covered ✓

| # | Phase | Goal | Requirements | Success Criteria |
|---|-------|------|--------------|------------------|
| 1 | Foundation | Proje iskeleti, altyapı ve Shared katmanının oluşturulması | Complete    | 2026-04-05 |
| 2 | Wallet Module | Wallet modülünün domain sınırları ve bakiye yapısının hazırlanması | WALL-01, WALL-02, WALL-03, WALL-04 | 3 |
| 3 | Trade Module | Örnek emir verme vertical slice akışının entegre edilmesi | TRAD-01, TRAD-02, TRAD-03, TRAD-04 | 3 |
| 4 | Market Module | Piyasa verilerini sağlayan modülün entegre edilmesi | MRKT-01, MRKT-02, MRKT-03 | 2 |

### Phase Details

### Phase 1: Foundation
Goal: Proje iskeleti, altyapı ve Shared katmanının oluşturulması
Requirements: CORE-01, CORE-02, CORE-03, CORE-04, CORE-05, SHRD-01, SHRD-02, SHRD-03, SHRD-04
Success criteria:
1. `BankingSystem.Sln` modüler klasör (src/Modules) yapısıyla build olur.
2. `docker-compose up` ile MSSQL, Redis ve Kafka ayağa kalkar.
3. `/scalar/v1` adresinden API dokümantasyonu açılır.
4. Wolverine bus ayağa kalkar ve loglarda sorunsuz çalıştığı görünür.

### Phase 2: Wallet Module
Goal: Wallet modülünün domain sınırları ve bakiye yapısının hazırlanması
Requirements: WALL-01, WALL-02, WALL-03, WALL-04
Success criteria:
1. Wallet.Domain, Wallet.Application ve Wallet.Infrastructure derlenir.
2. Ctor based DTO mapping uygulanmış bakiye query'si 200 döner.
3. Kendi db migration'ı (schema: Wallet) başarıyla apply edilir.

### Phase 3: Trade Module
Goal: Örnek emir verme vertical slice akışının entegre edilmesi
Requirements: TRAD-01, TRAD-02, TRAD-03, TRAD-04
Success criteria:
1. Trade modülü kendi ef core context ve schema'sı ile initialize edilir.
2. `PlaceOrder` endpoint'i üzerinden Wolverine.Outbox kullanılarak Wallet ile message/event tabanlı etkileşim olur.
3. Ortak integration interfaces (Shared) kullanılarak modüller arası loosely coupled mimari kanıtlanır.

### Phase 4: Market Module
Goal: Piyasa verilerini sağlayan modülün entegre edilmesi
Requirements: MRKT-01, MRKT-02, MRKT-03
Success criteria:
1. Market.Domain, Market.Application ve Market.Infrastructure derlenir.
2. Piyasa veri listesi minimal API HTTP GET üzerinden okunabilir olur.
