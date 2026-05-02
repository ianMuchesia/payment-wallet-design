using Identity.Application.Contracts;
using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.RefreshToken;

public sealed record RefreshTokenCommand(string Token, string RefreshToken)
    : IRequest<Result<AuthTokens>>;
