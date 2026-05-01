# ADR 001: Internal Communication Protocol
**Status:** Accepted
**Context:** Services need to communicate synchronously for limit checks and ledger writes.
**Decision:** We will use gRPC for internal RPC.
**Consequences:** Type-safe contracts, high performance, requires Protobuf management in Shared.Contracts.
