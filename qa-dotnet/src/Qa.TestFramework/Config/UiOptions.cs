namespace Qa.TestFramework.Config;

public sealed class UiOptions
{
    public const string SectionName = "Ui";

    public string BaseUrl { get; set; } = "http://localhost:5173";

    public string Browser { get; set; } = "chrome";

    public bool Headless { get; set; } = true;

    public int TimeoutSeconds { get; set; } = 30;
}
