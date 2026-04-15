namespace Qa.TestFramework.Config;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    /// <summary>PostgreSQL connection string (optional if ConnectionStrings:DefaultConnection is set).</summary>
    public string? ConnectionString { get; set; }
}
