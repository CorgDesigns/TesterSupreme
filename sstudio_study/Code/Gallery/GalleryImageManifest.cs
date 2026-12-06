namespace SkinStudio.Gallery;

/// <summary>
/// Versioned, player-local metadata for one saved picture.
/// </summary>
public sealed class GalleryImageManifest
{
	public string Format { get; set; } = GalleryImageContract.FormatId;
	public int SchemaVersion { get; set; } = GalleryImageContract.SchemaVersion;
	public string Source { get; set; } = GalleryImageContract.StudioSource;
	public string CreatedUtc { get; set; } = string.Empty;
	public int Width { get; set; }
	public int Height { get; set; }
	public int PngByteLength { get; set; }
	public string Title { get; set; } = GalleryImageContract.StudioTitle;
}
