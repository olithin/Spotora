using LocalFlow.Api.Services;

namespace LocalFlow.Api.Tests.Services;

public class PasswordHasherTests
{
    [Fact]
    public void Verify_succeeds_for_same_password()
    {
        var sut = new PasswordHasher();
        var hash = sut.Hash("MySecret1!");

        Assert.True(sut.Verify("MySecret1!", hash));
    }

    [Fact]
    public void Verify_fails_for_different_password()
    {
        var sut = new PasswordHasher();
        var hash = sut.Hash("Abc123!!");

        Assert.False(sut.Verify("Other999!", hash));
    }
}
