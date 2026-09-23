using Tomouh.Auth.Domain.Entities;

namespace Tomouh.Auth.Application.Interfaces;

public interface IJwtGenerator
{
    Task<string> GenerateUserJwt(User user, CancellationToken cancellationToken = default);
}
