namespace Shared.Infrastructure.Services;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
