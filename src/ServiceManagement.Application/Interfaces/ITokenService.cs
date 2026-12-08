using ServiceManagement.Domain.Entities;

namespace ServiceManagement.Application.Interfaces;

public interface ITokenService
{
    (string AccessToken, DateTime ExpiresAt)
        GenerateToken(User user);
}
