---
wave: 1
depends_on: []
files_modified:
  - BankingSystem.Sln
  - src/Modules/Wallet/BankingSystem.Wallet.Domain/BankingSystem.Wallet.Domain.csproj
  - src/Modules/Wallet/BankingSystem.Wallet.Application/BankingSystem.Wallet.Application.csproj
  - src/Modules/Wallet/BankingSystem.Wallet.Infrastructure/BankingSystem.Wallet.Infrastructure.csproj
  - src/Modules/Wallet/BankingSystem.Wallet.Domain/Entities/Wallet.cs
  - src/Modules/Wallet/BankingSystem.Wallet.Domain/Entities/WalletTransaction.cs
  - src/Modules/Wallet/BankingSystem.Wallet.Infrastructure/Data/WalletDbContext.cs
autonomous: true
requirements:
  - WALL-01
  - WALL-02
---

# Plan: Wallet Module Base (Wave 1)

<objective>
Wallet modülü projelerinin (Domain, Application, Infrastructure) ayağa kaldırılması, Ledger bazlı Wallet/Transaction entity'lerinin tanımlanması ve EF Core WalletDbContext'in oluşturulması.
</objective>

<context>
**Phase 2: Wallet Module**
- Bakiye işlemleri Ledger mantığıyla tutulacaktır (Transactions listesi).
- Optimistic Concurrency (`RowVersion` - byte[]) kullanılacaktır.
- Schema olarak veritabanında `Wallet` kullanılacaktır.
</context>

<tasks>

<task>
  <read_first>
    - .planning/phases/02-wallet-module/02-CONTEXT.md
  </read_first>
  <action>
    Aşağıdaki .NET CLI komutlarıyla Wallet projelerini oluştur ve solution'a ekle:
    1. İç içe projeler için `src/Modules/Wallet/` klasörünü oluştur.
    2. `BankingSystem.Wallet.Domain` (classlib) oluştur. BankingSystem.Shared'ı referans olarak ekle.
    3. `BankingSystem.Wallet.Application` (classlib) oluştur. BankingSystem.Wallet.Domain'i ve Wolverine paketini referans beklemeden kur veya basitçe projeyi oluşturup Domain'i ekle.
    4. `BankingSystem.Wallet.Infrastructure` (classlib) oluştur. Application'ı ve Microsoft.EntityFrameworkCore paketlerini ekle.
    5. Hepsini `BankingSystem.sln` projelerine ekle.
  </action>
  <description>
    Projelerin ve katmanların fiziksel olarak ayrılması.
  </description>
  <acceptance_criteria>
    - `src/Modules/Wallet` altında 3 adet csproj bulunur.
    - Sln dosyası tüm projeleri içerir ve `dotnet build` hata vermez.
  </acceptance_criteria>
</task>

<task>
  <read_first>
    - .planning/phases/02-wallet-module/02-CONTEXT.md
  </read_first>
  <action>
    Domain katmanında cüzdan hesap defterini (Ledger) temsil eden entity'leri oluştur:
    - `Wallet.cs`: `Id` (Guid), `UserId` (Guid), `Balance` (decimal), `Version` (byte[] rowversion), `ICollection<WalletTransaction> Transactions`. (Bakiye'nin kontrolünü sağlayacak bir CheckBalance metodu olabilir).
    - `WalletTransaction.cs`: `Id` (Guid), `WalletId` (Guid), `Amount` (decimal), `TransactionDate` (DateTime), `Type` (enum Deposit/Withdrawal), `ReferenceId` (string).
  </action>
  <description>
    Ledger entity'lerinin oluşturulması (Domain)
  </description>
  <acceptance_criteria>
    - `BankingSystem.Wallet.Domain/Entities/Wallet.cs` RowVersion olarak `byte[] Version` (veya `ConcurrencyToken` tag) barındırır.
  </acceptance_criteria>
</task>

<task>
  <read_first>
    - .planning/phases/02-wallet-module/02-CONTEXT.md
  </read_first>
  <action>
    Infrastructure katmanında EF Core `WalletDbContext` sınıflarını oluştur:
    - DbContext sınıfı `WalletDbContext`. OnModelCreating içinde default schema'sını `Wallet` olarak ata.
    - Mappings/Configs veya modelBuilder kullanarak `Wallet` entity'si için `Version` alanına `.IsRowVersion()` tanımını ekle.
  </action>
  <description>
    WalletDbContext db ayağının hazır edilmesi.
  </description>
  <acceptance_criteria>
    - `src/Modules/Wallet/BankingSystem.Wallet.Infrastructure/Data/WalletDbContext.cs` içerisinde `.HasDefaultSchema("Wallet")` ve `.IsRowVersion()` yapılandırmaları yer almalıdır.
  </acceptance_criteria>
</task>

</tasks>

<verification>
<must_haves>
- Wallet.Domain, Wallet.Application, Wallet.Infrastructure başarıyla build olmalıdır.
- DbContext schema attribute/metadata'sı "Wallet" olmalıdır.
- Optimistic locking yönetimi için RowVersion property'si (byte array) bulunmalıdır.
</must_haves>
</verification>
