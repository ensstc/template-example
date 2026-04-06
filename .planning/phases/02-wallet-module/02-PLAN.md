---
wave: 2
depends_on: [01]
files_modified:
  - src/Modules/Wallet/BankingSystem.Wallet.Application/Queries/GetBalance/GetBalanceQuery.cs
  - src/Modules/Wallet/BankingSystem.Wallet.Application/Queries/GetBalance/GetBalanceQueryHandler.cs
  - src/Modules/Wallet/BankingSystem.Wallet.Application/Queries/GetBalance/BalanceDto.cs
  - src/Modules/Wallet/BankingSystem.Wallet.Application/Extensions/WalletEndpoints.cs
autonomous: true
requirements:
  - WALL-03
  - WALL-04
---

# Plan: Wallet API & Application (Wave 2)

<objective>
Minimal API route'larının genişletilmesi (`MapWalletEndpoints`), hesap defterinden bakiyenin okunması için GetBalance query'sinin (Wolverine Handler) oluşturulması ve manuel DTO mapping yapılması.
</objective>

<context>
**Phase 2: Wallet Module**
- AutoMapper yok, Bakiye DTO'ya statik constructor (`BalanceDto.FromEntity(...)`) ile maplenecek.
- Extention class ile Minimal API konfigürasyonu.
</context>

<tasks>

<task>
  <read_first>
    - .planning/phases/02-wallet-module/02-CONTEXT.md
    - src/Modules/Wallet/BankingSystem.Wallet.Domain/Entities/Wallet.cs
  </read_first>
  <action>
    Application katmanında Bakiye getirme yapısını oluştur (klasörleme: `Queries/GetBalance/`):
    - `GetBalanceQuery.cs` (UserId içerir)
    - `BalanceDto.cs` (Manuel mapping metodunu içerir: `public static BalanceDto FromEntity(Wallet wallet)`)
    - `GetBalanceQueryHandler.cs` (Wolverine pattern'i kullanır. `public async Task<Result<BalanceDto>> Handle(...)` DbContext'ten cüzdanı çeker, mapler döner).
  </action>
  <description>
    Wolverine query ve dto'ların oluşturulması.
  </description>
  <acceptance_criteria>
    - `BalanceDto` sınıfında açıkça bir statik dönüşüm fonksiyonu bulunur (AutoMapper bağımlılığı olmamalıdır).
    - Handler MediatR'dan ziyade native bir class olarak bulunmalıdır.
  </acceptance_criteria>
</task>

<task>
  <read_first>
    - .planning/phases/02-wallet-module/02-CONTEXT.md
  </read_first>
  <action>
    Application veya API entegrasyonu için `Extensions/WalletEndpoints.cs` oluştur:
    - `public static class WalletEndpoints`
    - `public static IEndpointRouteBuilder MapWalletEndpoints(this IEndpointRouteBuilder endpoints)`
    - Minimal API endpointi ekle: `app.MapGet("/api/v1/wallets/{userId}/balance", async (Guid userId, IMessageBus bus) => ...)` ve Wolverine IMessageBus kullanarak response ver.
  </action>
  <description>
    Minimal API endpoint tanımı.
  </description>
  <acceptance_criteria>
    - `MapWalletEndpoints` metodu, route tanımını minimal API mantığıyla tanımlar.
    - Metot IMessageBus arayüzünü kullanarak Wallet.Application katmanına query'i iletir.
  </acceptance_criteria>
</task>

</tasks>

<verification>
<must_haves>
- DTO mapping'i manuel kodlanmış olmalıdır.
- MediatR bağımlılığı içermemelidir, Wolverine altyapısı tercih edilmelidir.
- Harici bir kütüphane yerine MapWalletEndpoints ile Minimal API expose edilmelidir.
</must_haves>
</verification>
