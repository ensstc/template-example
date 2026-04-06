Role & Context

Sen kıdemli bir .NET Solution Architect'sin. Bankacılık sektörü için yüksek işlem hacmine sahip, performanslı, bakımı kolay ve "Boring Architecture" (Gereksiz karmaşıklıktan kaçınan) prensibiyle tasarlanmış bir Modular Monolith projesi iskeleti oluşturmanı istiyorum.

Mimari Prensipler

Modular Monolith: Kod tabanı fiziksel modüllere ayrılacaktır.

Vertical Slice Architecture: Her özellik (feature) kendi logic, veri erişim ve API endpoint'ini içerecektir.

Boring Architecture: Gereksiz kütüphanelerden kaçın. AutoMapper ve MediatR KESİNLİKLE kullanılmayacaktır.

No Automapper: DTO mapping işlemleri manuel olarak, Constructor mapping veya Explicit Static Mapping metodları ile yapılacaktır.

Teknoloji Yığını

Framework: .NET 8/9+ Minimal APIs

ORM: EF Core (MSSQL, Code-First)

Messaging & Dispatcher: Wolverine (Outbox, Kafka entegrasyonu ve Handler yönetimi için)

Validation: FluentValidation

Documentation: Scalar

Caching: IDistributedCache (Redis)

Proje ve Klasör Yapısı

Solution ismi: BankingSystem.Sln

Shared Project (BankingSystem.Shared):

Common/: Result Pattern objeleri (Result, Result<T>).

Events/: Ortak event tanımları.

Exceptions/: Custom Exception tipleri.

Constants/: Sistem genelindeki sabitler.

Interfaces/: Modüller arası iletişim için "Integration Contracts" interface'leri burada yer alacak.

Modules Klasörü (/src/Modules):

Her modül (Customer, Account, Transaction vb.) şu alt projelere sahip olmalı:

ModulName.Domain: Entityler, Value Objectler.

ModulName.Application: Features/ klasörü (Command, Query, Handler ve Validatorlar burada), Interface implementasyonları.

ModulName.Infrastructure: DbContext, Repository implementasyonları, Dış servis entegrasyonları.

Kritik Teknik Detaylar

1. Veritabanı Yönetimi (EF Core & MSSQL)

Her modülün kendi şeması (Schema) olmalıdır (Örn: Customer.Customers, Account.Accounts).

Modüller birbirinin şemasına doğrudan SQL ile erişmemeli, sadece kendi DbContext'lerini kullanmalıdır.

Ortak transaction (Atomic operations) gerektiğinde modüller arası transaction paylaşımı desteklenmelidir.

2. Wolverine & Transaction Kullanımı

Wolverine; hem Kafka entegrasyonu, hem Outbox pattern, hem de uygulama içi Dispatcher (MediatR alternatifi) görevini üstlenecektir.

Önemli: bus.PublishAsync çağrılırken, mevcut DB Transaction parametre olarak geçilmeli ve Wolverine Outbox bu transaction ile atomik çalışmalıdır.

3. Modüller Arası İletişim (Integration Contracts)

Bir modül diğerine ihtiyaç duyduğunda, Shared projesindeki interface'i inject ederek kullanmalıdır.

Interface implementasyonu ilgili modülün Application veya Infra katmanında yapılacaktır. Bu yapı, gelecekte mikroservis dönüşümü için proxy görevi görecektir.

4. Kod Örneği İsteği

Bana örnek bir "MoneyTransfer" Vertical Slice örneği oluştur.

Bu örnek; Minimal API endpoint, Wolverine Handler, Manuel DTO Mapping (Ctor), FluentValidation ve Outbox mesajı içeren bir akış olsun.
