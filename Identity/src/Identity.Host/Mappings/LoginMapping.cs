using Identity.Application.Features.Authentication.Login;
using Identity.Host.Requests.Authentication;

namespace Identity.Host.Mappings;

public static class LoginMapping
{
    public static LoginCommand ToCommand(this LoginRequest request)
    {
        return new LoginCommand(
            request.Email,
            request.Password
        );
    }
}