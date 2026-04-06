---
wave: 2
depends_on: [01]
files_modified:
  - docker-compose.yml
  - .env
  - src/Shared/BankingSystem.Shared/Messaging/MessagingConstants.cs
autonomous: true
requirements:
  - CORE-02
  - CORE-03
  - CORE-04
  - CORE-05
---

# Plan: Foundation Infrastructure (Wave 2)

<objective>
Geliştirme ortamı için veritabanı seed datası içermeyen docker-compose yapısının ve Wolverine yapılandırma bazlarının oluşturulması.
</objective>

<context>
**Phase 1: Foundation**
- Wolverine Serialization System.Text.Json kullanacak
- Topic isimleri `snake_case`, DLQ isimleri `{isim}-dlq`
- Docker seed data yok
</context>

<tasks>

<task>
  <read_first>
    - .planning/phases/01-foundation/01-CONTEXT.md
  </read_first>
  <action>
    Proje kök dizininde `docker-compose.yml` oluştur ve aşağıdaki servislerin temel konfiglerini ekle:
    - MSSQL (`mcr.microsoft.com/mssql/server:2022-latest`) - SA password ve Express configuration
    - Redis (`redis:latest`)
    - Kafka (kraft formatında `confluentinc/cp-kafka:latest`)
    Herhangi bir init DB scripti veya seed process'i ekleme.
  </action>
  <description>
    Docker Compose ortamının hazırlanması
  </description>
  <acceptance_criteria>
    - `docker-compose.yml` mssql, redis, kafka servislerini barındırıyor.
    - Herhangi bir db script volume bağlaması (seed) içermiyor.
  </acceptance_criteria>
</task>

<task>
  <read_first>
    - .planning/phases/01-foundation/01-CONTEXT.md
  </read_first>
  <action>
    Wolverine konfigürasyonlarını daha sonra rahat kullanabilmek adına Shared kütüphanesine, Kafka/Serialization kararlarını temsil eden constantları belirten bir dosya ekle:
    `src/Shared/BankingSystem.Shared/Messaging/MessagingConstants.cs`
    İçerisine DLQ formatı ve topic prefix'lerini tutan helper / constantlar ekle.
  </action>
  <description>
    Mesajlaşma standartları
  </description>
  <acceptance_criteria>
    - `MessagingConstants.cs` "dlq" string keyword'lerini içeriyor.
  </acceptance_criteria>
</task>

</tasks>

<verification>
<must_haves>
- `docker-compose.yml` MSSQL, Kafka ve Redis bileşenlerini içermelidir (seed scriptsiz).
</must_haves>
</verification>
