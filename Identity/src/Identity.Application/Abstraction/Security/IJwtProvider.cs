using Identity.Domain.Aggregates.User;

namespace Identity.Application.Abstraction.Security;

public interface IJwtProvider
{
    string Generate(User user);
}