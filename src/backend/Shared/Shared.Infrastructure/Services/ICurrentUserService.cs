using Shared.Models.Auth;

namespace Shared.Infrastructure.Services;

public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    string? UserId { get; }
    string? Email { get; }
    UserRole Role { get; }
}
