using LocalFlow.Api.Entities;

namespace LocalFlow.Api.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
