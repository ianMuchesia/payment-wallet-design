using Shared.Kernel;

namespace Identity.Domain.Events;

public sealed record UserRegistered(Guid UserId, string Email, DateTime OccurredOn) : IDomainEvent;
