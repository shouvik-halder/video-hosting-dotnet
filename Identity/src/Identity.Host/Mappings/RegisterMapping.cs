using Identity.Host.Requests.Authentication;
using Identity.Application.Features.Authentication.Register;

namespace Identity.Host.Mappings;

public static class RegisterMapping
{
    public static RegisterCommand ToCommand(this RegisterRequest request)
    {
        return new RegisterCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password);
    }
}