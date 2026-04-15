namespace Qa.TestFramework.Config;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    public string TestUserEmail { get; set; } = "";

    public string TestUserPassword { get; set; } = "";

    public string AdminEmail { get; set; } = "";

    public string AdminPassword { get; set; } = "";
}
