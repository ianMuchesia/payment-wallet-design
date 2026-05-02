using MediatR;
using Shared.Kernel;

namespace Identity.Application.Features.Logout;

public sealed record LogoutCommand(string AccessToken)
    : IRequest<Result>;
