namespace Qa.TestFramework.Config;

/// <summary>General web application URL (same origin as <see cref="UiOptions.BaseUrl"/> in typical setups).</summary>
/// <remarks>Used as a fallback when <c>Ui:BaseUrl</c> is not set; see <c>AddQaFrameworkServices</c> in <c>Qa.TestFramework.DependencyInjection</c>.</remarks>
public sealed class AppOptions
{
    public const string SectionName = "App";

    /// <summary>Spotora web app root (Vite dev server).</summary>
    public string BaseUrl { get; set; } = "http://localhost:5173";
}
