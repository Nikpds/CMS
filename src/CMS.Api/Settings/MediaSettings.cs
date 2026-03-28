namespace CMS.Api.Settings;

public class MediaSettings
{
	public const string SectionName = "Media";

	public long MaxFileSizeBytes { get; init; } = 5_242_880; // 5 MB
}
