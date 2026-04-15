using Qa.TestFramework.Models;

namespace Qa.TestFramework.Builders;

public sealed class CredentialsBuilder
{
    private string _email = "";
    private string _password = "";

    public CredentialsBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    public CredentialsBuilder WithPassword(string password)
    {
        _password = password;
        return this;
    }

    public LoginRequestDto BuildLogin() => new() { Email = _email, Password = _password };
}
