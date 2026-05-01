# ADR 001: Internal Communication Protocol


**Status**: Accepted.
**Decision**: All internal, synchronous service-to-service communication will use gRPC.
**Rationale**: *
      **Performance**: Binary serialization (Protobuf) is faster and smaller than JSON.
      **Type Safety**: The compiler enforces the contract via .proto files.
      **Efficiency**: Required for low-latency operations like limit checks and ledger writes.