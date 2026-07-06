namespace Identity.Host.Requests.Authentication;

public sealed record LoginRequest(string Email, string Password);