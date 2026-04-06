# Phase 1: Foundation - Context

**Gathered:** 2026-04-05
**Status:** Ready for planning

<domain>
## Phase Boundary

Proje iskeleti, altyapı (Kafka, Redis, MSSQL, Docker) ve Shared (ortak tip/sınıf) katmanının oluşturulması.
</domain>

<decisions>
## Implementation Decisions

### Shared Katmanının İç Yapısı
- **D-01:** (Naming & Structure) Modüller ve gruplamalar için klasör isimlendirmeleri standart PascalCase olacaktır. 
- **D-02:** (Result Objects) `Result` ve `Result<T>` objeleri, Shared projesinin altında `Dto/Common` klasöründe barındırılacaktır.

### Wolverine Altyapı Kararları
- **D-03:** (Serialization) Wolverine payload serialization işlemleri için varsayılan olarak `System.Text.Json` kullanılacaktır.
- **D-04:** (Topic Naming) Kafka topic isimlendirmeleri `snake_case` standartında olacaktır.
- **D-05:** (DLQ Naming) Dead Letter Queue mesaj kanalları otomatik olarak `{isim}-dlq` isimlendirme şablonu kullanılarak konfigüre edilecektir.

### Docker Compose & Geliştirme Ortamı
- **D-06:** (Seeding) Veritabanı seed datası oluşturulmayacaktır. Sadece Kafka, Redis ve MSSQL ortamlarını minimal şekilde ayağa kaldıran örnek bir `docker-compose.yml` yeterlidir.

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Requirements
- `.planning/REQUIREMENTS.md`

### Architecture & Domain Info
- `.planning/PROJECT.md`
</canonical_refs>
