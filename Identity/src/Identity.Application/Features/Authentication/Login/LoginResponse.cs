namespace Identity.Application.Features.Authentication.Login;

public sealed record LoginResponse(Guid UserId, string AccessToken);