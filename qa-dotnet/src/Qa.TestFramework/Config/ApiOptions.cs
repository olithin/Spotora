namespace Qa.TestFramework.Config;

public sealed class ApiOptions
{
    public const string SectionName = "Api";

    /// <summary>Spotora API root (no trailing path segment required).</summary>
    public string BaseUrl { get; set; } = "http://localhost:5000";
}
