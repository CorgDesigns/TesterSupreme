namespace SkinStudio.Scenes;

/// <summary>
/// In-memory UI data for the single Build 8 placeholder location. It does not point to a scene asset.
/// </summary>
internal sealed class SceneLocationDescriptor
{
	public const string FirstLocationId = "first-location-draft";

	public static SceneLocationDescriptor FirstLocation { get; } = new(
		FirstLocationId,
		"01",
		"First location",
		"DRAFT",
		"Environment not built",
		"This location is a placeholder. The world and loading flow are not connected.",
		false,
		true,
		"scene-landscape",
		"LOCATION ART / PLACEHOLDER");

	public string Id { get; }
	public string OrderLabel { get; }
	public string Title { get; }
	public string StatusLabel { get; }
	public string AvailabilityLabel { get; }
	public string DetailText { get; }
	public bool IsWorldLoadAvailable { get; }
	public bool IsUiShellPreviewAvailable { get; }
	public string IllustrationCssClass { get; }
	public string IllustrationLabel { get; }

	private SceneLocationDescriptor(
		string id,
		string orderLabel,
		string title,
		string statusLabel,
		string availabilityLabel,
		string detailText,
		bool isWorldLoadAvailable,
		bool isUiShellPreviewAvailable,
		string illustrationCssClass,
		string illustrationLabel)
	{
		Id = id;
		OrderLabel = orderLabel;
		Title = title;
		StatusLabel = statusLabel;
		AvailabilityLabel = availabilityLabel;
		DetailText = detailText;
		IsWorldLoadAvailable = isWorldLoadAvailable;
		IsUiShellPreviewAvailable = isUiShellPreviewAvailable;
		IllustrationCssClass = illustrationCssClass;
		IllustrationLabel = illustrationLabel;
	}
}
