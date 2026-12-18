using SecureNotes.Domain.Entities;

namespace SecureNotes.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string CreateToken(User user);
}