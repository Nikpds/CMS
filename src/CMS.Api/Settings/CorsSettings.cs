namespace CMS.Api.Settings;

public class CorsSettings
{
	public const string SectionName = "Cors";

	public string[] AllowedOrigins { get; init; } = [];
}
