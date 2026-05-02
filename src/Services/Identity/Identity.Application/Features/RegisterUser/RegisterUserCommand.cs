using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.RegisterUser;

public sealed record RegisterUserCommand(string Email, string Phone, string Password)
    : IRequest<Result<Guid>>;
