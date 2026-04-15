namespace Qa.TestFramework.Http;

public interface IBearerTokenStore
{
    string? Token { get; set; }

    void Clear();
}
