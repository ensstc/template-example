---
wave: 1
depends_on: []
files_modified:
  - BankingSystem.Sln
  - src/Shared/BankingSystem.Shared/BankingSystem.Shared.csproj
  - src/Shared/BankingSystem.Shared/Dto/Common/Result.cs
  - src/Shared/BankingSystem.Shared/Dto/Common/ResultT.cs
  - src/Shared/BankingSystem.Shared/Exceptions/BaseException.cs
  - src/Shared/BankingSystem.Shared/Events/IDomainEvent.cs
  - src/Shared/BankingSystem.Shared/Constants/SystemConstants.cs
  - src/Shared/BankingSystem.Shared/Interfaces/IIntegrationContract.cs
autonomous: true
requirements:
  - CORE-01
  - SHRD-01
  - SHRD-02
  - SHRD-03
  - SHRD-04
---

# Plan: Foundation (Wave 1)

<objective>
BankingSystem.Sln modüler klasör (src/Modules) yapısıyla oluşturulacak ve Shared projesindeki temel yapılar (Result pattern, Exceptions, Events) eklenecek.
</objective>

<context>
**Phase 1: Foundation**
- Solution formatı Modular Monolith için (src/Modules vs src/Shared)
- Shared katmanı klasörleri PascalCase
- Result ve Result<T> objeleri Dto/Common altında
</context>

<tasks>

<task>
  <read_first>
    - .planning/phases/01-foundation/01-CONTEXT.md
  </read_first>
  <action>
    Aşağıdaki .NET CLI komutlarıyla projeyi oluştur:
    - Yeni bir solution oluştur: `dotnet new sln -n BankingSystem`
    - `src/Shared/BankingSystem.Shared` klasöründe yeni bir classlib oluştur: `dotnet new classlib -n BankingSystem.Shared`
    - Classlib'i solution'a ekle: `dotnet sln add src/Shared/BankingSystem.Shared/BankingSystem.Shared.csproj`
    - Gerekli FluentValidation altyapısını kur: `dotnet add src/Shared/BankingSystem.Shared/BankingSystem.Shared.csproj package FluentValidation`
  </action>
  <description>
    Sln ve Shared projesinin oluşturulması
  </description>
  <acceptance_criteria>
    - `BankingSystem.Sln` dosyası mevcut ve içinde `BankingSystem.Shared` tanımlı
    - `dotnet build` komutu `src/Shared/BankingSystem.Shared` projesini başarıyla derliyor
  </acceptance_criteria>
</task>

<task>
  <read_first>
    - .planning/phases/01-foundation/01-CONTEXT.md
  </read_first>
  <action>
    Shared projesi içerisinde Result nesnelerini oluştur:
    - `src/Shared/BankingSystem.Shared/Dto/Common/Result.cs` ve `ResultT.cs`
    - `IsSuccess`, `IsFailure`, `Error` property'leri içerecek klasik Result pattern'i.
  </action>
  <description>
    Result nesnelerinin oluşturulması
  </description>
  <acceptance_criteria>
    - `src/Shared/BankingSystem.Shared/Dto/Common/Result.cs` içeriyor `public class Result`
  </acceptance_criteria>
</task>

<task>
  <read_first>
    - .planning/phases/01-foundation/01-CONTEXT.md
  </read_first>
  <action>
    Shared katmanı base sınıflarını (PascalCase klasörlerle) ekle:
    - `src/Shared/BankingSystem.Shared/Events/IDomainEvent.cs`
    - `src/Shared/BankingSystem.Shared/Exceptions/BaseException.cs`
    - `src/Shared/BankingSystem.Shared/Constants/SystemConstants.cs`
    - `src/Shared/BankingSystem.Shared/Interfaces/IIntegrationContract.cs`
  </action>
  <description>
    Base shared sınıflarının oluşturulması
  </description>
  <acceptance_criteria>
    - İlgili tüm .cs dosyaları mevcut
    - Standart `BankingSystem.Shared` namespace'leri
  </acceptance_criteria>
</task>

</tasks>

<verification>
<must_haves>
- BankingSystem.Sln başarıyla build olmalıdır.
- Shared klasörü oluşturulmuş ve FluentValidation içermelidir.
- Result sınıfları Dto/Common lokasyonunda olmalıdır.
</must_haves>
</verification>
