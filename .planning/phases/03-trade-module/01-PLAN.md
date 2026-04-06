# Plan: Phase 03 - Trade Module Implementation

Implement the Trade module with a robust order placement flow, demonstrating cross-module interaction between Trade and Wallet using synchronized validation and asynchronous state changes (Wolverine Outbox + Kafka).

## User Review Required

> [!IMPORTANT]
> **Cross-Module Dependency**: The Trade module will depend on an integration interface (`IWalletService`) in the Shared project to perform synchronous balance checks during order placement. This avoids circular dependencies between module projects.

> [!WARNING]
> **Kafka Infrastructure**: This phase requires a running Kafka broker (provided by `docker-compose.yml`) for the Outbox and messaging to function.

## Proposed Changes

### Wave 1: Trade Project Foundation
Create and register the Trade module projects and configure the shared infrastructure.

#### [NEW] Trade Projects
- `src/Modules/Trade/BankingSystem.Trade.Domain`
- `src/Modules/Trade/BankingSystem.Trade.Application`
- `src/Modules/Trade/BankingSystem.Trade.Infrastructure`
- [MODIFY] `BankingSystem.sln`: Add the new projects to the `Modules/Trade` folder.

#### [NEW] [TradeDbContext.cs](file:///Users/ns/Desktop/cyrpto-example/ex-2/src/Modules/Trade/BankingSystem.Trade.Infrastructure/Data/TradeDbContext.cs)
- Schema: `"Trade"`.
- Entity: `Order`.

---

### Wave 2: Domain & Persistence
Implement the `Order` entity with business rules and finalize the database schema.

#### [NEW] [Order.cs](file:///Users/ns/Desktop/cyrpto-example/ex-2/src/Modules/Trade/BankingSystem.Trade.Domain/Entities/Order.cs)
- Enums: `OrderStatus` (Pending, Filled, Rejected), `OrderType` (Limit).
- Entity: Includes `UserId`, `Pair`, `Side`, `Price`, and `Amount`.
- Validation: Ensure `Amount > 0` and `Price > 0`.

#### [MODIFY] [WalletDbContext.cs](file:///Users/ns/Desktop/cyrpto-example/ex-2/src/Modules/Wallet/BankingSystem.Wallet.Infrastructure/Data/WalletDbContext.cs)
- Add `WolverineFx.EntityFrameworkCore` for Outbox support.

---

### Wave 3: Integration Contracts
Define the interfaces and events for modular communication.

#### [NEW] [IWalletService.cs](file:///Users/ns/Desktop/cyrpto-example/ex-2/src/Shared/BankingSystem.Shared/Interfaces/IWalletService.cs)
- Defines the synchronous integration contract for balance verification.

#### [NEW] [UpdateBalanceCommand.cs](file:///Users/ns/Desktop/cyrpto-example/ex-2/src/Shared/BankingSystem.Shared/IntegrationEvents/UpdateBalanceCommand.cs)
- Record to be published via Kafka to notify Wallet module of balance deductions.

---

### Wave 4: PlaceOrder Vertical Slice
Implement the command handler and register the API endpoints.

#### [NEW] [PlaceOrderCommandHandler.cs](file:///Users/ns/Desktop/cyrpto-example/ex-2/src/Modules/Trade/BankingSystem.Trade.Infrastructure/Handlers/PlaceOrder/PlaceOrderCommandHandler.cs)
- **Workflow**:
  1. Validate balance via `IWalletService` (Sync).
  2. Create `Order` entity (Status: `Pending`).
  3. Publish `UpdateBalanceCommand` (Wolverine Outbox).
  4. Complete Database transaction.

#### [NEW] [TradeEndpoints.cs](file:///Users/ns/Desktop/cyrpto-example/ex-2/src/Modules/Trade/BankingSystem.Trade.Application/Extensions/TradeEndpoints.cs)
- `POST /api/trade/place-order` endpoint registration.

---

### Wave 5: API & Wolverine Setup
Wire up the Trade module and configure Kafka transport.

#### [MODIFY] [Program.cs](file:///Users/ns/Desktop/cyrpto-example/ex-2/src/BankingSystem.Api/Program.cs)
- Register `TradeDbContext`.
- Register `MapTradeEndpoints()`.
- Configure `UseWolverine` with Kafka transport and Outbox for `TradeDbContext` and `WalletDbContext`.

---

## Verification Plan

### Automated Tests
- `dotnet build` to ensure project integrity.
- `dotnet ef migrations add InitialTradeMigration` and check schema generation.

### Manual Verification
- Test `PlaceOrder` endpoint via Scalar UI.
- Verify that a `Pending` order is created in the database and a Kafka message is published to the outbox table.
