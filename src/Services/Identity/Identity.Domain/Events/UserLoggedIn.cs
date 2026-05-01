using Shared.Kernel;

namespace Identity.Domain.Events;

public sealed record UserLoggedIn(Guid UserId, DateTime OccurredOn) : IDomainEvent;
