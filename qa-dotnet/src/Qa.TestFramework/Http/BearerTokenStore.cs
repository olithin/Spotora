namespace Qa.TestFramework.Http;

public sealed class BearerTokenStore : IBearerTokenStore
{
    public string? Token { get; set; }

    public void Clear() => Token = null;
}
