using System;
using System.Globalization;
using Sandbox;

namespace SkinStudio.Gallery;

/// <summary>
/// Lightweight metadata for one complete local Gallery record. The native thumbnail is loaded on demand.
/// </summary>
public sealed class GalleryListItem
{
	private Texture _thumbnail;
	private bool _thumbnailRead;

	public Storage.Entry Entry { get; }
	public string EntryId { get; }
	public string Title { get; }
	public string Source { get; }
	public DateTimeOffset CreatedUtc { get; }
	public int Width { get; }
	public int Height { get; }
	public int PngByteLength { get; }
	public string FocusClass => $"gallery-card-entry-{EntryId.Replace( "-", string.Empty )}";
	public bool ThumbnailUnavailable { get; private set; }
	public string SourceLabel => Source == GalleryImageContract.SceneSource ? "Scene" : "Studio";
	public string CreatedAtLabel => CreatedUtc.ToLocalTime().ToString( "g", CultureInfo.CurrentCulture );

	public GalleryListItem( Storage.Entry entry, GalleryImageManifest manifest, DateTimeOffset createdUtc )
	{
		Entry = entry ?? throw new ArgumentNullException( nameof( entry ) );
		EntryId = entry.Id;
		Title = string.IsNullOrWhiteSpace( manifest?.Title ) ? GalleryImageContract.StudioTitle : manifest.Title;
		Source = manifest?.Source ?? GalleryImageContract.StudioSource;
		CreatedUtc = createdUtc;
		Width = manifest?.Width ?? 0;
		Height = manifest?.Height ?? 0;
		PngByteLength = manifest?.PngByteLength ?? 0;
	}

	public Texture GetThumbnail()
	{
		if ( _thumbnailRead )
			return _thumbnail;

		_thumbnailRead = true;
		try
		{
			_thumbnail = Entry.Thumbnail;
			ThumbnailUnavailable = _thumbnail is null || !_thumbnail.IsValid || _thumbnail.Width <= 0 || _thumbnail.Height <= 0
				|| _thumbnail.Width > GalleryImageContract.ThumbnailMaximumEdge
				|| _thumbnail.Height > GalleryImageContract.ThumbnailMaximumEdge;
			if ( ThumbnailUnavailable )
				_thumbnail = null;
		}
		catch
		{
			ThumbnailUnavailable = true;
			_thumbnail = null;
		}

		return _thumbnail;
	}
}
