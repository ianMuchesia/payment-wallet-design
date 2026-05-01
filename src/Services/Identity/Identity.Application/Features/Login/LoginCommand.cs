using Identity.Application.Contracts;
using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.Login;

public sealed record LoginCommand(string Email, string Password)
    : IRequest<Result<AuthTokens>>;
