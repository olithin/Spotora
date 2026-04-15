namespace LocalFlow.Api.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
