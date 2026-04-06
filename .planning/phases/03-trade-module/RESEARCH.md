# Research: Phase 03 - Trade Module Implementation

Phase 3 requires integrating the Trade module with the Wallet module using Wolverine's messaging and the Outbox pattern.

## Technical Goals
- [ ] Establish Trade module projects and DbContext.
- [ ] Implement sync/async cross-module interaction (Trade ↔ Wallet).
- [ ] Configure Wolverine Kafka transport and EF Core Outbox.

## Findings

### Wolverine Kafka Transport
To use Kafka with Wolverine, the following package is needed:
- `WolverineFx.Kafka`

### Wolverine EF Core Outbox
To use the EF Core Outbox, the following package is needed:
- `WolverineFx.EntityFrameworkCore` (This needs to be added to `Trade.Infrastructure` and `Wallet.Infrastructure`).

### Sync Validation Pattern (Shared Interface)
The `IWalletService` should be defined in `BankingSystem.Shared.Interfaces`.
Implementation will stay in `Wallet.Infrastructure` to avoid circular dependencies (`Trade` → `Wallet`).

### Success Criteria Verification
- `TRAD-01` to `TRAD-04` requirements.
- Modular monolith boundaries maintained.
- PlaceOrder vertical slice functional with Kafka messaging.
