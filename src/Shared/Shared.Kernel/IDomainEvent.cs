namespace Shared.Kernel;

public interface IDomainEvent 
{
    DateTime OccurredOn { get; }
}