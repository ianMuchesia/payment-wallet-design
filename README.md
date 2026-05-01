# Payment Wallet Design

Payment Wallet Design is a Clean Architecture monorepo for a distributed payment wallet platform built with .NET 9.

The solution includes service-oriented boundaries for identity, wallet, ledger, limits, transaction, notification, audit, and user profile workflows, plus shared kernel and contracts for cross-cutting domain primitives.

## Solution Layout

- `src/Shared` - shared kernel, infrastructure helpers, and contracts
- `src/Services/Identity` - identity service with domain, application, infrastructure, and API projects
- `src/Services/Wallet` - wallet service boundary
- `src/Services/Ledger` - ledger service boundary
- `src/Services/Transaction` - transaction service boundary
- `src/Services/Limits` - limits service boundary
- `src/Services/Notification` - notification service boundary
- `src/Services/Audit` - audit service boundary
- `src/Services/UserProfile` - user profile service boundary
- `infrastructure/docker` - local infrastructure composition
- `python-simulator` - local client and scenario simulation tooling

## Identity Service

The Identity service is organized using Clean Architecture:

- `Identity.Domain` - entities, value objects, and domain events
- `Identity.Application` - CQRS commands, handlers, and service abstractions
- `Identity.Infrastructure` - EF Core, PostgreSQL, BCrypt password hashing, JWT generation, and Redis token blacklist support
- `Identity.API` - ASP.NET Core API entry point

## Local Setup

1. Restore and build the solution.
2. Configure PostgreSQL, Redis, and JWT settings in the Identity API configuration.
3. Run the API project or compose the infrastructure locally.

## Notes

- The repository is designed to keep business logic inside domain and application layers.
- Infrastructure is intentionally isolated behind abstractions so it can be replaced or tested independently.